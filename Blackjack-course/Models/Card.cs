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

        // special cards from the shop have an effect, null for a normal card
        public CardEffect Effect { get; private set; }

        // the dealer has this card, so its effect doesn't help the player
        public bool HeldByDealer { get; private set; }

        // the effect while it works for the player, otherwise null
        public CardEffect ActiveEffect => HeldByDealer ? null : Effect;

        public bool IsWild => ActiveEffect != null && ActiveEffect.IsWild;

        // counts as 1 or 11 (not when an effect decides the value)
        public bool IsAce => Rank == Rank.Ace && !IsWild && !IsWeightless;

        private bool IsWeightless => ActiveEffect != null && ActiveEffect.IsWeightless;

        // blackjack value with the item bonus. An ace or wild card is 11 here, the hand lowers it when needed
        public int Value => BaseValue + Bonus;

        private int BaseValue
        {
            get
            {
                if (IsWeightless) return 0;
                if (IsWild || Rank == Rank.Ace) return 11;
                if (Rank >= Rank.Jack) return 10; // all face cards are worth 10
                return (int)Rank;                 // 2-10 are worth their rank value
            }
        }

        public Card(Rank rank, Suit suit, Image image, CardEffect effect = null)
        {
            Rank = rank;
            Suit = suit;
            CardImage = image;
            Effect = effect;
        }

        // a fresh card: same rank, suit and effect, without the item bonus
        public Card Copy() => new Card(Rank, Suit, CardImage, Effect);

        public void GiveToDealer()
        {
            if (HeldByDealer) return;
            HeldByDealer = true;
            if (Effect != null) Bonus += Effect.DealerBonus;
        }

        public void AddBonus(int amount) => Bonus += amount;

        // "+1" or "-1"
        public static string BonusText(int bonus) => bonus > 0 ? "+" + bonus : bonus.ToString();

        // "GOLD SEVEN", for the shop and the deck screen
        public string Title => (Effect == null ? "" : Effect.Name + " ") + Rank.ToString().ToUpper();

        public override string ToString()
        {
            return Effect == null ? $"{Rank} of {Suit}" : $"{Effect.Name} {Rank} of {Suit}";
        }
    }
}
