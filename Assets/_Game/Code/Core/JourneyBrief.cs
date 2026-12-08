using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Core
{
    public sealed class JourneyBrief
    {
        public const string AsebeiaRumorFlag = "heard_asebeia";

        public JourneyBrief(Act act, IEnumerable<string> concludedDuels, int reputation, DamarisChoice damarisBranch, bool rumorSpread, bool knowsMaieutics)
        {
            Act = act;
            ConcludedDuels = (concludedDuels ?? Array.Empty<string>()).Distinct(StringComparer.Ordinal).OrderBy(id => id, StringComparer.Ordinal).ToArray();
            Reputation = reputation;
            DamarisBranch = damarisBranch;
            RumorSpread = rumorSpread;
            KnowsMaieutics = knowsMaieutics;
        }

        public Act Act { get; }

        public IReadOnlyList<string> ConcludedDuels { get; }

        public int Reputation { get; }

        public DamarisChoice DamarisBranch { get; }

        public bool RumorSpread { get; }

        public bool KnowsMaieutics { get; }

        public static JourneyBrief From(SaveData save)
        {
            save ??= new SaveData();
            return new JourneyBrief(
                save.ActFlag,
                StoryPressure.ConcludedDuels(save),
                save.Reputation,
                save.DamarisBranch,
                save.Flags.ContainsKey(AsebeiaRumorFlag) || StoryPressure.TryRead(save, StoryPressure.RumorFlag, out _),
                save.Flags.ContainsKey(ActionUnlocks.MaieuticsFlag));
        }

        public bool HasFaced(string opponentId) => opponentId != null && ConcludedDuels.Contains(opponentId);
    }
}
