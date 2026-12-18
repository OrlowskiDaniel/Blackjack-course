using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    // one seat at the table: name, hand value, the cards (overlapping, slide in when dealt),
    // the bet as a chip stack, the bank and a WIN / LOSE badge at the end of the round
    public class SeatView : PixelControl
    {
        private readonly List<Card> cards = new List<Card>();
        private int hiddenIndex = -1;
        private readonly List<DateTime> dealtAt = new List<DateTime>();
        private readonly Timer animationTimer = new Timer { Interval = 15 };

        private const int SlideMs = 220;
        private const int StaggerMs = 90;
        private const int HeaderHeight = 30;
        private const int SideWidth = 118;

        private string title = "PLAYER";
        private string valueText = "";
        private bool showChips = true;
        private bool active;
        private int bet;
        private int bank;
        private string badgeText = "";
        private Color badgeColor = Pal.Green;

        public SeatView()
        {
            Size = new Size(400, 230);
            animationTimer.Tick += (s, e) =>
            {
                Invalidate();
                if (!IsAnimating()) animationTimer.Stop();
            };
        }

        [DefaultValue("PLAYER")]
        public string Title { get => title; set { title = value; Invalidate(); } }

        [DefaultValue(true)]
        public bool ShowChips { get => showChips; set { showChips = value; Invalidate(); } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Active { get => active; set { if (active != value) { active = value; Invalidate(); } } }

        // shows the hand; hiddenIndex = card to draw face down (dealer hole card), -1 for none
        public void SetHand(IList<Card> hand, int hiddenCard, string value)
        {
            // new cards appended at the end slide in, a different hand resets everything
            bool sameStart = hand.Count >= cards.Count;
            for (int i = 0; i < cards.Count && sameStart; i++)
                if (!ReferenceEquals(cards[i], hand[i])) sameStart = false;

            if (!sameStart)
            {
                cards.Clear();
                dealtAt.Clear();
            }

            DateTime now = DateTime.Now;
            int added = 0;
            for (int i = cards.Count; i < hand.Count; i++)
            {
                cards.Add(hand[i]);
                dealtAt.Add(now.AddMilliseconds(added * StaggerMs));
                added++;
            }

            hiddenIndex = hiddenCard;
            valueText = value;
            if (added > 0 && !DesignMode) animationTimer.Start();
            Invalidate();
        }

        public void ClearHand()
        {
            cards.Clear();
            dealtAt.Clear();
            hiddenIndex = -1;
            valueText = "";
            badgeText = "";
            Invalidate();
        }

        public void SetMoney(int currentBet, int chipsInBank)
        {
            bet = currentBet;
            bank = chipsInBank;
            Invalidate();
        }

        public void SetBadge(string text, Color color)
        {
            badgeText = text ?? "";
            badgeColor = color;
            Invalidate();
        }

        private bool IsAnimating()
        {
            DateTime now = DateTime.Now;
            foreach (DateTime t in dealtAt)
                if ((now - t).TotalMilliseconds < SlideMs) return true;
            return false;
        }

        protected override void PaintPixel(Graphics g)
        {
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);

            // seat panel
            Color border = active ? Pal.Gold : Pal.PanelBorder;
            PixelAssets.FillNotched(g, Pal.Ink, outer, 6);
            PixelAssets.FillNotched(g, border, Rectangle.Inflate(outer, -2, -2), 6);
            PixelAssets.FillNotched(g, Color.FromArgb(150, 20, 17, 30), Rectangle.Inflate(outer, -6, -6), 4);

            // header: title + value pill
            Font titleFont = PixelAssets.Font(16f);
            var titleRect = new Rectangle(14, 8, Width - 28, HeaderHeight - 6);
            PixelAssets.DrawText(g, title, titleFont, active ? Pal.Gold : Pal.Cream, titleRect,
                StringAlignment.Near, StringAlignment.Center);

            if (!string.IsNullOrEmpty(valueText))
            {
                SizeF titleSize = g.MeasureString(title, titleFont, int.MaxValue, StringFormat.GenericTypographic);
                var pill = new Rectangle(14 + (int)titleSize.Width + 12, 8, 44, 22);
                Color pillColor = valueText == "BUST" ? Pal.Red : Pal.Blue;
                if (valueText == "BUST") pill.Width = 56;
                PixelAssets.FillNotched(g, Pal.Ink, pill, 4);
                PixelAssets.FillNotched(g, pillColor, Rectangle.Inflate(pill, -2, -2), 2);
                PixelAssets.DrawText(g, valueText, PixelAssets.Font(14f), Color.White, pill);
            }

            // cards
            int side = showChips ? SideWidth : 0;
            var cardArea = new Rectangle(12, HeaderHeight + 10, Width - 24 - side, Height - HeaderHeight - 20);
            DrawCards(g, cardArea);

            if (showChips)
                DrawMoney(g, new Rectangle(Width - SideWidth - 8, HeaderHeight + 6, SideWidth, Height - HeaderHeight - 14));

            if (!string.IsNullOrEmpty(badgeText))
                DrawBadge(g, cardArea);
        }

        private void DrawCards(Graphics g, Rectangle area)
        {
            Size native = PixelAssets.CardSize;
            int cw = native.Width * PixelAssets.Scale;
            int ch = native.Height * PixelAssets.Scale;
            int top = area.Y + Math.Max(0, (area.Height - ch) / 2);

            if (cards.Count == 0)
            {
                // empty spot outline where the cards will land
                var spot = new Rectangle(area.X + 4, top + 4, cw - 8, ch - 8);
                using (var pen = new Pen(Color.FromArgb(90, Pal.Cream), 2) { DashPattern = new float[] { 3, 3 } })
                    g.DrawRectangle(pen, spot);
                return;
            }

            int step = cards.Count > 1 ? Math.Min(cw / 2 + 4, (area.Width - cw) / (cards.Count - 1)) : 0;
            // never overlap so much that the corner index (rank + suit) gets covered:
            // it is 15 native pixels wide, so keep at least that much of every card visible
            step = Math.Max(step, 17 * PixelAssets.Scale);
            DateTime now = DateTime.Now;

            for (int i = 0; i < cards.Count; i++)
            {
                double elapsed = (now - dealtAt[i]).TotalMilliseconds;
                if (elapsed < 0) continue; // still waiting its turn
                double p = Math.Min(1.0, elapsed / SlideMs);
                double ease = 1 - Math.Pow(1 - p, 3);
                int offsetY = (int)((1 - ease) * -60);
                int offsetX = (int)((1 - ease) * 40);

                int x = area.X + i * step + offsetX;
                int y = top + offsetY;

                // hard drop shadow
                using (var shadow = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                    g.FillRectangle(shadow, new Rectangle(x + 6, y + 6, cw, ch));

                Image img = i == hiddenIndex ? PixelAssets.CardBack : cards[i]?.CardImage;
                if (img != null)
                    g.DrawImage(img, new Rectangle(x, y, cw, ch));
            }
        }

        private void DrawMoney(Graphics g, Rectangle area)
        {
            // bet chips, stacked bottom-up with a small vertical step
            List<int> chips = PixelAssets.BreakIntoChips(bet);
            const int maxShown = 10;
            if (chips.Count > maxShown) chips = chips.GetRange(0, maxShown);
            chips.Reverse(); // smallest at the top

            int chipSize = 32 * PixelAssets.Scale;
            Image sample = PixelAssets.Chip(1);
            if (sample != null) chipSize = sample.Width * PixelAssets.Scale;

            int baseY = area.Y + 108;
            int cx = area.X + (area.Width - chipSize) / 2;
            for (int i = 0; i < chips.Count; i++)
            {
                Image chip = PixelAssets.Chip(chips[chips.Count - 1 - i]);
                if (chip == null) continue;
                int y = baseY - chipSize / 2 - i * 6;
                g.DrawImage(chip, new Rectangle(cx, y, chipSize, chipSize));
            }
            if (chips.Count == 0)
            {
                using (var pen = new Pen(Color.FromArgb(80, Pal.Cream), 2) { DashPattern = new float[] { 2, 2 } })
                    g.DrawEllipse(pen, cx + 6, baseY - chipSize / 2 + 6, chipSize - 12, chipSize - 12);
            }

            Font small = PixelAssets.Font(14f);
            PixelAssets.DrawText(g, "BET $" + bet, small, Pal.Gold,
                new Rectangle(area.X - 4, area.Bottom - 46, area.Width + 8, 20));
            PixelAssets.DrawText(g, "BANK $" + bank, small, Pal.Cream,
                new Rectangle(area.X - 4, area.Bottom - 24, area.Width + 8, 20));
        }

        private void DrawBadge(Graphics g, Rectangle cardArea)
        {
            Font font = PixelAssets.Font(20f);
            SizeF size = g.MeasureString(badgeText, font, int.MaxValue, StringFormat.GenericTypographic);
            int w = (int)size.Width + 28, h = 36;
            int cardsWidth = Math.Min(cardArea.Width, 300);
            var rect = new Rectangle(cardArea.X + (cardsWidth - w) / 2, cardArea.Y + cardArea.Height / 2 - h / 2, w, h);

            using (var shadow = new SolidBrush(Pal.Shadow))
                PixelAssets.FillNotched(g, shadow, new Rectangle(rect.X + 4, rect.Y + 4, w, h), 4);
            PixelAssets.FillNotched(g, Pal.Ink, rect, 4);
            PixelAssets.FillNotched(g, badgeColor, Rectangle.Inflate(rect, -3, -3), 2);
            PixelAssets.DrawText(g, badgeText, font, Color.White, rect);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) animationTimer.Dispose();
            base.Dispose(disposing);
        }
    }
}
