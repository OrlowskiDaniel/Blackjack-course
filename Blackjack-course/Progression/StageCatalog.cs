using System.Collections.Generic;
using System.Drawing;

namespace Blackjack_course
{
    // all stages of a run in one place, so balancing means editing numbers here.
    // Each stage: two normal levels, then one special level with its own rule and table.
    public static class StageCatalog
    {
        public const int StartingChips = 500;

        public static List<Stage> Build()
        {
            return new List<Stage>
            {
                // stage 1 is the warm-up: small targets and extra hands to learn the rules
                MakeStage(1, 1.0f, 50, 100, new Level
                {
                    Name = "THE IRON RULE",
                    TargetProfit = 200,
                    HandLimit = 8,
                    Rules = new TableRules { PushLoses = true },
                    EffectLine1 = "PUSHES COUNT AS LOSSES.",
                    EffectLine2 = "A TIE WITH THE DEALER TAKES YOUR BET.",
                    BackgroundFile = "backgrounds/stage1_special.png",
                    Tint = Color.FromArgb(90, 150, 30, 30),
                }, hands1: 10, hands2: 8),
                MakeStage(2, 1.5f, 300, 450, new Level
                {
                    Name = "BLIND DEAL",
                    TargetProfit = 600,
                    Rules = new TableRules { BlindFirstCard = true },
                    EffectLine1 = "YOUR FIRST CARD IS DEALT FACE DOWN.",
                    EffectLine2 = "YOU BET WITHOUT SEEING IT.",
                    BackgroundFile = "backgrounds/stage2_special.png",
                    Tint = Color.FromArgb(100, 40, 40, 150),
                }),
                MakeStage(3, 2.0f, 600, 900, new Level
                {
                    Name = "THE GREEDY HOUSE",
                    TargetProfit = 1200,
                    Rules = new TableRules { DealerStandsOn = 18, HideDealerUpCard = true },
                    EffectLine1 = "DEALER HITS UNTIL 18.",
                    EffectLine2 = "DEALER CARD IS HIDDEN WHILE YOU BET.",
                    BackgroundFile = "backgrounds/stage3_special.png",
                    Tint = Color.FromArgb(110, 110, 30, 140),
                }),
            };
        }

        // hands1/hands2: how many hands the two normal levels allow (default 6)
        private static Stage MakeStage(int number, float multiplier, int target1, int target2, Level special,
                                       int hands1 = 6, int hands2 = 6)
        {
            var stage = new Stage { Number = number, Multiplier = multiplier };
            stage.Levels.Add(new Level { Name = "LEVEL 1", TargetProfit = target1, HandLimit = hands1 });
            stage.Levels.Add(new Level { Name = "LEVEL 2", TargetProfit = target2, HandLimit = hands2 });
            special.Kind = LevelKind.Special;
            stage.Levels.Add(special);

            // the stage multiplier applies to every level of the stage
            foreach (Level level in stage.Levels)
                level.Rules.WinMultiplier = multiplier;

            // coins for clearing: normal levels 3, special levels 5, +1 for every stage after the first
            foreach (Level level in stage.Levels)
                level.CoinReward = (level.IsSpecial ? 5 : 3) + (number - 1);
            return stage;
        }
    }
}
