using System;
using System.Collections.Generic;
using System.Linq;

namespace Blackjack_course
{
    // one line of the reward list on the shop screen, e.g. "LEVEL CLEARED  +3"
    public class RewardLine
    {
        public string Label { get; }
        public int Coins { get; }

        public RewardLine(string label, int coins)
        {
            Label = label;
            Coins = coins;
        }
    }

    // the coins paid out for clearing a level, split into lines so the UI can show
    // where every coin came from (later: interest, item bonuses, ...)
    public class LevelReward
    {
        public List<RewardLine> Lines { get; } = new List<RewardLine>();
        public int Total => Lines.Sum(l => l.Coins);
    }

    // how many coins a cleared level pays. Coins are the shop money: separate from chips,
    // so spending them never makes the next level's target harder.
    public static class Rewards
    {
        // overwinning: +1 coin for every full 25% of the target won above it ...
        public const float OverwinStep = 0.25f;
        // ... but never more than this many bonus coins per level
        public const int OverwinCap = 5;

        public static LevelReward ForClearedLevel(Level level, int profit)
        {
            var reward = new LevelReward();
            reward.Lines.Add(new RewardLine(level.IsSpecial ? "SPECIAL LEVEL CLEARED" : "LEVEL CLEARED", level.CoinReward));

            int over = profit - level.TargetProfit;
            int bonus = OverwinBonus(level.TargetProfit, over);
            if (bonus > 0)
                reward.Lines.Add(new RewardLine($"OVERWIN (${over} EXTRA)", bonus));
            return reward;
        }

        public static int OverwinBonus(int target, int over)
        {
            if (over <= 0) return 0;
            int step = Math.Max(1, (int)(target * OverwinStep));
            return Math.Min(OverwinCap, over / step);
        }
    }
}
