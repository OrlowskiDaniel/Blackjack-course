using System;
using System.Drawing;

namespace Blackjack_course
{
    public enum Suit { Spades, Hearts, Diamonds, Clubs }
    public enum Rank
    {
        Two = 2, Three = 3, Four = 4, Five = 5, Six = 6,
        Seven = 7, Eight = 8, Nine = 9, Ten = 10,
        Jack = 11, Queen = 12, King = 13, Ace = 14
    }

    public class Card
    {
        public Rank Rank { get; private set; }
        public Suit Suit { get; private set; }
        public Image CardImage { get; private set; }

        // added to the value by items, 0 for a normal card
        public int Bonus { get; private set; }

        // blackjack value with the item bonus. An ace is 11 here, the hand lowers it when needed
        public int Value => BaseValue + Bonus;

        private int BaseValue
        {
            get
            {
                if (Rank == Rank.Ace) return 11;
                if (Rank >= Rank.Jack) return 10; // all face cards are worth 10
                return (int)Rank;                 // 2-10 are worth their rank value
            }
        }

        public Card(Rank rank, Suit suit, Image image)
        {
            Rank = rank;
            Suit = suit;
            CardImage = image;
        }

        public void AddBonus(int amount) => Bonus += amount;

        // "+1" or "-1"
        public static string BonusText(int bonus) => bonus > 0 ? "+" + bonus : bonus.ToString();

        public override string ToString()
        {
            return $"{Rank} of {Suit}";
        }
    }
}
