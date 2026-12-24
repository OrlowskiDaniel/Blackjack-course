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

    // every card of the deck in a suit x rank grid, with how many of each are left.
    // Special cards get their own row at the bottom. Reports which card is hovered or clicked.
    public class DeckGrid : PixelControl
    {
        private const int HeaderHeight = 24;
        private const int Gap = 8;

        private static readonly Rank[] ranks = (Rank[])Enum.GetValues(typeof(Rank));
        private static readonly Suit[] suits = (Suit[])Enum.GetValues(typeof(Suit));
        private ILookup<string, Card> cards = new Card[0].ToLookup(c => c.ToString()); // normal cards
        private List<List<Card>> specials = new List<List<Card>>(); // equal special cards together
        private Card hovered;

        // the card under the mouse, null when there is none
        public Card Hovered => hovered;
        public event EventHandler HoverChanged;
        public event EventHandler<Card> CardClicked;

        // cards can be clicked: shows a hand cursor and marks the hovered card
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Selectable { get; set; }

        public DeckGrid()
        {
            Size card = PixelAssets.CardSize;
            Size = new Size(ranks.Length * (card.Width + Gap), HeaderHeight + suits.Length * (card.Height + Gap));
        }

        public void SetCards(IEnumerable<Card> remaining)
        {
            List<Card> all = remaining.ToList();
            cards = all.Where(c => c.Effect == null).ToLookup(c => c.ToString());
            specials = all.Where(c => c.Effect != null).GroupBy(c => c.ToString())
                .OrderBy(group => group.Key).Select(group => group.ToList()).ToList();
            int rows = suits.Length + (specials.Count > 0 ? 1 : 0);
            Height = HeaderHeight + rows * (PixelAssets.CardSize.Height + Gap);
            SetHovered(CardAt(PointToClient(MousePosition)));
            Invalidate();
        }

        private IEnumerable<Card> CardsOf(Rank rank, Suit suit) => cards[$"{rank} of {suit}"];
        private int CountOf(Rank rank, Suit suit) => CardsOf(rank, suit).Count();

        private static Rectangle CellBounds(int col, int row)
        {
            Size card = PixelAssets.CardSize;
            return new Rectangle(col * (card.Width + Gap) + Gap / 2, HeaderHeight + row * (card.Height + Gap), card.Width, card.Height);
        }

        // the special cards sit in the row under the suits, closer together when there are many
        private Rectangle SpecialBounds(int index)
        {
            Rectangle first = CellBounds(0, suits.Length);
            int step = first.Width + Gap;
            if (specials.Count > ranks.Length) step = (Width - Gap - first.Width) / (specials.Count - 1);
            first.X += index * step;
            return first;
        }

        // one of the cards drawn at this point, null when there is none (left)
        private Card CardAt(Point p)
        {
            for (int i = specials.Count - 1; i >= 0; i--) // the last one lies on top
                if (SpecialBounds(i).Contains(p)) return specials[i][0];
            for (int col = 0; col < ranks.Length; col++)
                for (int row = 0; row < suits.Length; row++)
                    if (CellBounds(col, row).Contains(p)) return CardsOf(ranks[col], suits[row]).FirstOrDefault();
            return null;
        }

        private void SetHovered(Card card)
        {
            if (ReferenceEquals(card, hovered)) return;
            hovered = card;
            Cursor = Selectable && card != null ? Cursors.Hand : Cursors.Default;
            Invalidate();
            HoverChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnMouseMove(MouseEventArgs e) { SetHovered(CardAt(e.Location)); base.OnMouseMove(e); }
        protected override void OnMouseLeave(EventArgs e) { SetHovered(null); base.OnMouseLeave(e); }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            Card card = CardAt(e.Location);
            if (Selectable && card != null && e.Button == MouseButtons.Left) CardClicked?.Invoke(this, card);
        }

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
                    int count = CountOf(ranks[col], suits[row]);
                    Rectangle face = CellBounds(col, row);
                    PixelAssets.DrawScaled(g, PixelAssets.CardFace(ranks[col], suits[row]), face.X, face.Y, 1);
                    if (count == 0) PixelAssets.FillNotched(g, Color.FromArgb(200, Pal.Ink), face);
                    DrawCount(g, face, count);
                    DrawHover(g, face, CardsOf(ranks[col], suits[row]).FirstOrDefault());
                }
            }

            for (int i = 0; i < specials.Count; i++)
            {
                Rectangle face = SpecialBounds(i);
                CardArt.Draw(g, specials[i][0], face.X, face.Y, 1);
                DrawCount(g, face, specials[i].Count);
                DrawHover(g, face, specials[i][0]);
            }
        }

        private static void DrawCount(Graphics g, Rectangle face, int count)
        {
            var tag = new Rectangle(face.Right - 32, face.Bottom - 20, 32, 20);
            PixelAssets.FillNotched(g, Pal.Ink, tag, 2);
            PixelAssets.DrawText(g, "X" + count, PixelAssets.Font(14f), count > 0 ? Pal.Gold : Pal.Red, tag,
                StringAlignment.Center, StringAlignment.Center, 0);
        }

        // red frame around the card that a click would pick
        private void DrawHover(Graphics g, Rectangle face, Card card)
        {
            if (!Selectable || card == null || !ReferenceEquals(card, hovered)) return;
            using (var pen = new Pen(Pal.Red, 4))
                g.DrawRectangle(pen, Rectangle.Inflate(face, -1, -1));
        }
    }

    // full-window overlay that shows which cards are still in the deck.
    // In the shop it is used to pick the cards to remove (OpenRemove).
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

        private RunState removeRun; // set while removing cards in the shop, otherwise null
        private string infoText = "";

        // fired after a card was removed and paid for
        public event EventHandler CardRemoved;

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

            grid.HoverChanged += (s, e) => UpdateInfo();
            grid.CardClicked += (s, card) => RemoveCard(card);
            closeBtn.Click += (s, e) => Close();
            Click += (s, e) => Close(); // clicking next to the window also closes it
        }

        // faceDown = cards on the table the player can't see yet. They are counted as
        // still in the deck, otherwise the missing card would give away what they are.
        public void Open(Bitmap snapshot, IReadOnlyCollection<Card> inDeck, IReadOnlyCollection<Card> faceDown)
        {
            removeRun = null;
            title.Text = "YOUR DECK";
            infoText = $"{inDeck.Count} CARDS LEFT TO DRAW" +
                (faceDown.Count > 0 ? $"   (COUNTS BELOW INCLUDE {faceDown.Count} FACE-DOWN ON THE TABLE)" : "");
            grid.Selectable = false;
            ShowWindow(snapshot, inDeck.Concat(faceDown));
        }

        // shop: every click on a card pays for it and takes it out of the run's deck
        public void OpenRemove(Bitmap snapshot, RunState run)
        {
            removeRun = run;
            title.Text = "REMOVE A CARD";
            infoText = RemoveText();
            grid.Selectable = run.CanRemoveCard;
            ShowWindow(snapshot, run.Deck.Cards);
        }

        private void ShowWindow(Bitmap snapshot, IEnumerable<Card> cards)
        {
            SetBackdrop(snapshot);
            SetCards(cards);
            Visible = true;
            BringToFront();
        }

        private void SetCards(IEnumerable<Card> cards)
        {
            grid.SetCards(cards);
            // the window grows when there is a row of special cards
            closeBtn.Top = grid.Bottom + 28;
            window.Height = closeBtn.Bottom + 20;
            CenterWindow();
            UpdateInfo();
        }

        private void RemoveCard(Card card)
        {
            if (removeRun == null || !removeRun.RemoveCard(card)) return;
            infoText = RemoveText();
            grid.Selectable = removeRun.CanRemoveCard;
            SetCards(removeRun.Deck.Cards);
            CardRemoved?.Invoke(this, EventArgs.Empty);
        }

        private string RemoveText()
        {
            string deck = $"{removeRun.Deck.CardsLeft} CARDS   COINS: {removeRun.Coins}   ";
            if (removeRun.DeckTooSmall) return deck + "YOUR DECK CAN'T GET SMALLER";
            if (!removeRun.CanRemoveCard) return deck + $"THE NEXT ONE COSTS {removeRun.RemoveCost}";
            return deck + $"CLICK A CARD TO REMOVE IT FOR {removeRun.RemoveCost}";
        }

        // pointing at a special card explains what it does
        private void UpdateInfo()
        {
            Card card = grid.Hovered;
            bool special = card?.Effect != null;
            info.Text = special ? $"{card.Title}: {card.Effect.Description}" : infoText;
            info.ForeColor = special ? Pal.Gold : Pal.Cream;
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
