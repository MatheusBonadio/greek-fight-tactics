using System;
using System.Collections.Generic;
using System.Linq;
using Game.Content;
using Game.Core;

namespace Game.Net
{
    public sealed class ArgumentExamples
    {
        public const int PerBrief = 2;

        private readonly Dictionary<string, List<Argument>> byEntry = new(StringComparer.Ordinal);

        public ArgumentExamples(IEnumerable<KeyValuePair<string, IReadOnlyList<Argument>>> entries)
        {
            foreach (var entry in entries ?? Array.Empty<KeyValuePair<string, IReadOnlyList<Argument>>>())
            {
                byEntry[entry.Key] = entry.Value.ToList();
            }
        }

        public static ArgumentExamples From(FallbackLibrarySO library, ArgumentValidator validator)
        {
            var entries = new List<KeyValuePair<string, IReadOnlyList<Argument>>>();
            if (library && validator != null)
            {
                foreach (var id in library.EntryIds)
                {
                    var arguments = new List<Argument>();
                    if (library.TryGetJson(id, out var json))
                    {
                        ArgumentJson.ParseValidList(json, validator, arguments);
                    }

                    entries.Add(new KeyValuePair<string, IReadOnlyList<Argument>>(id, arguments));
                }
            }

            return new ArgumentExamples(entries);
        }

        public IReadOnlyList<Argument> For(string entryId, ExpectedAnswer answer, Random random)
        {
            if (entryId == null || !byEntry.TryGetValue(entryId, out var arguments) || arguments.Count == 0)
            {
                return Array.Empty<Argument>();
            }

            var wantsWeakPremise = answer == ExpectedAnswer.Question;
            return arguments
                .OrderBy(argument => argument.HasWeakPremise == wantsWeakPremise ? 0 : 1)
                .ThenBy(_ => random.Next())
                .Take(PerBrief)
                .ToArray();
        }
    }
}
