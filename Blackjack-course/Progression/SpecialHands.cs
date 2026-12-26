using System;
using System.Collections.Generic;
using System.Linq;

namespace Blackjack_course
{
    // hand results that have their own multiplier
    public enum SpecialHand { Blackjack, TwentyOne, FiveCard, Flush, TripleSeven, Push }

    // the multiplier stat of one special hand. Base is the starting value,
    // buffs (items, passives) go on top with AddBonus.
    public class SpecialHandStat
    {
        public SpecialHand Kind { get; }
        public string Name { get; }
        public string Description { get; }
        public float Base { get; }
        public float Bonus { get; private set; }
        public float Multiplier => Math.Max(0f, Base + Bonus);

        public SpecialHandStat(SpecialHand kind, string name, string description, float baseMultiplier)
        {
            Kind = kind;
            Name = name;
            Description = description;
            Base = baseMultiplier;
        }

        // +0.5 turns x1.5 into x2; a negative amount takes a buff away again
        public void AddBonus(float amount) => Bonus += amount;
    }

    // all special hand multipliers of one run. A new run starts with fresh base values.
    //  - winning hands: the profit is multiplied. Several specials in one hand multiply each other.
    //  - push: the returned bet is multiplied (x1 = just the bet back, x1.5 = bet + 50%).
    public class SpecialHandStats
    {
        // balancing: edit the base multipliers here
        private readonly List<SpecialHandStat> stats = new List<SpecialHandStat>
        {
            new SpecialHandStat(SpecialHand.Blackjack,   "BLACKJACK", "21 with your first two cards", 1.5f),
            new SpecialHandStat(SpecialHand.TwentyOne,   "21",        "21 with three or more cards",  1.25f),
            new SpecialHandStat(SpecialHand.FiveCard,    "5 CARDS",   "win with five or more cards",  2f),
            new SpecialHandStat(SpecialHand.Flush,       "FLUSH",     "win with 3+ cards of one suit", 1.5f),
            new SpecialHandStat(SpecialHand.TripleSeven, "777",       "exactly three sevens",         3f),
            new SpecialHandStat(SpecialHand.Push,        "PUSH",      "tie with the dealer",          1f),
        };

        public IReadOnlyList<SpecialHandStat> All => stats;

        // flat bonus from skills, added to the stage multiplier of every win
        public float WinBonus { get; private set; }
        public void AddWinBonus(float amount) => WinBonus += amount;

        public SpecialHandStat this[SpecialHand kind] => stats.First(s => s.Kind == kind);

        // the specials a winning hand counts as (empty for a plain win)
        public List<SpecialHandStat> ForWin(Hand hand) => stats.Where(s => Matches(s.Kind, hand)).ToList();

        // multiplier of several specials together, 1 when there are none
        public static float Combine(IEnumerable<SpecialHandStat> specials) =>
            specials.Aggregate(1f, (total, s) => total * s.Multiplier);

        private static bool Matches(SpecialHand kind, Hand hand)
        {
            List<Card> cards = hand.Cards;
            switch (kind)
            {
                case SpecialHand.Blackjack: return hand.IsBlackjack;
                case SpecialHand.TwentyOne: return hand.Total == 21 && !hand.IsBlackjack;
                case SpecialHand.FiveCard: return cards.Count >= 5;
                case SpecialHand.Flush: return cards.Count >= 3 && cards.All(c => c.Suit == cards[0].Suit);
                case SpecialHand.TripleSeven: return cards.Count == 3 && cards.All(c => c.Rank == Rank.Seven);
                default: return false; // push is not a win, the table handles it
            }
        }
    }
}
