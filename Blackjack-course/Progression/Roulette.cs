using System.Collections.Generic;
using System.Drawing;

namespace Blackjack_course
{
    // one pocket of the roulette: the stat it upgrades and by how much
    public class RoulettePocket
    {
        public string Label { get; set; }          // short text on the wheel
        public Color Color { get; set; }
        public SpecialHand? Hand { get; set; }     // this special hand gets Amount on its multiplier
        public bool IsLuck { get; set; }           // +1 luck. No hand and no luck = every win gets Amount
        public float Amount { get; set; }
    }

    // where the ball landed and what it was worth. Times is 2 for a lucky spin
    public class RouletteResult
    {
        public int PocketIndex { get; set; }
        public string StatName { get; set; }
        public string AmountText { get; set; }
        public int Times { get; set; }
    }

    // the lucky roulette in the shop: every spin upgrades a random stat for the rest of the run.
    // Balancing: edit the amounts and prices here
    public static class Roulette
    {
        // the first spin in a shop costs this, every next one +1 (back to this after each level)
        public const int SpinBaseCost = 3;

        // every point of luck adds this chance (in %) that a spin counts double
        public const int LuckChancePerPoint = 10;

        // names of the two stats that are not a special hand
        public const string EveryWin = "EVERY WIN";
        public const string Luck = "LUCK";

        // clockwise, the first one is at the top of the wheel. All pockets are equally likely
        public static IReadOnlyList<RoulettePocket> Pockets { get; } = new List<RoulettePocket>
        {
            new RoulettePocket { Label = "BJ",   Color = Pal.Red,    Hand = SpecialHand.Blackjack,   Amount = 0.25f },
            new RoulettePocket { Label = "WIN",  Color = Pal.Ink,    Amount = 0.1f },
            new RoulettePocket { Label = "21",   Color = Pal.Green,  Hand = SpecialHand.TwentyOne,   Amount = 0.25f },
            new RoulettePocket { Label = "5C",   Color = Pal.Ink,    Hand = SpecialHand.FiveCard,    Amount = 0.25f },
            new RoulettePocket { Label = "777",  Color = Pal.Purple, Hand = SpecialHand.TripleSeven, Amount = 0.5f },
            new RoulettePocket { Label = "FL",   Color = Pal.Ink,    Hand = SpecialHand.Flush,       Amount = 0.25f },
            new RoulettePocket { Label = "LUCK", Color = Pal.Orange, IsLuck = true,                  Amount = 1f },
            new RoulettePocket { Label = "PUSH", Color = Pal.Ink,    Hand = SpecialHand.Push,        Amount = 0.1f },
        };
    }
}
