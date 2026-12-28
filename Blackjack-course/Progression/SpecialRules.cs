using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Blackjack_course
{
    // the rule of a special level: what it changes, its texts and the look of the table
    public class SpecialRule
    {
        public string Name { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        public string Short { get; set; }             // one line, for levels with two rules
        public Action<TableRules> Change { get; set; } = rules => { };
        public int FewerHands { get; set; }           // taken off the hand limit of the level
        public int MinStage { get; set; } = 1;        // hard rules don't come in the first stages
        public bool LimitsBet { get; set; }           // two of these on one level could leave no bet that is allowed
        public string BackgroundFile { get; set; }    // optional, without the file the felt gets the tint
        public Color Tint { get; set; }
        public Func<ParticleEffect> NewEffect { get; set; } // what moves over the table

        // changes the rules of the level, several special rules can be used on one level
        public void ApplyTo(Level level)
        {
            Change(level.Rules);
            level.HandLimit -= FewerHands;
            level.Effects.Add(NewEffect);
        }
    }

    // every special level of the game. A run uses each one at most once in the base stages.
    // A new special level = a new SpecialRule here
    public static class SpecialRuleCatalog
    {
        private static readonly List<SpecialRule> all = new List<SpecialRule>
        {
            new SpecialRule
            {
                Name = "THE IRON RULE", Line1 = "PUSHES COUNT AS LOSSES.", Line2 = "A TIE WITH THE DEALER TAKES YOUR BET.",
                Short = "PUSHES COUNT AS LOSSES.", Change = r => r.PushLoses = true,
                BackgroundFile = "backgrounds/iron_rule.png", NewEffect = () => new EmberEffect(),
                Tint = Color.FromArgb(90, 150, 30, 30)
            },
            new SpecialRule
            {
                Name = "BLIND DEAL", Line1 = "YOUR FIRST CARD IS DEALT FACE DOWN.", Line2 = "YOU BET WITHOUT SEEING IT.",
                Short = "YOUR FIRST CARD IS FACE DOWN.", Change = r => r.BlindFirstCard = true,
                BackgroundFile = "backgrounds/blind_deal.png", NewEffect = () => new FogEffect(),
                Tint = Color.FromArgb(100, 40, 40, 150)
            },
            new SpecialRule
            {
                Name = "THE GREEDY HOUSE", Line1 = "DEALER HITS UNTIL 18.", Line2 = "DEALER CARD IS HIDDEN WHILE YOU BET.",
                Short = "DEALER HITS UNTIL 18, CARD HIDDEN.", MinStage = 3,
                Change = r => { r.DealerStandsOn = 18; r.HideDealerUpCard = true; },
                BackgroundFile = "backgrounds/greedy_house.png", NewEffect = () => new CoinEffect(),
                Tint = Color.FromArgb(110, 110, 30, 140)
            },
            new SpecialRule
            {
                Name = "PLAIN TABLE", Line1 = "SPECIAL HANDS PAY NOTHING EXTRA.", Line2 = "NO BONUS FOR BLACKJACK, 21, FLUSH...",
                Short = "SPECIAL HANDS PAY NOTHING EXTRA.", Change = r => r.NoSpecialHands = true,
                BackgroundFile = "backgrounds/plain_table.png", NewEffect = () => new DustEffect(),
                Tint = Color.FromArgb(120, 90, 90, 100)
            },
            new SpecialRule
            {
                Name = "EMPTY POCKETS", Line1 = "ITEMS, SKILLS AND SPECIAL CHIPS", Line2 = "DON'T WORK IN THIS LEVEL.",
                Short = "NO ITEMS, SKILLS OR SPECIAL CHIPS.", MinStage = 2, Change = r => r.NoExtras = true,
                BackgroundFile = "backgrounds/empty_pockets.png", NewEffect = () => new SandEffect(),
                Tint = Color.FromArgb(120, 100, 70, 30)
            },
            new SpecialRule
            {
                Name = "TABLE LIMIT", Line1 = "YOU CAN BET AT MOST", Line2 = "A QUARTER OF YOUR CHIPS.",
                Short = "BET AT MOST 1/4 OF YOUR CHIPS.", MinStage = 2, LimitsBet = true, Change = r => r.MaxBetShare = 0.25f,
                BackgroundFile = "backgrounds/table_limit.png", NewEffect = () => new SnowEffect(),
                Tint = Color.FromArgb(100, 20, 110, 130)
            },
            new SpecialRule
            {
                Name = "HIGH ROLLER", Line1 = "YOU HAVE TO BET AT LEAST", Line2 = "A QUARTER OF YOUR CHIPS.",
                Short = "BET AT LEAST 1/4 OF YOUR CHIPS.", LimitsBet = true, Change = r => r.MinBetShare = 0.25f,
                BackgroundFile = "backgrounds/high_roller.png", NewEffect = () => new SparkleEffect(),
                Tint = Color.FromArgb(100, 160, 120, 20)
            },
            new SpecialRule
            {
                Name = "ONE MORE CARD", Line1 = "YOU CAN HIT ONLY ONCE", Line2 = "IN EVERY HAND.",
                Short = "ONLY ONE HIT PER HAND.", Change = r => r.MaxHits = 1,
                BackgroundFile = "backgrounds/one_more_card.png", NewEffect = () => new CardRainEffect(),
                Tint = Color.FromArgb(100, 20, 60, 120)
            },
            new SpecialRule
            {
                Name = "LOAN SHARK", Line1 = "A LOST HAND COSTS", Line2 = "HALF OF YOUR BET EXTRA.",
                Short = "A LOSS COSTS HALF YOUR BET EXTRA.", MinStage = 3, Change = r => r.ExtraLoss = 0.5f,
                BackgroundFile = "backgrounds/loan_shark.png", NewEffect = () => new SharkEffect(),
                Tint = Color.FromArgb(120, 20, 60, 90)
            },
            new SpecialRule
            {
                Name = "SHORT NIGHT", Line1 = "THE CASINO CLOSES EARLY.", Line2 = "YOU GET 2 HANDS LESS.",
                Short = "YOU GET 2 HANDS LESS.", MinStage = 3, FewerHands = 2,
                BackgroundFile = "backgrounds/short_night.png", NewEffect = () => new NightEffect(),
                Tint = Color.FromArgb(150, 10, 10, 50)
            },
        };

        // one rule for each base stage, all different and in a random order every run
        public static List<SpecialRule> PickForStages(int stageCount)
        {
            List<SpecialRule> pool = Shuffled();
            var picked = new List<SpecialRule>();
            for (int stage = 1; stage <= stageCount; stage++)
            {
                SpecialRule rule = pool.First(r => r.MinStage <= stage);
                pool.Remove(rule);
                picked.Add(rule);
            }
            return picked;
        }

        // random rules for one level, all different and with at most one limit on the bet
        public static List<SpecialRule> Pick(int count)
        {
            var picked = new List<SpecialRule>();
            foreach (SpecialRule rule in Shuffled())
                if (picked.Count < count && !(rule.LimitsBet && picked.Any(r => r.LimitsBet))) picked.Add(rule);
            return picked;
        }

        private static List<SpecialRule> Shuffled() => all.OrderBy(r => Deck.RandomBelow(1000000)).ToList();
    }
}
