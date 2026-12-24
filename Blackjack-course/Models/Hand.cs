using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blackjack_course
{
    public class Hand
    {
        private List<Card> cards = new List<Card>();
        private bool hasPassed = false; // true when player stood OR busted

        // CanPlay = still in the round (not stood, not bust)
        public bool CanPlay => !hasPassed && Total <= 21;
        public List<Card> Cards => cards;

        public int Total => TotalWith(0);

        // what the total would be if one of the cards was worth this much more (or less)
        public int TotalWith(int extra)
        {
            int total = extra;
            bool hasAce = false;

            foreach (Card c in cards)
            {
                total += c.Value;
                if (c.Rank == Rank.Ace)
                {
                    hasAce = true;
                    total -= 10; // count every ace as 1 first
                }
            }

            // one ace may count as 11 when that doesn't bust (two would always be over 21)
            if (hasAce && total + 10 <= 21) total += 10;
            return total;
        }

        public bool IsBlackjack => cards.Count == 2 && Total == 21; // natural blackjack
        public bool IsBust => Total > 21;

        // returns false if the hit caused a bust
        public bool Hit(Card card)
        {
            cards.Add(card);
            if (Total > 21)
            {
                hasPassed = true; // bust ends the hand automatically
                return false;
            }
            return true;
        }

        public void Stand()
        {
            hasPassed = true;
        }

        public void Reset()
        {
            cards.Clear();
            hasPassed = false;
        }
    }
}