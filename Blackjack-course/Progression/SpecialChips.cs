using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Blackjack_course
{
    // a chip with an effect. Bought in the shop, kept in the chip rack and laid on top of
    // your bet: the effect works for that hand and the chip is gone afterwards.
    // A new kind of chip = a new SpecialChip in the ChipCatalog with other values.
    public class SpecialChip
    {
        public string Name { get; set; }
        public string Description { get; set; } // one line for the shop and the chip rack
        public string IconName { get; set; }    // file in Resources/chips/special
        public Color Color { get; set; }
        public int Price { get; set; }
        public int Copies { get; set; } = 2;    // how many you get for the price

        public float WinMultiplier { get; set; } = 1f; // profit of a won hand is multiplied by this
        public float LossRefund { get; set; }          // part of the bet you get back on a loss (1 = all of it)
        public float ExtraLoss { get; set; }           // a loss costs this part of the bet on top
        public int CoinsOnWin { get; set; }            // shop coins for a won hand
        public bool TiesWin { get; set; }              // a tie with the dealer counts as a win
        public bool FreeHand { get; set; }             // the hand doesn't count for the hand limit of the level

        // null when the file is missing
        public Image Icon => PixelAssets.Load($"chips/special/{IconName}.png");
    }

    // chips of one kind in the rack of the player
    public class ChipStack
    {
        public SpecialChip Chip { get; }
        public int Count { get; private set; }

        public ChipStack(SpecialChip chip)
        {
            Chip = chip;
        }

        public void Add(int amount) => Count += amount;
        public void TakeOne() => Count--;
    }

    // every special chip the shop can sell. Balancing: edit the values and prices here
    public static class ChipCatalog
    {
        private static readonly List<SpecialChip> all = new List<SpecialChip>
        {
            new SpecialChip
            {
                Name = "DOUBLE", Description = "A WIN PAYS X2", IconName = "double",
                Color = Pal.Orange, Price = 4, WinMultiplier = 2f
            },
            new SpecialChip
            {
                Name = "INSURANCE", Description = "YOUR BET COMES BACK IF YOU LOSE", IconName = "insurance",
                Color = Pal.Blue, Price = 4, LossRefund = 1f
            },
            new SpecialChip
            {
                Name = "COIN", Description = "+3 SHOP COINS IF YOU WIN", IconName = "coin",
                Color = Pal.Green, Price = 3, CoinsOnWin = 3
            },
            new SpecialChip
            {
                Name = "TIE", Description = "A TIE COUNTS AS A WIN", IconName = "tie",
                Color = Pal.Cream, Price = 3, Copies = 3, TiesWin = true
            },
            new SpecialChip
            {
                Name = "DEVIL", Description = "WIN PAYS X3, LOSS COSTS DOUBLE", IconName = "devil",
                Color = Pal.Red, Price = 4, WinMultiplier = 3f, ExtraLoss = 1f
            },
            new SpecialChip
            {
                Name = "TIME", Description = "THIS HAND IS FREE, NO HAND USED", IconName = "time",
                Color = Pal.Muted, Price = 3, FreeHand = true
            },
        };

        // random chips, all different
        public static List<SpecialChip> Pick(int count) => all.OrderBy(c => Deck.RandomBelow(1000000)).Take(count).ToList();
    }
}
