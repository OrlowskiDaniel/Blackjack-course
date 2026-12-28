using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    // a game in the game room: picture, name, what it upgrades and the price
    public class GameCard : PixelControl
    {
        private readonly string title, line1, line2, key;
        private readonly Color color;
        private readonly Action<Graphics, Rectangle> paintIcon;
        private int cost;
        private bool hover;

        public GameCard(string title, string line1, string line2, string key, Color color, Action<Graphics, Rectangle> paintIcon)
        {
            this.title = title;
            this.line1 = line1;
            this.line2 = line2;
            this.key = key;
            this.color = color;
            this.paintIcon = paintIcon;
            Cursor = Cursors.Hand;
        }

        public void SetCost(int coins)
        {
            cost = coins;
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);
            PixelAssets.FillNotched(g, hover ? Pal.Gold : color, outer, 6);
            PixelAssets.FillNotched(g, PixelAssets.Darken(color, hover ? 0.65f : 0.78f), Rectangle.Inflate(outer, -4, -4), 4);
            paintIcon(g, new Rectangle(0, 18, Width, 96));

            PixelAssets.DrawText(g, title, PixelAssets.Font(18f), Pal.Cream, new Rectangle(0, 122, Width, 28));
            PixelAssets.DrawText(g, line1, PixelAssets.Font(12f), Pal.Cream, new Rectangle(0, 154, Width, 20));
            PixelAssets.DrawText(g, line2, PixelAssets.Font(12f), Pal.Muted, new Rectangle(0, 174, Width, 20));
            PixelAssets.DrawText(g, $"{cost} COINS", PixelAssets.Font(16f), Pal.Gold, new Rectangle(0, 202, Width, 26));
            PixelAssets.DrawText(g, key, PixelAssets.Font(12f), Pal.Muted, new Rectangle(12, 10, 30, 18), StringAlignment.Near);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    }

    // shop overlay to pick a game. A new game = a new screen and a new card here
    public class GameRoomScreen : OverlayScreen
    {
        private readonly PixelLabel coins;
        private readonly GameCard roulette, highLow, dice;

        public event EventHandler RouletteRequested;
        public event EventHandler HighLowRequested;
        public event EventHandler DiceRequested;

        public GameRoomScreen() : base(new Size(960, 440))
        {
            Window.AccentColor = Pal.Orange;
            AddLabel("GAME ROOM", 32f, Pal.Gold, new Rectangle(20, 16, 920, 44));
            coins = AddLabel("", 18f, Pal.Gold, new Rectangle(20, 62, 920, 30));

            roulette = AddCard(0, new GameCard("LUCKY ROULETTE", "UPGRADES A RANDOM STAT", "ALWAYS A PRIZE", "1", Pal.Purple,
                (g, r) => PixelAssets.DrawScaled(g, PixelAssets.Load("roulette/icon.png"), r.X + r.Width / 2 - 48, r.Y, 3)));
            highLow = AddCard(1, new GameCard("HIGHER OR LOWER", "UPGRADES A CARD OF YOUR DECK", "GUESS WRONG AND WIN NOTHING", "2", Pal.Blue,
                (g, r) =>
                {
                    int x = r.X + r.Width / 2;
                    PixelAssets.DrawScaled(g, PixelAssets.CardFace(Rank.Seven, Suit.Hearts), x - 68, r.Y + 4, 1);
                    PixelAssets.DrawScaled(g, PixelAssets.CardBack, x + 4, r.Y + 4, 1);
                }));
            dice = AddCard(2, new GameCard("DICE TABLE", "GIVES AN ITEM MORE USES", "A LOW ROLL BREAKS THE ITEM", "3", Pal.Red,
                (g, r) =>
                {
                    int x = r.X + r.Width / 2;
                    DiceView.DrawDie(g, new Rectangle(x - 76, r.Y + 14, 68, 68), 5);
                    DiceView.DrawDie(g, new Rectangle(x + 8, r.Y + 14, 68, 68), 6);
                }));
            roulette.Click += (s, e) => RouletteRequested?.Invoke(this, EventArgs.Empty);
            highLow.Click += (s, e) => HighLowRequested?.Invoke(this, EventArgs.Empty);
            dice.Click += (s, e) => DiceRequested?.Invoke(this, EventArgs.Empty);
            AddCloseButton(new Rectangle(360, 362, 240, 54));
        }

        private GameCard AddCard(int index, GameCard card)
        {
            card.Bounds = new Rectangle(28 + index * 304, 104, 296, 240);
            Window.Controls.Add(card);
            return card;
        }

        public void Open(Bitmap snapshot, RunState run)
        {
            coins.Text = $"COINS: {run.Coins}";
            roulette.SetCost(run.SpinCost);
            highLow.SetCost(run.HighLowCost);
            dice.SetCost(run.RollCost);
            ShowWindow(snapshot);
        }

        public override bool HandleKey(Keys key)
        {
            switch (key)
            {
                case Keys.D1: case Keys.NumPad1: RouletteRequested?.Invoke(this, EventArgs.Empty); return true;
                case Keys.D2: case Keys.NumPad2: HighLowRequested?.Invoke(this, EventArgs.Empty); return true;
                case Keys.D3: case Keys.NumPad3: DiceRequested?.Invoke(this, EventArgs.Empty); return true;
                default: return false;
            }
        }
    }

    // the possible results of a game, one per row, with the one you have now in gold
    public class PrizeList : PixelControl
    {
        private class Row
        {
            public string Name, Description;
            public Color Color;
        }

        private const int RowHeight = 62;
        private readonly List<Row> rows = new List<Row>();
        private int highlighted = -1;

        public PrizeList(int width, int rowCount)
        {
            Size = new Size(width, rowCount * RowHeight);
        }

        public void Add(string name, string description, Color color) =>
            rows.Add(new Row { Name = name, Description = description, Color = color });

        // -1 = none
        public void Highlight(int index)
        {
            highlighted = index;
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                bool marked = i == highlighted;
                var r = new Rectangle(0, i * RowHeight, Width - 1, RowHeight - 6);
                if (marked) PixelAssets.FillNotched(g, Pal.Gold, r);
                PixelAssets.FillNotched(g, marked ? PixelAssets.Darken(Pal.Gold, 0.75f) : Color.FromArgb(255, 36, 31, 52),
                    marked ? Rectangle.Inflate(r, -3, -3) : r);
                PixelAssets.DrawText(g, rows[i].Name, PixelAssets.Font(16f), marked ? Pal.Gold : rows[i].Color,
                    new Rectangle(14, r.Y + 6, Width - 28, 24), StringAlignment.Near);
                PixelAssets.DrawText(g, rows[i].Description, PixelAssets.Font(12f), marked ? Pal.Cream : Pal.Muted,
                    new Rectangle(14, r.Y + 31, Width - 28, 18), StringAlignment.Near);
            }
        }
    }
}
