using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Game.Net
{
    public static class OpenAiArgumentPrompt
    {
        public const string Model = "gpt-4.1-mini";
        public const int MaxCompletionTokens = 500;
        public const float SophistTemperature = 0.95f;
        public const float PhilosopherTemperature = 0.7f;
        public const int TargetMinimumSpeech = 70;
        public const int TargetMaximumSpeech = 260;
        public const int LowReputation = 30;
        public const int HighReputation = 70;
        public const string SchemaName = "argument";
        public const string ThrasybiosId = "thrasybios";

        public static float TemperatureFor(Profile profile) => profile == Profile.Sophist ? SophistTemperature : PhilosopherTemperature;

        public static string BuildRequestBody(ArgumentBrief brief) => BuildRequest(brief).ToString(Formatting.None);

        public static JObject BuildRequest(ArgumentBrief brief)
        {
            if (brief == null)
            {
                throw new ArgumentNullException(nameof(brief));
            }

            return new JObject
            {
                ["model"] = Model,
                ["temperature"] = TemperatureFor(brief.Voice.Profile),
                ["max_completion_tokens"] = MaxCompletionTokens,
                ["messages"] = new JArray
                {
                    new JObject { ["role"] = "system", ["content"] = SystemMessage(brief) },
                    new JObject { ["role"] = "user", ["content"] = UserMessage(brief) }
                },
                ["response_format"] = new JObject
                {
                    ["type"] = "json_schema",
                    ["json_schema"] = new JObject
                    {
                        ["name"] = SchemaName,
                        ["strict"] = true,
                        ["schema"] = Schema(brief)
                    }
                }
            };
        }

        public static JObject Schema(ArgumentBrief brief)
        {
            var fallacy = brief.Fallacy.IsParadox
                ? new JObject { ["type"] = "null" }
                : new JObject { ["type"] = "string", ["enum"] = new JArray(brief.Fallacy.Id) };
            var weakPremise = brief.Answer == ExpectedAnswer.Question
                ? new JObject { ["type"] = "integer" }
                : new JObject { ["type"] = "null" };

            return new JObject
            {
                ["type"] = "object",
                ["additionalProperties"] = false,
                ["required"] = new JArray("speech", "fallacy_id", "premises", "weak_premise", "tone"),
                ["properties"] = new JObject
                {
                    ["speech"] = new JObject { ["type"] = "string" },
                    ["fallacy_id"] = fallacy,
                    ["premises"] = new JObject { ["type"] = "array", ["items"] = new JObject { ["type"] = "string" } },
                    ["weak_premise"] = weakPremise,
                    ["tone"] = new JObject { ["type"] = "string", ["enum"] = new JArray(ArgumentTones.For(brief.Voice.Profile).Cast<object>().ToArray()) }
                }
            };
        }

        public static string SystemMessage(ArgumentBrief brief)
        {
            var voice = brief.Voice;
            var lines = new List<string>
            {
                $"You are {voice.DisplayName}, speaking in a public debate in Athens, 402 BC, a year after the fall of the Thirty Tyrants.",
                string.IsNullOrWhiteSpace(voice.Persona) ? null : $"Who you are: {voice.Persona}",
                voice.Profile == Profile.Sophist
                    ? "You are a sophist: ornate, confident and theatrical. You speak to win the crowd, not to find the truth."
                    : "You are a philosopher: terse and precise. Every word carries weight and you never flatter the crowd.",
                "Your opponent is Kleia, a seventeen-year-old potter's daughter from the Kerameikos, who answers bad reasoning with questions.",
                "Write one new line of debate, never seen before, in the voice above.",
                "Never declare a winner or say who is right. Never mention game rules, turns, bars, points or the player.",
                "Never break the fourth wall and never mention being an AI. No modern words, places, objects or ideas.",
                "No slurs, no sexual content and no graphic violence.",
                "Write speech and premises in Brazilian Portuguese. Keep JSON keys, fallacy_id and tone exactly as the schema allows.",
                "premises are the two or three claims the speech rests on, each a short standalone sentence in Portuguese.",
                "Answer only with the JSON object described by the schema."
            };

            return string.Join("\n", lines.Where(line => line != null));
        }

        public static string UserMessage(ArgumentBrief brief)
        {
            var lines = new List<string> { "Where Kleia stands in her journey:" };
            lines.AddRange(JourneyFacts(brief).Select(fact => $"- {fact}"));
            lines.Add(string.Empty);
            lines.Add(Task(brief));
            lines.Add(AnswerRule(brief));
            lines.Add($"Tone: {brief.Tone}.");
            lines.Add($"Speech length: between {TargetMinimumSpeech} and {TargetMaximumSpeech} characters, one to three sentences, spoken to Kleia and the crowd.");
            lines.Add("Pick a fresh everyday subject of the Athenian agora (trade, gods, ships, olive oil, pottery, the Assembly, the theatre, family, war) that fits who you are.");

            if (brief.Examples.Count > 0)
            {
                lines.Add(string.Empty);
                lines.Add("Examples of the format and of this kind of error. Do not reuse their subject, wording or premises:");
                lines.AddRange(brief.Examples.Select(example => ArgumentJson.Serialize(example).Replace("\r", string.Empty).Replace("\n", " ")));
            }

            if (brief.Avoid.Count > 0)
            {
                lines.Add(string.Empty);
                lines.Add("Lines already spoken in this journey. Say something different from all of them:");
                lines.AddRange(brief.Avoid.Select(speech => $"- {speech}"));
            }

            lines.Add(string.Empty);
            lines.Add($"Variation seed: {brief.Seed}.");
            return string.Join("\n", lines);
        }

        public static IReadOnlyList<string> JourneyFacts(ArgumentBrief brief)
        {
            var journey = brief.Journey;
            var facts = new List<string>
            {
                journey.Act == Act.Two
                    ? "Act II: Kleia carries a bronze seal from the Academy and now questions philosophers, not only charlatans."
                    : "Act I: Kleia argues in the agora, where few take a girl from the Kerameikos seriously.",
                journey.ConcludedDuels.Count == 0
                    ? "This is one of her first public debates."
                    : $"She has already debated {journey.ConcludedDuels.Count} people in public."
            };

            if (journey.HasFaced(ThrasybiosId))
            {
                facts.Add("She already humiliated Thrasybios, the seller of 'the art of winning any argument', in the market.");
            }

            if (journey.HasFaced(brief.Voice.Id))
            {
                facts.Add("This is a rematch: she has debated you before, and you have not forgotten it.");
            }

            if (journey.KnowsMaieutics)
            {
                facts.Add("An old man called Menexeno taught her the art of the question.");
            }

            if (journey.RumorSpread)
            {
                facts.Add("Thrasybios spreads the rumour that she is asebes, impious, one who teaches doubt of the gods.");
            }

            switch (journey.DamarisBranch)
            {
                case DamarisChoice.Accepted:
                    facts.Add("People say she took money and protection from Damaris, a foreign sophist from Abdera.");
                    break;
                case DamarisChoice.Refused:
                    facts.Add("People say she refused the money of Damaris, a foreign sophist from Abdera.");
                    break;
            }

            facts.Add(journey.Reputation >= HighReputation
                ? "The crowd has started to respect her."
                : journey.Reputation <= LowReputation
                    ? "The crowd still laughs at her more than it listens."
                    : "The crowd is curious about her, but undecided.");
            return facts;
        }

        private static string Task(ArgumentBrief brief)
        {
            var fallacy = brief.Fallacy;
            return fallacy.IsParadox
                ? $"Present the paradox \"{fallacy.DisplayName}\" ({fallacy.Description}) honestly, without any fallacy. Set fallacy_id to null."
                : $"Commit exactly the fallacy \"{fallacy.DisplayName}\" ({fallacy.Description}), and no other. Set fallacy_id to \"{fallacy.Id}\".";
        }

        private static string AnswerRule(ArgumentBrief brief) => brief.Answer == ExpectedAnswer.Question
            ? "Exactly one premise must be false or unwarranted, the one a careful question would expose, and the error must lean on it. Set weak_premise to its zero-based index."
            : "Every premise must be true or at least reasonable: the error lies only in how they are joined. Set weak_premise to null.";
    }
}
