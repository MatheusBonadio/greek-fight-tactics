using System;
using System.Collections.Generic;
using System.Linq;
using Game.Core;

namespace Game.Net
{
    public enum ExpectedAnswer
    {
        Refutation,
        Question
    }

    public sealed class ArgumentBrief
    {
        public ArgumentBrief(
            OpponentVoice voice,
            FallacyBrief fallacy,
            ExpectedAnswer answer,
            string tone,
            JourneyBrief journey,
            IReadOnlyList<Argument> examples,
            IReadOnlyList<string> avoid,
            int seed)
        {
            Voice = voice ?? throw new ArgumentNullException(nameof(voice));
            Fallacy = fallacy;
            Answer = fallacy.IsParadox ? ExpectedAnswer.Question : fallacy.IsFormal ? ExpectedAnswer.Refutation : answer;
            Tone = ArgumentTones.For(voice.Profile).Contains(tone) ? tone : ArgumentTones.For(voice.Profile)[0];
            Journey = journey ?? JourneyBrief.From(null);
            Examples = examples ?? Array.Empty<Argument>();
            Avoid = avoid ?? Array.Empty<string>();
            Seed = seed;
        }

        public OpponentVoice Voice { get; }

        public FallacyBrief Fallacy { get; }

        public ExpectedAnswer Answer { get; }

        public string Tone { get; }

        public JourneyBrief Journey { get; }

        public IReadOnlyList<Argument> Examples { get; }

        public IReadOnlyList<string> Avoid { get; }

        public int Seed { get; }

        public bool Matches(in Argument argument) =>
            argument.FallacyId == Fallacy.ExpectedFallacyId &&
            argument.HasWeakPremise == (Answer == ExpectedAnswer.Question) &&
            !Repeats(argument.Speech);

        private bool Repeats(string speech)
        {
            foreach (var previous in Avoid)
            {
                if (string.Equals(previous?.Trim(), speech?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
