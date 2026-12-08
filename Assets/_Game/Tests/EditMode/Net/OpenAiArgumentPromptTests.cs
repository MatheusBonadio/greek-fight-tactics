using System.Linq;
using Game.Core;
using Game.Net;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Game.Tests.EditMode.Net
{
    public sealed class OpenAiArgumentPromptTests
    {
        [Test]
        public void TheSchema_PinsTheFallacyAndTheKindOfAnswer()
        {
            var question = OpenAiArgumentPrompt.Schema(OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question));
            var refutation = OpenAiArgumentPrompt.Schema(OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Refutation));

            Assert.AreEqual(OpenAiSamples.FalseDilemma, question["properties"]["fallacy_id"]["enum"].Single().Value<string>());
            Assert.AreEqual("integer", question["properties"]["weak_premise"]["type"].Value<string>());
            Assert.AreEqual("null", refutation["properties"]["weak_premise"]["type"].Value<string>(), "sound premises leave only the refutation");
            Assert.IsFalse(question["additionalProperties"].Value<bool>());
            CollectionAssert.AreEquivalent(new[] { "speech", "fallacy_id", "premises", "weak_premise", "tone" }, question["required"].Values<string>());
            CollectionAssert.AreEquivalent(ArgumentTones.Sophist, question["properties"]["tone"]["enum"].Values<string>());
        }

        [Test]
        public void AFormalFallacy_IsAlwaysAskedAsARefutation()
        {
            var brief = OpenAiSamples.Brief(OpenAiSamples.Formal(), ExpectedAnswer.Question);

            Assert.AreEqual(ExpectedAnswer.Refutation, brief.Answer, "the error of a formal fallacy is in its form");
            Assert.AreEqual("null", OpenAiArgumentPrompt.Schema(brief)["properties"]["weak_premise"]["type"].Value<string>());
        }

        [Test]
        public void AParadox_HasNoFallacyAndNeedsAWeakPremise()
        {
            var brief = OpenAiSamples.Brief(OpenAiSamples.ParadoxEntry(), ExpectedAnswer.Refutation);
            var schema = OpenAiArgumentPrompt.Schema(brief);

            Assert.AreEqual(ExpectedAnswer.Question, brief.Answer);
            Assert.AreEqual("null", schema["properties"]["fallacy_id"]["type"].Value<string>());
            Assert.AreEqual("integer", schema["properties"]["weak_premise"]["type"].Value<string>());
        }

        [Test]
        public void TheRequest_AsksForStrictJsonInTheCharactersVoice()
        {
            var request = OpenAiArgumentPrompt.BuildRequest(OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question));
            var system = request["messages"][0]["content"].Value<string>();

            Assert.AreEqual("json_schema", request["response_format"]["type"].Value<string>());
            Assert.IsTrue(request["response_format"]["json_schema"]["strict"].Value<bool>());
            Assert.AreEqual(OpenAiArgumentPrompt.SophistTemperature, request["temperature"].Value<float>(), 0.001f);
            StringAssert.Contains("Óron", system);
            StringAssert.Contains("Cambista da Stoa.", system, "the persona from opponents.json reaches the model");
            StringAssert.Contains("Brazilian Portuguese", system);
        }

        [Test]
        public void TheJourney_ShapesWhatTheOpponentKnowsAboutKleia()
        {
            var save = new SaveData { Reputation = 80, DamarisBranch = DamarisChoice.Accepted };
            save.Flags["duel_thrasybios"] = DuelStoryFlags.Won;
            save.Flags["duel_oron"] = DuelStoryFlags.Lost;
            save.Flags[JourneyBrief.AsebeiaRumorFlag] = "true";
            save.Flags[ActionUnlocks.MaieuticsFlag] = "true";
            var facts = string.Join("\n", OpenAiArgumentPrompt.JourneyFacts(OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question, JourneyBrief.From(save))));

            StringAssert.Contains("debated 2 people", facts);
            StringAssert.Contains("Thrasybios", facts);
            StringAssert.Contains("rematch", facts, "Óron already faced her");
            StringAssert.Contains("asebes", facts);
            StringAssert.Contains("Menexeno", facts);
            StringAssert.Contains("took money", facts);
            StringAssert.Contains("respect", facts);

            var fresh = string.Join("\n", OpenAiArgumentPrompt.JourneyFacts(OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question, JourneyBrief.From(new SaveData()))));
            StringAssert.Contains("first public debates", fresh);
            StringAssert.DoesNotContain("rematch", fresh);
        }

        [Test]
        public void LinesAlreadySpoken_AreListedSoTheNextOneIsNew()
        {
            var spoken = "Ou você compra minhas moedas hoje, ou amanhã morre de fome na praça.";
            var brief = OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question, avoid: new[] { spoken });

            StringAssert.Contains(spoken, OpenAiArgumentPrompt.UserMessage(brief));
            Assert.IsFalse(brief.Matches(new Argument(spoken, OpenAiSamples.FalseDilemma, new[] { "a", "b" }, 0, ArgumentTones.Cunning)), "a repeated line is not new");
        }
    }
}
