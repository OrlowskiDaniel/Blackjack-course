using System.Drawing;

namespace Blackjack_course
{
    // what makes a special card special. The effect only works for the player: when the
    // dealer draws the card it is a normal one, except for DealerBonus.
    // A new kind of card = a new CardEffect in the CardCatalog with other values.
    public class CardEffect
    {
        public string Name { get; set; }        // "GOLD", the card is then called "GOLD SEVEN"
        public string Description { get; set; } // one line for the shop and the deck screen
        public string Symbol { get; set; }      // short text for the tag on the card
        public Color Color { get; set; }

        public float WinMultiplier { get; set; } = 1f; // profit of a won hand is multiplied by this
        public int CoinsOnWin { get; set; }            // shop coins for a won hand
        public float LossRefund { get; set; }          // part of the bet you get back on a loss (0.5 = half)
        public bool IsWild { get; set; }               // worth 1 to 11, whatever gets you closest to 21
        public bool IsWeightless { get; set; }         // worth 0
        public int DealerBonus { get; set; }           // added to the value when the dealer draws the card
    }
}
