using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Blackjack_course
{
    // one big card with a text under it, can be clickable
    public class CardView : PixelControl
    {
        private Card card;
        private string caption = "";
        private bool selectable, hover;

        public Card Card => card;

        public CardView()
        {
            Size card = PixelAssets.CardSize;
            Size = new Size(card.Width * PixelAssets.Scale + 12, card.Height * PixelAssets.Scale + 38);
        }

        // shownCard = null shows the back of a card
        public void Show(Card shownCard, string text, bool canSelect = false)
        {
            card = shownCard;
            caption = text;
            selectable = canSelect;
            Cursor = selectable ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            var frame = new Rectangle(0, 0, Width - 1, Height - 27);
            if (selectable) PixelAssets.FillNotched(g, hover ? Pal.Gold : Pal.PanelBorder, frame);
            if (card == null) PixelAssets.DrawScaled(g, PixelAssets.CardBack, 6, 6);
            else CardArt.Draw(g, card, 6, 6, PixelAssets.Scale);
            PixelAssets.DrawText(g, caption, PixelAssets.Font(12f), Pal.Cream, new Rectangle(0, Height - 22, Width, 20));
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    }

    // shop overlay for the higher or lower game, the rules are in HighLowGame
    public class HighLowScreen : OverlayScreen
    {
        private readonly PixelLabel coins, info;
        private readonly CardView[] cards = new CardView[3];
        private readonly PrizeList prizes = new PrizeList(350, HighLowGame.Prizes.Count) { Location = new Point(480, 146) };
        private readonly PixelButton higherBtn, lowerBtn, takeBtn, againBtn;
        private RunState run;

        // fired after coins were paid or the deck changed
        public event EventHandler Changed;

        public HighLowScreen() : base(new Size(860, 470))
        {
            Window.AccentColor = Pal.Blue;
            AddLabel("HIGHER OR LOWER", 32f, Pal.Gold, new Rectangle(20, 16, 820, 44));
            info = AddLabel("", 16f, Pal.Cream, new Rectangle(20, 64, 820, 30));
            coins = AddLabel("", 18f, Pal.Gold, new Rectangle(480, 108, 350, 30));

            for (int i = 0; i < cards.Length; i++)
            {
                cards[i] = new CardView { Location = new Point(30 + i * 148, 108) };
                cards[i].Click += (s, e) => Choose(((CardView)s).Card);
                Window.Controls.Add(cards[i]);
            }
            for (int i = 0; i < HighLowGame.Prizes.Count; i++)
                prizes.Add($"{i + 1} RIGHT: {HighLowGame.Prizes[i].Name}", HighLowGame.Prizes[i].Description, HighLowGame.Prizes[i].Color);
            Window.Controls.Add(prizes);

            higherBtn = AddButton("HIGHER", "H", Pal.Red, new Rectangle(30, 380, 180, 62), () => Guess(true));
            lowerBtn = AddButton("LOWER", "L", Pal.Blue, new Rectangle(220, 380, 180, 62), () => Guess(false));
            takeBtn = AddButton("TAKE PRIZE", "T", Pal.Orange, new Rectangle(410, 380, 220, 62), Take);
            againBtn = AddButton("PLAY AGAIN", "SPACE", Pal.Purple, new Rectangle(30, 380, 370, 62), NewGame);
            AddCloseButton(new Rectangle(650, 380, 180, 62));
        }

        private PixelButton AddButton(string text, string key, Color color, Rectangle bounds, Action onClick)
        {
            var button = new PixelButton { Text = text, Hint = key, FaceColor = color, FontPixelSize = 18f, Bounds = bounds };
            button.Click += (s, e) => onClick();
            Window.Controls.Add(button);
            return button;
        }

        public void Open(Bitmap snapshot, RunState runState)
        {
            run = runState;
            NewGame();
            ShowWindow(snapshot);
        }

        private void NewGame()
        {
            run.OpenHighLow();
            RefreshGame();
        }

        private void Choose(Card card)
        {
            if (card == null || !run.StartHighLow(card)) return;
            RefreshGame();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        private void Guess(bool higher)
        {
            run.GuessHighLow(higher);
            RefreshGame();
            if (run.HighLow.State == HighLowState.Won) Changed?.Invoke(this, EventArgs.Empty);
        }

        private void Take()
        {
            run.StopHighLow();
            RefreshGame();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        private void RefreshGame()
        {
            HighLowGame game = run.HighLow;
            bool choosing = game.State == HighLowState.Choosing, guessing = game.State == HighLowState.Guessing;
            coins.Text = $"COINS: {run.Coins}";
            prizes.Highlight(game.Prize != null ? game.Correct - 1 : -1);

            for (int i = 0; i < cards.Length; i++) cards[i].Visible = !choosing || i < game.Choices.Count;
            if (choosing)
                for (int i = 0; i < game.Choices.Count; i++)
                    cards[i].Show(game.Choices[i], "FROM YOUR DECK", run.CanPlayHighLow);
            else
            {
                // your card already shows the prize you would get now
                Card mine = game.Chosen;
                cards[0].Show(game.Prize == null ? mine : new Card(mine.Rank, mine.Suit, mine.CardImage, game.Prize), "YOUR CARD");
                cards[1].Show(game.Previous, game.Previous == null ? "" : "BEFORE");
                cards[2].Show(game.Current, "NOW");
            }

            higherBtn.Visible = lowerBtn.Visible = takeBtn.Visible = guessing;
            takeBtn.Enabled = game.Correct > 0;
            againBtn.Visible = game.State == HighLowState.Won || game.State == HighLowState.Lost;
            info.Text = InfoText(game);
            info.ForeColor = game.State == HighLowState.Won ? Pal.Green : game.State == HighLowState.Lost ? Pal.Red : Pal.Cream;
        }

        private string InfoText(HighLowGame game)
        {
            switch (game.State)
            {
                case HighLowState.Choosing:
                    if (game.Choices.Count == 0) return "NO NORMAL CARDS LEFT IN YOUR DECK";
                    return run.CanPlayHighLow ? $"PICK THE CARD YOU WANT TO UPGRADE - COSTS {run.HighLowCost}"
                                              : $"YOU NEED {run.HighLowCost} COINS TO PLAY";
                case HighLowState.Guessing:
                    return (game.Correct > 0 ? "RIGHT! " : "") + "IS THE NEXT CARD HIGHER OR LOWER? SAME IS ALWAYS RIGHT";
                case HighLowState.Won: return $"YOUR {game.Chosen.Title} IS NOW A {game.Prize.Name} CARD!";
                default: return "WRONG! YOUR CARD STAYS THE SAME";
            }
        }

        // ENTER or SPACE only starts a new game, so it never guesses or closes by accident
        public override void Accept()
        {
            if (againBtn.Visible) NewGame();
        }

        public override bool HandleKey(Keys key)
        {
            switch (key)
            {
                case Keys.H: case Keys.Up: Guess(true); return true;
                case Keys.L: case Keys.Down: Guess(false); return true;
                case Keys.T: Take(); return true;
                case Keys.D1: case Keys.NumPad1: ChooseIndex(0); return true;
                case Keys.D2: case Keys.NumPad2: ChooseIndex(1); return true;
                case Keys.D3: case Keys.NumPad3: ChooseIndex(2); return true;
                default: return false;
            }
        }

        private void ChooseIndex(int index) => Choose(run.HighLow.Choices.ElementAtOrDefault(index));

        // leaving takes the prize you have. Without one the game stays open until you come back
        public override void Close()
        {
            if (Visible) Take();
            base.Close();
        }
    }
}
