using System.Threading;
using Game.Core;
using Game.Net;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Game.Tests.EditMode.Net
{
    public sealed class OpenAiArgumentClientTests
    {
        [Test]
        public void AValidCompletion_IsDeliveredWithTheLabelTheBriefAskedFor()
        {
            var transport = new FakeHttpTransport().Respond(200, OpenAiSamples.Completion(OpenAiSamples.ArgumentJson(OpenAiSamples.FalseDilemma, 0)));
            var fetch = Fetch(transport, OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question));

            Assert.AreEqual(ArgumentFetchStatus.Delivered, fetch.Status);
            Assert.AreEqual(OpenAiSamples.FalseDilemma, fetch.Argument.FallacyId);
            Assert.AreEqual(0, fetch.Argument.WeakPremise);
            var request = transport.Requests[0];
            Assert.AreEqual(OpenAiArgumentClient.Endpoint, request.Url);
            Assert.AreEqual($"Bearer {OpenAiSamples.Key}", request.Headers["Authorization"]);
            Assert.AreEqual(OpenAiArgumentPrompt.Model, JObject.Parse(request.Body)["model"].Value<string>());
        }

        [Test]
        public void AnArgumentWithTheWrongLabel_IsInvalidEvenWhenItPassesTheValidator()
        {
            var wrongFallacy = OpenAiSamples.Completion(OpenAiSamples.ArgumentJson("ad_hominem", 0));
            var wrongKind = OpenAiSamples.Completion(OpenAiSamples.ArgumentJson(OpenAiSamples.FalseDilemma, null));

            Assert.AreEqual(ArgumentFetchStatus.Invalid, Fetch(new FakeHttpTransport().Respond(200, wrongFallacy), OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question)).Status, "the engine trusts the label, so it must be the one asked for");
            Assert.AreEqual(ArgumentFetchStatus.Invalid, Fetch(new FakeHttpTransport().Respond(200, wrongKind), OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question)).Status, "a question was asked for, so a premise must be weak");
        }

        [Test]
        public void AnArgumentTheValidatorRefuses_NeverReachesTheBattle()
        {
            var tooShort = OpenAiSamples.Completion(OpenAiSamples.ArgumentJson(OpenAiSamples.FalseDilemma, 0, "Curto demais."));
            var unknownTone = OpenAiSamples.Completion(OpenAiSamples.ArgumentJson(OpenAiSamples.FalseDilemma, 0, tone: "furious"));
            var refusal = new JObject { ["choices"] = new JArray(new JObject { ["message"] = new JObject { ["refusal"] = "no" } }) }.ToString();

            foreach (var body in new[] { tooShort, unknownTone, refusal, "not json" })
            {
                Assert.AreEqual(ArgumentFetchStatus.Invalid, Fetch(new FakeHttpTransport().Respond(200, body), OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question)).Status, body);
            }
        }

        [Test]
        public void ARejectedKey_IsRefusedWithoutRetrying()
        {
            foreach (var status in new long[] { 401, 403, 404 })
            {
                var transport = new FakeHttpTransport().Respond(status, OpenAiSamples.Error("invalid_api_key"));
                Assert.AreEqual(ArgumentFetchStatus.Refused, Fetch(transport, OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question)).Status, $"http {status}");
                Assert.AreEqual(1, transport.Requests.Count);
            }

            var quota = new FakeHttpTransport().Respond(429, OpenAiSamples.Error(OpenAiArgumentClient.InsufficientQuotaCode));
            Assert.AreEqual(ArgumentFetchStatus.Refused, Fetch(quota, OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question)).Status, "no credit left is not worth retrying");
        }

        [Test]
        public void ABusyServer_IsRetriedOnceAndThenGivenUp()
        {
            var recovers = new FakeHttpTransport().Respond(503).Respond(200, OpenAiSamples.Completion(OpenAiSamples.ArgumentJson(OpenAiSamples.FalseDilemma, 1)));
            Assert.AreEqual(ArgumentFetchStatus.Delivered, Fetch(recovers, OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question)).Status);

            var stays = new FakeHttpTransport().Respond(429, OpenAiSamples.Error("rate_limit_exceeded")).Respond(HttpResponseData.Timeout());
            var fetch = Fetch(stays, OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question));
            Assert.AreEqual(ArgumentFetchStatus.Unavailable, fetch.Status);
            Assert.AreEqual(OpenAiArgumentClient.MaxAttempts, stays.Requests.Count);
        }

        [Test]
        public void WithoutAKey_NothingIsSent()
        {
            var transport = new FakeHttpTransport();
            var fetch = new OpenAiArgumentClient(transport, OpenAiSamples.Validator()).FetchAsync(OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question), string.Empty, CancellationToken.None).Result;

            Assert.AreEqual(ArgumentFetchStatus.Refused, fetch.Status);
            Assert.IsEmpty(transport.Requests);
        }

        [Test]
        public void TheErrorNeverCarriesTheKey()
        {
            var transport = new FakeHttpTransport().Respond(401, OpenAiSamples.Error("invalid_api_key"));
            var fetch = Fetch(transport, OpenAiSamples.Brief(OpenAiSamples.Informal(), ExpectedAnswer.Question));

            StringAssert.DoesNotContain(OpenAiSamples.Key, fetch.Error);
        }

        private static ArgumentFetch Fetch(FakeHttpTransport transport, ArgumentBrief brief) =>
            new OpenAiArgumentClient(transport, OpenAiSamples.Validator()).FetchAsync(brief, OpenAiSamples.Key, CancellationToken.None).Result;
    }
}
