using System;
using System.Collections.Generic;
using System.Linq;

namespace Blackjack_course
{
    // a kind of special card the shop can sell: the effect, the price, how many copies
    // you get and which ranks it can have
    public class CardKind
    {
        public CardEffect Effect { get; set; }
        public int Price { get; set; }
        public int Copies { get; set; } = 3;
        public Rank LowestRank { get; set; } = Rank.Two;
        public Rank HighestRank { get; set; } = Rank.Ace;

        // a card of this kind with a random rank and suit
        public Card RollCard()
        {
            var rank = (Rank)((int)LowestRank + Deck.RandomBelow(HighestRank - LowestRank + 1));
            var suit = (Suit)Deck.RandomBelow(Enum.GetValues(typeof(Suit)).Length);
            return new Card(rank, suit, PixelAssets.CardFace(rank, suit), Effect);
        }
    }

    // every special card the shop can sell. Balancing: edit the values and prices here
    public static class CardCatalog
    {
        private static readonly List<CardKind> all = new List<CardKind>
        {
            new CardKind
            {
                Price = 5,
                Effect = new CardEffect { Name = "GOLD", Description = "WINS PAY X2", Symbol = "X2", Color = Pal.Orange, WinMultiplier = 2f }
            },
            new CardKind
            {
                Price = 4,
                Effect = new CardEffect { Name = "COIN", Description = "+1 COIN WHEN YOU WIN", Symbol = "C", Color = Pal.Green, CoinsOnWin = 1 }
            },
            new CardKind
            {
                Price = 4,
                Effect = new CardEffect { Name = "SHIELD", Description = "LOSE ONLY HALF YOUR BET", Symbol = "1/2", Color = Pal.Blue, LossRefund = 0.5f }
            },
            new CardKind
            {
                Price = 7, Copies = 2,
                Effect = new CardEffect { Name = "WILD", Description = "WORTH 1 TO 11, BEST FOR YOU", Symbol = "W", Color = Pal.Purple, IsWild = true }
            },
            new CardKind
            {
                // only high cards, a low trap would help the dealer
                Price = 5, LowestRank = Rank.Ten, HighestRank = Rank.King,
                Effect = new CardEffect { Name = "TRAP", Description = "+5 WHEN THE DEALER HAS IT", Symbol = "T", Color = Pal.Red, DealerBonus = 5 }
            },
            new CardKind
            {
                Price = 3,
                Effect = new CardEffect { Name = "FEATHER", Description = "WORTH 0 IN YOUR HAND", Symbol = "0", Color = Pal.Gray, IsWeightless = true }
            },
        };

        public static CardKind Find(string name) => all.First(k => k.Effect.Name == name);

        // random kinds, all different
        public static List<CardKind> Pick(int count) => all.OrderBy(k => Deck.RandomBelow(1000000)).Take(count).ToList();
    }
}
