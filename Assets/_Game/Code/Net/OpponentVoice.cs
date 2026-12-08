using System;
using System.Collections.Generic;
using System.Linq;
using Game.Content;
using Game.Core;

namespace Game.Net
{
    public readonly struct FallacyBrief
    {
        public readonly string Id;
        public readonly string DisplayName;
        public readonly string Description;
        public readonly FallacyCategory Category;

        public FallacyBrief(string id, string displayName, string description, FallacyCategory category)
        {
            Id = id;
            DisplayName = displayName;
            Description = description;
            Category = category;
        }

        public bool IsParadox => Category == FallacyCategory.Paradox;

        public bool IsFormal => Category == FallacyCategory.Formal;

        public string ExpectedFallacyId => IsParadox ? null : Id;
    }

    public sealed class OpponentVoice
    {
        public OpponentVoice(string id, string displayName, string persona, Profile profile, IEnumerable<FallacyBrief> pool)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Opponent id is required.", nameof(id));
            }

            Id = id;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
            Persona = persona ?? string.Empty;
            Profile = profile;
            Pool = (pool ?? Array.Empty<FallacyBrief>()).Where(entry => !string.IsNullOrWhiteSpace(entry.Id)).ToArray();
        }

        public string Id { get; }

        public string DisplayName { get; }

        public string Persona { get; }

        public Profile Profile { get; }

        public IReadOnlyList<FallacyBrief> Pool { get; }

        public static OpponentVoice From(OpponentSO opponent)
        {
            if (!opponent)
            {
                throw new ArgumentNullException(nameof(opponent));
            }

            return new OpponentVoice(
                opponent.Id,
                opponent.DisplayName,
                opponent.Persona,
                opponent.Profile,
                opponent.FallacyPool.Where(fallacy => fallacy).Select(fallacy => new FallacyBrief(fallacy.Id, fallacy.DisplayName, fallacy.Description, fallacy.Category)));
        }
    }
}
