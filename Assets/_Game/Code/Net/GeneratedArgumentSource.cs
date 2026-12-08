using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Game.Battle;
using Game.Core;

namespace Game.Net
{
    public sealed class GeneratedArgumentSource : IArgumentSource
    {
        public const int TargetReady = 2;
        public const int RememberedSpeeches = 10;
        public const int MaxFailuresInARow = 3;

        private readonly OpenAiArgumentClient client;
        private readonly IArgumentSource fallback;
        private readonly ArgumentExamples examples;
        private readonly Func<string> apiKey;
        private readonly Random random;
        private readonly Dictionary<int, Voice> voices = new();
        private readonly Queue<string> spoken = new();
        private CancellationTokenSource cancellation = new();
        private string refusedKey;

        public GeneratedArgumentSource(OpenAiArgumentClient client, IArgumentSource fallback, ArgumentExamples examples, Func<string> apiKey, int seed)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
            this.fallback = fallback ?? throw new ArgumentNullException(nameof(fallback));
            this.examples = examples ?? new ArgumentExamples(null);
            this.apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
            random = new Random(seed);
        }

        public event Action<ArgumentFetch> Fetched;

        public int GeneratedServed { get; private set; }

        public int FallbackServed { get; private set; }

        public bool IsEnabled => OpenAiKeys.IsSet(apiKey()) && !IsRefused;

        public bool IsRefused => refusedKey != null && refusedKey == apiKey();

        public ArgumentFetchStatus? LastStatus { get; private set; }

        public void Register(int debaterId, OpponentVoice voice, JourneyBrief journey)
        {
            if (voice == null)
            {
                throw new ArgumentNullException(nameof(voice));
            }

            if (voices.TryGetValue(debaterId, out var existing) && existing.OpponentId == voice.Id)
            {
                existing.Update(voice, journey);
                return;
            }

            voices[debaterId] = new Voice(voice, journey, random.Next(2) == 0);
        }

        public int ReadyCount(int debaterId) => voices.TryGetValue(debaterId, out var voice) ? voice.Ready.Count : 0;

        public bool IsGenerating(int debaterId) => voices.TryGetValue(debaterId, out var voice) && voice.Filling;

        public bool IsAwaiting(int debaterId) => IsEnabled && ReadyCount(debaterId) == 0 && IsGenerating(debaterId);

        public void Refill(int debaterId)
        {
            if (!IsEnabled || !voices.TryGetValue(debaterId, out var voice) || voice.Filling || voice.Ready.Count >= TargetReady)
            {
                return;
            }

            _ = FillAsync(voice, cancellation.Token);
        }

        public async Task FillAsync(int debaterId)
        {
            if (voices.TryGetValue(debaterId, out var voice) && !voice.Filling)
            {
                await FillAsync(voice, cancellation.Token);
            }
        }

        public void Stop()
        {
            cancellation.Cancel();
            cancellation.Dispose();
            cancellation = new CancellationTokenSource();
            foreach (var voice in voices.Values)
            {
                voice.Filling = false;
            }
        }

        public bool TryNext(Debater opponent, out Argument argument)
        {
            argument = default;
            if (opponent == null)
            {
                return false;
            }

            if (voices.TryGetValue(opponent.Id, out var voice) && voice.Ready.Count > 0)
            {
                argument = voice.Ready.Dequeue();
                GeneratedServed++;
                Remember(argument.Speech);
                Refill(opponent.Id);
                return true;
            }

            if (!fallback.TryNext(opponent, out argument))
            {
                return false;
            }

            FallbackServed++;
            Remember(argument.Speech);
            Refill(opponent.Id);
            return true;
        }

        public ArgumentBrief NextBrief(int debaterId)
        {
            return voices.TryGetValue(debaterId, out var voice) ? BriefFor(voice) : null;
        }

        private async Task FillAsync(Voice voice, CancellationToken token)
        {
            voice.Filling = true;
            var failures = 0;
            try
            {
                while (voice.Ready.Count < TargetReady && failures < MaxFailuresInARow && IsEnabled && !token.IsCancellationRequested)
                {
                    var brief = BriefFor(voice);
                    if (brief == null)
                    {
                        return;
                    }

                    var key = apiKey();
                    var fetch = await client.FetchAsync(brief, key, token);
                    LastStatus = fetch.Status;
                    Fetched?.Invoke(fetch);
                    switch (fetch.Status)
                    {
                        case ArgumentFetchStatus.Delivered:
                            voice.Ready.Enqueue(fetch.Argument);
                            voice.AlternateAnswer();
                            failures = 0;
                            break;
                        case ArgumentFetchStatus.Refused:
                            refusedKey = key;
                            return;
                        case ArgumentFetchStatus.Cancelled:
                            return;
                        default:
                            failures++;
                            break;
                    }
                }
            }
            finally
            {
                voice.Filling = false;
            }
        }

        private ArgumentBrief BriefFor(Voice voice)
        {
            var pool = voice.Opponent.Pool;
            if (pool.Count == 0)
            {
                return null;
            }

            var fallacy = pool[random.Next(pool.Count)];
            var answer = voice.NextAnswer;
            var tones = ArgumentTones.For(voice.Opponent.Profile);
            return new ArgumentBrief(
                voice.Opponent,
                fallacy,
                answer,
                tones[random.Next(tones.Count)],
                voice.Journey,
                examples.For(fallacy.Id, answer, random),
                spoken.ToArray(),
                random.Next());
        }

        private void Remember(string speech)
        {
            if (string.IsNullOrWhiteSpace(speech))
            {
                return;
            }

            spoken.Enqueue(speech);
            while (spoken.Count > RememberedSpeeches)
            {
                spoken.Dequeue();
            }
        }

        private sealed class Voice
        {
            public Voice(OpponentVoice opponent, JourneyBrief journey, bool startWithQuestion)
            {
                Opponent = opponent;
                Journey = journey ?? JourneyBrief.From(null);
                NextAnswer = startWithQuestion ? ExpectedAnswer.Question : ExpectedAnswer.Refutation;
            }

            public OpponentVoice Opponent { get; private set; }

            public JourneyBrief Journey { get; private set; }

            public string OpponentId => Opponent.Id;

            public ExpectedAnswer NextAnswer { get; private set; }

            public Queue<Argument> Ready { get; } = new();

            public bool Filling { get; set; }

            public void Update(OpponentVoice opponent, JourneyBrief journey)
            {
                Opponent = opponent;
                Journey = journey ?? Journey;
            }

            public void AlternateAnswer()
            {
                NextAnswer = NextAnswer == ExpectedAnswer.Question ? ExpectedAnswer.Refutation : ExpectedAnswer.Question;
            }
        }
    }
}
