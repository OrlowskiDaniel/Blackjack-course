using System.Collections.Generic;
using System.Linq;

namespace Blackjack_course
{
    public enum HighLowState { Choosing, Guessing, Won, Lost }

    // higher or lower: pay to put one card of your deck at stake, then guess if the next card is
    // higher or lower. Every right guess makes the prize better, a wrong one loses it.
    // The prize turns your card into a special card.
    public class HighLowGame
    {
        // the first game in a shop costs this, every next one +1 (back to this after each level)
        public const int BaseCost = 3;
        private const int ChoiceCount = 3;

        // what your card becomes after 1, 2 and 3 right guesses
        public static IReadOnlyList<CardEffect> Prizes { get; } =
            new[] { "SHIELD", "GOLD", "WILD" }.Select(name => CardCatalog.Find(name).Effect).ToList();

        private readonly Deck drawPile = new Deck(); // a normal deck, not the one of the run

        public HighLowState State { get; private set; } = HighLowState.Choosing;
        public IReadOnlyList<Card> Choices { get; }
        public Card Chosen { get; private set; }
        public Card Previous { get; private set; }
        public Card Current { get; private set; }
        public int Correct { get; private set; }

        // the effect you get when you stop now, null without a right guess
        public CardEffect Prize => Correct > 0 && State != HighLowState.Lost ? Prizes[Correct - 1] : null;

        // the choices are normal cards from the deck of the run, all different
        public HighLowGame(Deck runDeck)
        {
            Choices = runDeck.Cards.Where(c => c.Effect == null)
                .GroupBy(c => c.ToString()).Select(group => group.First())
                .OrderBy(c => Deck.RandomBelow(1000000)).Take(ChoiceCount).ToList();
            drawPile.Shuffle();
        }

        public void Choose(Card card)
        {
            if (State != HighLowState.Choosing || !Choices.Contains(card)) return;
            Chosen = card;
            Current = drawPile.Draw();
            State = HighLowState.Guessing;
        }

        // the same rank is always right, an ace is the highest card
        public void Guess(bool higher)
        {
            if (State != HighLowState.Guessing) return;
            Previous = Current;
            Current = drawPile.Draw();
            bool right = Current.Rank == Previous.Rank || Current.Rank > Previous.Rank == higher;
            if (!right)
            {
                State = HighLowState.Lost;
                return;
            }
            Correct++;
            if (Correct == Prizes.Count) State = HighLowState.Won;
        }

        // take the prize instead of guessing again
        public void Stop()
        {
            if (State == HighLowState.Guessing && Correct > 0) State = HighLowState.Won;
        }
    }
}
