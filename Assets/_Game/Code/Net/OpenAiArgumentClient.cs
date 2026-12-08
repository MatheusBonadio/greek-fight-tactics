using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Game.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Game.Net
{
    public sealed class OpenAiArgumentClient
    {
        public const string Endpoint = "https://api.openai.com/v1/chat/completions";
        public const double TimeoutSeconds = 25;
        public const int MaxAttempts = 2;
        public const string InsufficientQuotaCode = "insufficient_quota";

        private const string AuthorizationHeader = "Authorization";

        private readonly IHttpTransport transport;
        private readonly ArgumentValidator validator;

        public OpenAiArgumentClient(IHttpTransport transport, ArgumentValidator validator)
        {
            this.transport = transport ?? throw new ArgumentNullException(nameof(transport));
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public async Task<ArgumentFetch> FetchAsync(ArgumentBrief brief, string apiKey, CancellationToken cancellation)
        {
            if (brief == null)
            {
                throw new ArgumentNullException(nameof(brief));
            }

            if (!OpenAiKeys.IsSet(apiKey))
            {
                return ArgumentFetch.Refused(0, "no api key");
            }

            try
            {
                return await FetchWithRetryAsync(brief, apiKey, cancellation);
            }
            catch (OperationCanceledException)
            {
                return ArgumentFetch.Cancelled();
            }
            catch (Exception exception)
            {
                return ArgumentFetch.Unavailable(0, exception.GetType().Name);
            }
        }

        public ArgumentFetch ReadCompletion(ArgumentBrief brief, string body, int attempt)
        {
            if (!TryReadContent(body, out var content))
            {
                return ArgumentFetch.Invalid(attempt, "no message content");
            }

            if (!ArgumentJson.TryParse(content, validator, out var argument, out var violation))
            {
                return ArgumentFetch.Invalid(attempt, violation.ToString());
            }

            return brief.Matches(argument)
                ? ArgumentFetch.Delivered(argument, attempt)
                : ArgumentFetch.Invalid(attempt, "argument does not match the brief");
        }

        private async Task<ArgumentFetch> FetchWithRetryAsync(ArgumentBrief brief, string apiKey, CancellationToken cancellation)
        {
            var body = OpenAiArgumentPrompt.BuildRequestBody(brief);
            var headers = new Dictionary<string, string> { [AuthorizationHeader] = $"Bearer {apiKey}" };
            var lastError = "no attempt";

            for (var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                var message = new HttpRequestData("POST", Endpoint, body, HttpRequestData.JsonContentType, headers);
                var response = await transport.SendAsync(message, TimeSpan.FromSeconds(TimeoutSeconds), cancellation);
                cancellation.ThrowIfCancellationRequested();

                if (response.Outcome != HttpOutcome.Completed)
                {
                    lastError = response.Outcome.ToString();
                    continue;
                }

                switch (response.Status)
                {
                    case 200:
                        return ReadCompletion(brief, response.Body, attempt);
                    case 401:
                    case 403:
                    case 404:
                        return ArgumentFetch.Refused(attempt, $"http {response.Status}");
                    case 429 when ErrorCodeOf(response.Body) == InsufficientQuotaCode:
                        return ArgumentFetch.Refused(attempt, InsufficientQuotaCode);
                    case 429:
                    case >= 500:
                        lastError = $"http {response.Status}";
                        continue;
                    default:
                        return ArgumentFetch.Unavailable(attempt, $"http {response.Status}");
                }
            }

            return ArgumentFetch.Unavailable(MaxAttempts, lastError);
        }

        private static bool TryReadContent(string body, out string content)
        {
            content = null;
            if (!TryParseObject(body, out var document))
            {
                return false;
            }

            var message = document["choices"]?.First?["message"];
            if (message?["refusal"] is JValue { Type: JTokenType.String })
            {
                return false;
            }

            content = message?["content"]?.Type == JTokenType.String ? message["content"].Value<string>() : null;
            return !string.IsNullOrWhiteSpace(content);
        }

        private static string ErrorCodeOf(string body) =>
            TryParseObject(body, out var document) && document["error"]?["code"]?.Type == JTokenType.String
                ? document["error"]["code"].Value<string>()
                : null;

        private static bool TryParseObject(string body, out JObject document)
        {
            document = null;
            if (string.IsNullOrWhiteSpace(body))
            {
                return false;
            }

            try
            {
                document = JObject.Parse(body);
                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }
}
