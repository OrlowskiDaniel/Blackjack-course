using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Blackjack_course
{
    public class Shoe
    {
        private List<Deck> decks = new List<Deck>();

        public int NumDecks { get; private set; }

        // every deck in the shoe is a copy of this one
        public Deck Template { get; private set; }

        // how many cards a new shoe has
        public int FullCount => NumDecks * Template.CardsLeft;

        // how many cards remain in the shoe
        public int CardsLeft => decks.Sum(d => d.CardsLeft);

        // every card that can still be drawn, from all decks together
        public List<Card> RemainingCards => decks.SelectMany(d => d.Cards).ToList();




        // template: the deck to fill the shoe with, null = a standard 52-card deck
        public Shoe(int numDecks, Deck template = null)
        {
            this.NumDecks = numDecks;
            Template = template ?? new Deck();

            decks = new List<Deck>(); // reset shoe to be empty before adding decks

            for (int i = 0; i < numDecks; i++)
            {
                Console.WriteLine($"Adding deck {i + 1} to shoe.");
                decks.Add(new Deck(Template));
                
            }

        }

        public void Shuffle()
        {
            foreach (Deck d in decks)
            {
                d.Shuffle();
                Console.WriteLine("shuffling deck...");
            }

        }

        // picks the deck the next card comes from. every remaining card in the shoe is
        // equally likely, so the decks are mixed together instead of dealt one by one
        public Deck Draw()
        {
            int cardsLeft = CardsLeft;
            Console.WriteLine($"cards left {cardsLeft} ");
            if (cardsLeft == 0) return null;

            int pick = Deck.RandomBelow(cardsLeft);
            foreach (Deck d in decks)
            {
                if (pick < d.CardsLeft) return d;
                pick -= d.CardsLeft;
            }

            return null;
        }

    }
}