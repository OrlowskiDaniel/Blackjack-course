namespace Blackjack_course
{
    // what two dice did with an item
    public class DiceResult
    {
        public int Die1 { get; set; }
        public int Die2 { get; set; }
        public int Total => Die1 + Die2;
        public string ItemName { get; set; }
        public int ExtraUses => ItemDice.ExtraUses(Total);
        public bool Breaks => ExtraUses == 0;
    }

    // the dice table: roll two dice for an item. A good roll gives it more uses, a bad one breaks it.
    // Balancing: edit the numbers here
    public static class ItemDice
    {
        // the first roll in a shop costs this, every next one +1 (back to this after each level)
        public const int BaseCost = 2;

        public const int OneUseFrom = 6;  // this total or more: +1 use, below it the item breaks
        public const int TwoUsesFrom = 9; // this total or more: +2 uses
        public const int MaxUses = 5;     // an item with this many can't be rolled for

        // 0 = the item breaks
        public static int ExtraUses(int total) => total >= TwoUsesFrom ? 2 : total >= OneUseFrom ? 1 : 0;

        public static DiceResult Roll(Item item) => new DiceResult
        {
            Die1 = 1 + Deck.RandomBelow(6),
            Die2 = 1 + Deck.RandomBelow(6),
            ItemName = item.Name
        };
    }
}
