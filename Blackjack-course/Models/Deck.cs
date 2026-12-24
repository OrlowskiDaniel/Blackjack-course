using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Security.Cryptography;

namespace Blackjack_course
{
    public class Deck
    {
        // one random source shared by every deck. a "new Random()" per deck is seeded from the
        // clock, so decks shuffled at the same moment ended up in the same order
        private static readonly RandomNumberGenerator rng = RandomNumberGenerator.Create();

        private List<Card> cards = new List<Card>();

        // how many cards remain
        public int CardsLeft => cards.Count;

        // the remaining cards, read only (used by the deck screen)
        public IReadOnlyList<Card> Cards => cards;

        public Deck()
        {
            FillDeck();
        }

        // a copy of another deck, with fresh cards
        public Deck(Deck other)
        {
            cards = other.cards.Select(c => c.Copy()).ToList();
        }

        public void Add(Card card) => cards.Add(card);

        public bool Remove(Card card) => cards.Remove(card);

        private void FillDeck()
        {
            cards.Clear(); // fresh sart

            int numberedCard = 9; // 2-10
            int faceCards = 4; // jack, queen, king, ace


            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                // card images are loaded once and shared by every deck (see PixelAssets)
                for (int i = 0; i < numberedCard; i++)
                {
                    Rank rank = (Rank)(i + 2); // start from two to get correct numbered cards ranks
                    cards.Add(new Card(rank, suit, PixelAssets.CardFace(rank, suit)));
                }
                for (int j = 0; j < faceCards; j++)
                {
                    Rank rank = (Rank)(j + 11); // start from 11 to get the correct fece cards ranks
                    cards.Add(new Card(rank, suit, PixelAssets.CardFace(rank, suit)));
                }
            }

        }

        public void Shuffle()
        {
            // Fisher-Yates: swap every card with a random one at or before its position
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = RandomBelow(i + 1);
                Card temp = cards[i];
                cards[i] = cards[j];
                cards[j] = temp;
            }
        }

        // random number from 0 up to (not including) max, every value equally likely
        internal static int RandomBelow(int max)
        {
            byte[] bytes = new byte[4];
            uint limit = uint.MaxValue - uint.MaxValue % (uint)max; // a multiple of max
            uint value;
            do
            {
                rng.GetBytes(bytes);
                value = BitConverter.ToUInt32(bytes, 0);
            } while (value >= limit); // retry, otherwise low numbers would be slightly more likely

            return (int)(value % (uint)max);
        }

        public Card Draw()
        {
            if (cards.Count == 0) return null;

            Card cardToReturn = cards[0];
            cards.RemoveAt(0);
            return cardToReturn;
        }
    }
}