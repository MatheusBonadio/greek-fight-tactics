using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Core;
using Game.Net;
using Game.Tests.EditMode.Battle;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Game.Tests.EditMode.Net
{
    public sealed class GeneratedArgumentSourceTests
    {
        private const int Seed = 402;
        private static readonly Argument HandWritten = new("Escrito à mão: ou você concorda comigo, ou é inimigo da cidade inteira.", OpenAiSamples.FalseDilemma, new[] { "Só há dois lados", "Discordar é trair" }, Argument.NoWeakPremise, ArgumentTones.Cunning);

        private string key = OpenAiSamples.Key;

        [Test]
        public void WithAKey_TheOpponentSpeaksGeneratedLines()
        {
            var transport = Generating(4);
            var source = Source(transport, HandWritten);
            Register(source);

            source.Refill(BattleFactory.OpponentId);
            Assert.AreEqual(GeneratedArgumentSource.TargetReady, source.ReadyCount(BattleFactory.OpponentId));

            Assert.IsTrue(source.TryNext(OpenAiSamples.Opponent(), out var argument));
            StringAssert.StartsWith("Gerado", argument.Speech);
            Assert.AreEqual(1, source.GeneratedServed);
            Assert.AreEqual(0, source.FallbackServed);
            Assert.AreEqual(GeneratedArgumentSource.TargetReady, source.ReadyCount(BattleFactory.OpponentId), "serving a line asks for the next one");
        }

        [Test]
        public void WithNothingReady_TheHandWrittenBankAnswers()
        {
            var transport = new FakeHttpTransport();
            var source = Source(transport, HandWritten);
            Register(source);

            Assert.IsTrue(source.TryNext(OpenAiSamples.Opponent(), out var argument));
            Assert.AreEqual(HandWritten.Speech, argument.Speech, "the turn never waits on the network");
            Assert.AreEqual(1, source.FallbackServed);
        }

        [Test]
        public void ARefusedKey_StopsAskingUntilTheKeyChanges()
        {
            var transport = new FakeHttpTransport().Respond(401, OpenAiSamples.Error("invalid_api_key"));
            var source = Source(transport, HandWritten, HandWritten);
            Register(source);

            source.Refill(BattleFactory.OpponentId);
            Assert.IsTrue(source.IsRefused);
            Assert.IsFalse(source.IsEnabled);
            Assert.IsTrue(source.TryNext(OpenAiSamples.Opponent(), out _));
            Assert.AreEqual(1, transport.Requests.Count, "a refused key is not tried again");

            key = OpenAiSamples.OtherKey;
            Assert.IsFalse(source.IsRefused, "a new key gets a new chance");
            Assert.IsTrue(source.IsEnabled);
        }

        [Test]
        public void WithoutAKey_NothingIsSent()
        {
            key = string.Empty;
            var transport = new FakeHttpTransport();
            var source = Source(transport, HandWritten);
            Register(source);

            source.Refill(BattleFactory.OpponentId);
            Assert.IsTrue(source.TryNext(OpenAiSamples.Opponent(), out _));
            Assert.IsEmpty(transport.Requests);
        }

        [Test]
        public void BrokenAnswers_GiveUpAfterAFewTriesInARow()
        {
            var transport = new FakeHttpTransport();
            for (var index = 0; index < 10; index++)
            {
                transport.Respond(200, OpenAiSamples.Completion("{}"));
            }

            var source = Source(transport, HandWritten);
            Register(source);
            source.Refill(BattleFactory.OpponentId);

            Assert.AreEqual(GeneratedArgumentSource.MaxFailuresInARow, transport.Requests.Count);
            Assert.AreEqual(0, source.ReadyCount(BattleFactory.OpponentId));
            Assert.IsFalse(source.IsGenerating(BattleFactory.OpponentId));
        }

        [Test]
        public void Requests_AlternateBetweenQuestionAndRefutationAndRememberWhatWasSaid()
        {
            var transport = Generating(6);
            var source = Source(transport, HandWritten);
            Register(source);

            source.Refill(BattleFactory.OpponentId);
            for (var turn = 0; turn < 3; turn++)
            {
                Assert.IsTrue(source.TryNext(OpenAiSamples.Opponent(), out _));
            }

            var kinds = transport.Requests.Select(request => Schema(request)["properties"]["weak_premise"]["type"].Value<string>()).ToList();
            CollectionAssert.Contains(kinds, "integer");
            CollectionAssert.Contains(kinds, "null");
            for (var index = 1; index < kinds.Count; index++)
            {
                Assert.AreNotEqual(kinds[index - 1], kinds[index], "each opponent mixes both kinds of argument");
            }

            var lastPrompt = JObject.Parse(transport.Requests.Last().Body)["messages"][1]["content"].Value<string>();
            StringAssert.Contains("Gerado 0", lastPrompt, "the next line knows what was already said");
        }

        [Test]
        public void AWholeBattle_RunsOnGeneratedArguments()
        {
            var transport = Generating(80);
            var source = Source(transport, HandWritten);
            Register(source);
            source.Refill(BattleFactory.OpponentId);
            var state = BattleFactory.Create(playerInitiative: 5, opponentInitiative: 10);

            var result = BattleSimulator.Run(state, new StrategicPlayerPolicy(), new OpponentBrain(new System.Random(Seed)), new ShuffledPremiseSource(source, new System.Random(Seed)));

            Assert.AreNotEqual(BattleStatus.Ongoing, result.Status);
            Assert.Greater(source.GeneratedServed, 0);
            Assert.AreEqual(0, source.FallbackServed);
        }

        private GeneratedArgumentSource Source(FakeHttpTransport transport, params Argument[] fallback) =>
            new(new OpenAiArgumentClient(transport, OpenAiSamples.Validator()), new ListArgumentSource(fallback), new ArgumentExamples(null), () => key, Seed);

        private static void Register(GeneratedArgumentSource source) =>
            source.Register(BattleFactory.OpponentId, OpenAiSamples.Voice(), JourneyBrief.From(new SaveData()));

        private static FakeHttpTransport Generating(int count)
        {
            var transport = new FakeHttpTransport();
            var produced = 0;
            for (var index = 0; index < count; index++)
            {
                transport.Answer(request =>
                {
                    var question = Schema(request)["properties"]["weak_premise"]["type"].Value<string>() == "integer";
                    var speech = $"Gerado {produced++}: ou você troca suas moedas comigo, ou perde tudo no porto amanhã.";
                    return HttpResponseData.Completed(200, OpenAiSamples.Completion(OpenAiSamples.ArgumentJson(OpenAiSamples.FalseDilemma, question ? 1 : null, speech)));
                });
            }

            return transport;
        }

        private static JObject Schema(HttpRequestData request) =>
            (JObject)JObject.Parse(request.Body)["response_format"]["json_schema"]["schema"];
    }
}
