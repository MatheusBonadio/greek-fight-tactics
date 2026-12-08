using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Game.Battle;
using Game.Core;
using Game.Net;
using Game.Tests.EditMode.Battle;
using Newtonsoft.Json.Linq;

namespace Game.Tests.EditMode.Net
{
    internal sealed class FakeHttpTransport : IHttpTransport
    {
        private readonly Queue<Func<HttpRequestData, HttpResponseData>> responses = new();

        public List<HttpRequestData> Requests { get; } = new();

        public FakeHttpTransport Respond(HttpResponseData response)
        {
            responses.Enqueue(_ => response);
            return this;
        }

        public FakeHttpTransport Respond(long status, string body = null) => Respond(HttpResponseData.Completed(status, body));

        public FakeHttpTransport Answer(Func<HttpRequestData, HttpResponseData> answer)
        {
            responses.Enqueue(answer);
            return this;
        }

        public Task<HttpResponseData> SendAsync(HttpRequestData request, TimeSpan timeout, CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            Requests.Add(request);
            return Task.FromResult(responses.Count == 0 ? HttpResponseData.Failed("no response queued") : responses.Dequeue()(request));
        }
    }

    internal static class OpenAiSamples
    {
        public const string Key = "sk-test-abcdefghijklmnopqrstuvwxyz";
        public const string OtherKey = "sk-proj-zyxwvutsrqponmlkjihgfedcba";
        public const string FalseDilemma = "false_dilemma";
        public const string AffirmingTheConsequent = "affirming_the_consequent";
        public const string Paradox = "liar_paradox";

        public static readonly string[] Refutable = { FalseDilemma, AffirmingTheConsequent, "ad_hominem" };

        public static ArgumentValidator Validator() => new(Refutable);

        public static FallacyBrief Informal(string id = FalseDilemma) => new(id, "Falso dilema", "Reduzir as saídas a duas.", FallacyCategory.Informal);

        public static FallacyBrief Formal() => new(AffirmingTheConsequent, "Afirmação do consequente", "Inverter a condicional.", FallacyCategory.Formal);

        public static FallacyBrief ParadoxEntry() => new(Paradox, "Paradoxo do mentiroso", "Uma frase que nega a si mesma.", FallacyCategory.Paradox);

        public static OpponentVoice Voice(params FallacyBrief[] pool) =>
            new("oron", "Óron", "Cambista da Stoa.", Profile.Sophist, pool.Length == 0 ? new[] { Informal() } : pool);

        public static ArgumentBrief Brief(FallacyBrief fallacy, ExpectedAnswer answer, JourneyBrief journey = null, IReadOnlyList<string> avoid = null) =>
            new(Voice(fallacy), fallacy, answer, ArgumentTones.Cunning, journey, Array.Empty<Argument>(), avoid, 7);

        public static string ArgumentJson(string fallacyId, int? weakPremise, string speech = null, string tone = ArgumentTones.Cunning) => new JObject
        {
            ["speech"] = speech ?? "Ou você compra minhas moedas hoje, ou amanhã morre de fome na praça. Escolha, cidadão.",
            ["fallacy_id"] = fallacyId,
            ["premises"] = new JArray("Só há duas saídas", "Quem não compra passa fome"),
            ["weak_premise"] = weakPremise,
            ["tone"] = tone
        }.ToString();

        public static string Completion(string content) => new JObject
        {
            ["choices"] = new JArray(new JObject { ["message"] = new JObject { ["role"] = "assistant", ["content"] = content } })
        }.ToString();

        public static string Error(string code) => new JObject { ["error"] = new JObject { ["code"] = code, ["message"] = "nope" } }.ToString();

        public static Debater Opponent() =>
            new(BattleFactory.OpponentId, Side.Opponent, Profile.Sophist, 50, 5, BattleFactory.OpponentStart, Game.Grid.Facing.SouthWest);
    }

    internal sealed class ListArgumentSource : IArgumentSource
    {
        private readonly Queue<Argument> arguments;

        public ListArgumentSource(params Argument[] arguments)
        {
            this.arguments = new Queue<Argument>(arguments);
        }

        public bool TryNext(Debater opponent, out Argument argument)
        {
            argument = default;
            if (arguments.Count == 0)
            {
                return false;
            }

            argument = arguments.Dequeue();
            return true;
        }
    }
}
