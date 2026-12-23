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

        // how many cards remain in the shoe
        public int CardsLeft => decks.Sum(d => d.CardsLeft);

        // every card that can still be drawn, from all decks together
        public List<Card> RemainingCards => decks.SelectMany(d => d.Cards).ToList();




        public Shoe(int numDecks) 
        {
            this.NumDecks = numDecks;

            decks = new List<Deck>(); // reset shoe to be empty before adding decks

            for (int i = 0; i < numDecks; i++)
            {
                Console.WriteLine($"Adding deck {i + 1} to shoe.");
                decks.Add(new Deck());
                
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
        public Deck Draw()
        {
            foreach (Deck d in decks) {
                Console.WriteLine(
                    $"cards left {CardsLeft} ");
                if (d.CardsLeft > 0)
                {
                    return d;
                }
            }

            return null;
        }

    }
}