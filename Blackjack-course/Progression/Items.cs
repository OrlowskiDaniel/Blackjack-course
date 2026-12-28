using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Blackjack_course
{
    // a single-use item. Bought in the shop, kept in an item slot, and used during
    // your turn: it changes the value of the last card you were dealt.
    public class Item
    {
        public string Name { get; }
        public int CardBonus { get; } // added to the card value, negative makes it lower
        public int Price { get; }

        // pixel art from Resources/items, null when the file is missing
        public Image Icon { get; }

        // short text for the slot, e.g. "+1"
        public string Symbol => Card.BonusText(CardBonus);

        public Item(string name, int cardBonus, int price, string iconName)
        {
            Name = name;
            CardBonus = cardBonus;
            Price = price;
            Icon = PixelAssets.Load($"items/{iconName}.png");
        }
    }

    // an item the player owns, with the uses that are left. Normally one, the dice table can add more
    public class ItemSlot
    {
        public Item Item { get; }
        public int Uses { get; private set; } = 1;

        public ItemSlot(Item item)
        {
            Item = item;
        }

        public void AddUses(int amount) => Uses = Math.Min(ItemDice.MaxUses, Uses + amount);
        public void TakeUse() => Uses--;
    }

    // every item the shop can sell. Balancing: edit the values and prices here
    public static class ItemCatalog
    {
        private static readonly List<Item> all = new List<Item>
        {
            new Item("PLUS ONE",     1, 2, "clover"),
            new Item("PLUS TWO",     2, 3, "horseshoe"),
            new Item("PLUS THREE",   3, 4, "crown"),
            new Item("MINUS ONE",   -1, 2, "scissors"),
            new Item("MINUS TWO",   -2, 3, "potion"),
            new Item("MINUS THREE", -3, 4, "anvil"),
        };

        // random items, all different
        public static List<Item> Pick(int count)
        {
            var pool = all.ToList();
            var picked = new List<Item>();
            while (picked.Count < count && pool.Count > 0)
            {
                int i = Deck.RandomBelow(pool.Count);
                picked.Add(pool[i]);
                pool.RemoveAt(i);
            }
            return picked;
        }
    }
}
