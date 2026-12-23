using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Blackjack_course
{
    // the deck lying on the table: a pile of face-down cards that gets thinner
    // while cards are drawn. Clicking it opens the DeckScreen.
    public class DeckPile : PixelControl
    {
        private const int MaxLayers = 5;
        private const int LayerStep = 3; // times the card scale
        private const int LabelHeight = 40;

        private bool hover;
        private int cardsLeft;
        private int fullCount = 52;

        public DeckPile()
        {
            Size = new Size(168, 152);
            Cursor = Cursors.Hand;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CardsLeft => cardsLeft;

        public void SetCount(int left, int full)
        {
            if (left == cardsLeft && full == fullCount) return;
            cardsLeft = left;
            fullCount = Math.Max(1, full);
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            Size card = PixelAssets.CardSize;
            // the big 2x card when there is room for it, otherwise the native size
            int bigHeight = (card.Height + (MaxLayers - 1) * LayerStep) * PixelAssets.Scale + LabelHeight;
            int scale = Height >= bigHeight ? PixelAssets.Scale : 1;
            int step = LayerStep * scale;
            int w = card.Width * scale, h = card.Height * scale;
            int layers = (int)Math.Ceiling(MaxLayers * Math.Min(1.0, (double)cardsLeft / fullCount));
            int x = (Width - w - (MaxLayers - 1) * step) / 2;
            int bottom = Height - LabelHeight - h;

            for (int i = 0; i < layers; i++)
            {
                bool top = i == layers - 1;
                int lift = top && hover ? 5 : 0;
                int cx = x + i * step, cy = bottom - i * step - lift;
                if (PixelAssets.CardBack != null) PixelAssets.DrawScaled(g, PixelAssets.CardBack, cx, cy, scale);
                else PixelAssets.FillNotched(g, Pal.Red, new Rectangle(cx, cy, w, h));
            }

            PixelAssets.DrawText(g, $"DECK: {cardsLeft}", PixelAssets.Font(16f), hover ? Color.White : Pal.Gold,
                new Rectangle(0, Height - LabelHeight + 2, Width, 20));
            PixelAssets.DrawText(g, "CLICK OR D", PixelAssets.Font(12f), Pal.Muted,
                new Rectangle(0, Height - 18, Width, 16));
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    }

    // every card of the deck in a suit x rank grid, with how many of each are left
    public class DeckGrid : PixelControl
    {
        private const int HeaderHeight = 24;
        private const int Gap = 8;

        private static readonly Rank[] ranks = (Rank[])Enum.GetValues(typeof(Rank));
        private static readonly Suit[] suits = (Suit[])Enum.GetValues(typeof(Suit));
        private ILookup<string, Card> cards = new Card[0].ToLookup(c => c.ToString());

        public DeckGrid()
        {
            Size card = PixelAssets.CardSize;
            Size = new Size(ranks.Length * (card.Width + Gap), HeaderHeight + suits.Length * (card.Height + Gap));
        }

        public void SetCards(IEnumerable<Card> remaining)
        {
            cards = remaining.ToLookup(c => c.ToString());
            Invalidate();
        }

        private int CountOf(Rank rank, Suit suit) => cards[$"{rank} of {suit}"].Count();

        private static string RankText(Rank rank) =>
            rank <= Rank.Ten ? ((int)rank).ToString() : rank.ToString().Substring(0, 1);

        protected override void PaintPixel(Graphics g)
        {
            Size card = PixelAssets.CardSize;
            for (int col = 0; col < ranks.Length; col++)
            {
                int x = col * (card.Width + Gap) + Gap / 2;
                int rankTotal = suits.Sum(s => CountOf(ranks[col], s));
                PixelAssets.DrawText(g, $"{RankText(ranks[col])}: {rankTotal}", PixelAssets.Font(14f),
                    rankTotal > 0 ? Pal.Cream : Pal.Red, new Rectangle(x - Gap / 2, 0, card.Width + Gap, HeaderHeight - 4));

                for (int row = 0; row < suits.Length; row++)
                {
                    int y = HeaderHeight + row * (card.Height + Gap);
                    int count = CountOf(ranks[col], suits[row]);
                    var face = new Rectangle(x, y, card.Width, card.Height);
                    PixelAssets.DrawScaled(g, PixelAssets.CardFace(ranks[col], suits[row]), x, y, 1);
                    if (count == 0) PixelAssets.FillNotched(g, Color.FromArgb(200, Pal.Ink), face);

                    var tag = new Rectangle(face.Right - 32, face.Bottom - 20, 32, 20);
                    PixelAssets.FillNotched(g, Pal.Ink, tag, 2);
                    PixelAssets.DrawText(g, "X" + count, PixelAssets.Font(14f), count > 0 ? Pal.Gold : Pal.Red, tag,
                        StringAlignment.Center, StringAlignment.Center, 0);
                }
            }
        }
    }

    // full-window overlay that shows which cards are still in the deck
    public class DeckScreen : Panel
    {
        private Bitmap backdrop;
        private readonly PixelPanel window = new PixelPanel { AccentColor = Pal.Gold, Size = new Size(1000, 610) };
        private readonly PixelLabel title = new PixelLabel
        {
            Text = "YOUR DECK", FontPixelSize = 32f, ForeColor = Pal.Gold,
            Bounds = new Rectangle(20, 16, 960, 44), TextAlign = ContentAlignment.MiddleCenter
        };
        private readonly PixelLabel info = new PixelLabel
        {
            FontPixelSize = 14f, Bounds = new Rectangle(20, 62, 960, 24), TextAlign = ContentAlignment.MiddleCenter
        };
        private readonly DeckGrid grid = new DeckGrid();
        private readonly PixelButton closeBtn = new PixelButton
        {
            Text = "CLOSE", Hint = "ESC", FaceColor = Pal.Green, FontPixelSize = 18f, Bounds = new Rectangle(380, 536, 240, 54)
        };

        public bool IsOpen => Visible;

        public DeckScreen()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint, true);
            BackColor = Pal.Ink;
            Visible = false;

            grid.Location = new Point((window.Width - grid.Width) / 2, 100);
            window.Controls.AddRange(new Control[] { title, info, grid, closeBtn });
            Controls.Add(window);

            closeBtn.Click += (s, e) => Close();
            Click += (s, e) => Close(); // clicking next to the window also closes it
        }

        // faceDown = cards on the table the player can't see yet. They are counted as
        // still in the deck, otherwise the missing card would give away what they are.
        public void Open(Bitmap snapshot, IReadOnlyCollection<Card> inDeck, IReadOnlyCollection<Card> faceDown)
        {
            SetBackdrop(snapshot);
            info.Text = $"{inDeck.Count} CARDS LEFT TO DRAW" +
                (faceDown.Count > 0 ? $"   (COUNTS BELOW INCLUDE {faceDown.Count} FACE-DOWN ON THE TABLE)" : "");
            grid.SetCards(inDeck.Concat(faceDown));
            CenterWindow();
            Visible = true;
            BringToFront();
        }

        public void Close() => Visible = false;

        private void CenterWindow() =>
            window.Location = new Point((Width - window.Width) / 2, (Height - window.Height) / 2);

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterWindow();
        }

        private void SetBackdrop(Bitmap snapshot)
        {
            backdrop?.Dispose();
            backdrop = snapshot;
            using (var g = Graphics.FromImage(backdrop))
            using (var dim = new SolidBrush(Color.FromArgb(170, 12, 10, 20)))
                g.FillRectangle(dim, 0, 0, backdrop.Width, backdrop.Height);
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (backdrop != null) e.Graphics.DrawImageUnscaled(backdrop, 0, 0);
            else base.OnPaintBackground(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) backdrop?.Dispose();
            base.Dispose(disposing);
        }
    }
}
