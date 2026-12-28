using System;
using System.Collections.Generic;

namespace Blackjack_course
{
    // all stages of a run in one place, so balancing means editing numbers here.
    // Each stage: two normal levels, then one special level with a random rule and its own table.
    // After the base stages the player can go on in endless mode.
    public static class StageCatalog
    {
        public const int StartingChips = 500;
        public const int BaseStageCount = 8;

        // the goals of the first stages are set by hand, after them every stage asks this many times more
        private const double StageGrowth = 4;

        // endless: the first stage asks 6 times more than the last one, and that number itself
        // gets 1.5 times bigger every stage: 6, 9, 13.5, 20...
        private const double EndlessGrowth = 6;
        private const double EndlessSpeed = 1.5;
        private const int EndlessRules = 2; // special rules at the same time in a special level

        // wins pay this much more in every stage after the third
        private const float MultiplierStep = 0.25f;
        private const int MaxStageCoins = 5; // the coin reward stops growing here

        public static List<Stage> Build()
        {
            List<SpecialRule> rules = SpecialRuleCatalog.PickForStages(BaseStageCount);
            var stages = new List<Stage>
            {
                // stage 1 is the warm-up: small targets and extra hands to learn the rules
                MakeStage(1, 1.0f, 50, 100, 200, new[] { rules[0] }, 10, 8, 8),
                MakeStage(2, 1.5f, 300, 450, 600, new[] { rules[1] }),
                MakeStage(3, 2.0f, 600, 900, 1200, new[] { rules[2] }),
            };
            while (stages.Count < BaseStageCount)
                stages.Add(MakeNextStage(stages[stages.Count - 1], StageGrowth, new[] { rules[stages.Count] }));
            return stages;
        }

        // the endless stage that comes after this one
        public static Stage BuildEndless(Stage previous)
        {
            int endlessNumber = previous.Number + 1 - BaseStageCount; // 1 for the first endless stage
            return MakeNextStage(previous, EndlessGrowth * Math.Pow(EndlessSpeed, endlessNumber - 1), SpecialRuleCatalog.Pick(EndlessRules));
        }

        private static Stage MakeNextStage(Stage previous, double growth, IList<SpecialRule> rules)
        {
            long goal = Times(previous.Levels[0].TargetProfit, growth);
            return MakeStage(previous.Number + 1, previous.Multiplier + MultiplierStep,
                goal, Times(goal, 1.5), Times(goal, 2), rules);
        }

        // rounded to two digits (145800 -> 150000), and never more than a player can own
        private static long Times(long goal, double factor)
        {
            double value = Math.Min(goal * factor, Money.Max);
            double digits = Math.Pow(10, Math.Max(0, Math.Floor(Math.Log10(value)) - 1));
            return (long)(Math.Round(value / digits) * digits);
        }

        // hands: how many hands the levels allow
        private static Stage MakeStage(int number, float multiplier, long target1, long target2, long specialTarget,
                                       IList<SpecialRule> rules, int hands1 = 6, int hands2 = 6, int specialHands = 6)
        {
            var stage = new Stage { Number = number, Multiplier = multiplier };
            stage.Levels.Add(new Level { Name = "LEVEL 1", TargetProfit = target1, HandLimit = hands1 });
            stage.Levels.Add(new Level { Name = "LEVEL 2", TargetProfit = target2, HandLimit = hands2 });
            stage.Levels.Add(MakeSpecialLevel(rules, specialTarget, specialHands));

            foreach (Level level in stage.Levels)
            {
                // the stage multiplier applies to every level of the stage
                level.Rules.WinMultiplier = multiplier;
                // coins for clearing: normal levels 3, special levels 5, +1 for every stage after the first
                level.CoinReward = (level.IsSpecial ? 5 : 3) + Math.Min(number - 1, MaxStageCoins);
            }
            return stage;
        }

        private static Level MakeSpecialLevel(IList<SpecialRule> rules, long target, int hands)
        {
            bool two = rules.Count > 1;
            var level = new Level
            {
                Name = two ? "DOUBLE TROUBLE" : rules[0].Name,
                Kind = LevelKind.Special,
                TargetProfit = target,
                HandLimit = hands,
                EffectLine1 = two ? rules[0].Short : rules[0].Line1,
                EffectLine2 = two ? rules[1].Short : rules[0].Line2,
                BackgroundFile = rules[0].BackgroundFile,
                Tint = rules[0].Tint,
            };
            foreach (SpecialRule rule in rules) rule.ApplyTo(level);
            return level;
        }
    }
}
