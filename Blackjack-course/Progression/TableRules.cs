namespace Blackjack_course
{
    // the rules a Table plays by. Normal levels use the defaults,
    // special levels change one or more of them to make the level harder.
    public class TableRules
    {
        // profit on a win is multiplied by this (stage multiplier): bet 50, x1.5 -> win 75
        public float WinMultiplier { get; set; } = 1f;

        // dealer keeps hitting until reaching this total (standard blackjack: 17)
        public int DealerStandsOn { get; set; } = 17;

        // a tie is counted as a loss instead of giving the bet back
        public bool PushLoses { get; set; }

        // your first card is dealt face down, so you bet without seeing it
        public bool BlindFirstCard { get; set; }

        // the dealer's first card is face down too, so you bet without a dealer card to read
        public bool HideDealerUpCard { get; set; }

        public static TableRules Default => new TableRules();
    }
}
