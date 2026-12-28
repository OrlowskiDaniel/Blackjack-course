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
        private long bet;
        private long bank;
        private Image betChip; // special chip on top of the bet, null for none
        private string badgeText = "";
        private Color badgeColor = Pal.Green;

        // money effect at the end of a round: floating +$/-$ text, the bank counting
        // up, coins bursting out (win) or the lost bet dropping off the table (loss)
        private const int EffectMs = 1500;
        private const int CountMs = 700;
        private DateTime effectStart = DateTime.MinValue;
        private long effectNet;
        private long effectStake;     // the bet that was on the table when the round ended
        private long bankFrom, bankTo;
        private readonly List<Particle> particles = new List<Particle>();
        private static readonly Random rng = new Random();

        private struct Particle
        {
            public float X, Y, VX, VY;
            public int Size;
            public Color Color;
        }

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

        public void SetMoney(long currentBet, long chipsInBank, Image topChip = null)
        {
            betChip = topChip;
            bet = currentBet;
            bank = chipsInBank;
            Invalidate();
        }

        // call once when the round is paid out, before SetMoney shows the new bank
        public void PlayMoneyEffect(long net, long newBank)
        {
            if (!showChips || DesignMode) return;
            effectStart = DateTime.Now;
            effectNet = net;
            effectStake = bet;
            bankFrom = bank;
            bankTo = newBank;

            particles.Clear();
            Rectangle money = MoneyArea();
            float cx = money.X + money.Width / 2f, cy = money.Y + 98;
            if (net > 0)
            {
                // gold coins jump up out of the stack
                Color[] colors = { Pal.Gold, PixelAssets.Lighten(Pal.Gold, 0.4f), Pal.Orange, Color.White };
                for (int i = 0; i < 22; i++)
                    particles.Add(new Particle
                    {
                        X = cx + rng.Next(-20, 21), Y = cy + rng.Next(-10, 11),
                        VX = (float)(rng.NextDouble() * 2 - 1) * 3.2f,
                        VY = -(float)(rng.NextDouble() * 4 + 4),
                        Size = rng.Next(2, 4) * 2,
                        Color = colors[rng.Next(colors.Length)]
                    });
            }
            else if (net < 0)
            {
                // red sparks falling from where the bet was
                Color[] colors = { Pal.Red, PixelAssets.Darken(Pal.Red, 0.3f), Pal.Muted };
                for (int i = 0; i < 16; i++)
                    particles.Add(new Particle
                    {
                        X = cx + rng.Next(-28, 29), Y = cy + rng.Next(-24, 9),
                        VX = (float)(rng.NextDouble() * 2 - 1) * 1.2f,
                        VY = (float)(rng.NextDouble() * 1.5),
                        Size = rng.Next(1, 3) * 2,
                        Color = colors[rng.Next(colors.Length)]
                    });
            }
            animationTimer.Start();
            Invalidate();
        }

        private double EffectElapsed => (DateTime.Now - effectStart).TotalMilliseconds;
        private bool EffectRunning => EffectElapsed < EffectMs;

        private Rectangle MoneyArea() =>
            new Rectangle(Width - SideWidth - 8, HeaderHeight + 6, SideWidth, Height - HeaderHeight - 14);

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
            return EffectRunning;
        }

        protected override void PaintPixel(Graphics g)
        {
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);

            // seat panel
            Color border = active ? Pal.Gold : Pal.PanelBorder;
            // seat border pulses green / red when money is won or lost
            if (EffectRunning && effectNet != 0)
            {
                double pulse = Math.Max(0, 1 - EffectElapsed / 900.0);
                if ((int)(EffectElapsed / 120) % 2 == 0 && pulse > 0)
                    border = effectNet > 0 ? Pal.Green : Pal.Red;
            }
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
                DrawMoney(g, MoneyArea());

            if (!string.IsNullOrEmpty(badgeText))
                DrawBadge(g, cardArea);

            if (showChips && EffectRunning)
                DrawMoneyEffect(g, MoneyArea());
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
                if (i != hiddenIndex && cards[i] != null)
                    CardArt.DrawEffect(g, cards[i], x, y, PixelAssets.Scale);

                // value changed by an item or a trap card: tag in the corner that stays visible under the next card
                int bonus = cards[i]?.Bonus ?? 0;
                if (bonus != 0 && i != hiddenIndex)
                {
                    var tag = new Rectangle(x, y + ch - 26, 34, 26);
                    PixelAssets.FillNotched(g, Pal.Ink, tag, 4);
                    PixelAssets.FillNotched(g, bonus > 0 ? Pal.Green : Pal.Blue, Rectangle.Inflate(tag, -2, -2), 2);
                    PixelAssets.DrawText(g, Card.BonusText(bonus), PixelAssets.Font(14f), Color.White, tag);
                }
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

            int baseY = area.Y + 98;
            int cx = area.X + (area.Width - chipSize) / 2;

            // the lost bet slides down and fades away
            if (EffectRunning && effectNet < 0 && chips.Count == 0 && effectStake > 0)
            {
                double t = Math.Min(1.0, EffectElapsed / 700.0);
                List<int> lost = PixelAssets.BreakIntoChips(effectStake);
                if (lost.Count > maxShown) lost = lost.GetRange(0, maxShown);
                lost.Reverse();
                using (var attrs = FadeAttributes((float)(1 - t)))
                    for (int i = 0; i < lost.Count; i++)
                    {
                        Image chip = PixelAssets.Chip(lost[lost.Count - 1 - i]);
                        if (chip == null) continue;
                        int y = baseY - chipSize / 2 - i * 6 + (int)(t * t * 40);
                        g.DrawImage(chip, new Rectangle(cx, y, chipSize, chipSize), 0, 0, chip.Width, chip.Height, GraphicsUnit.Pixel, attrs);
                    }
            }
            for (int i = 0; i < chips.Count; i++)
            {
                Image chip = PixelAssets.Chip(chips[chips.Count - 1 - i]);
                if (chip == null) continue;
                int y = baseY - chipSize / 2 - i * 6;
                g.DrawImage(chip, new Rectangle(cx, y, chipSize, chipSize));
            }
            if (betChip != null)
                g.DrawImage(betChip, new Rectangle(cx, baseY - chipSize / 2 - chips.Count * 6, chipSize, chipSize));
            else if (chips.Count == 0)
            {
                using (var pen = new Pen(Color.FromArgb(80, Pal.Cream), 2) { DashPattern = new float[] { 2, 2 } })
                    g.DrawEllipse(pen, cx + 6, baseY - chipSize / 2 + 6, chipSize - 12, chipSize - 12);
            }

            // small caption on the left, big amount on the right
            Font caption = PixelAssets.Font(14f);
            Font amount = PixelAssets.Font(20f);
            var betRow = new Rectangle(area.X - 4, area.Bottom - 54, area.Width - 6, 26);
            var bankRow = new Rectangle(area.X - 4, area.Bottom - 26, area.Width - 6, 26);
            PixelAssets.DrawText(g, "BET", caption, Pal.Muted, betRow, StringAlignment.Near);
            PixelAssets.DrawText(g, Money.Text(bet), amount, Pal.Gold, betRow, StringAlignment.Far);
            PixelAssets.DrawText(g, "BANK", caption, Pal.Muted, bankRow, StringAlignment.Near);

            // bank counts up to the new amount and flashes while it changes
            long shownBank = bank;
            Color bankColor = Pal.Cream;
            if (EffectRunning)
            {
                double t = Math.Min(1.0, EffectElapsed / CountMs);
                double ease = 1 - Math.Pow(1 - t, 3);
                shownBank = (long)Math.Round(bankFrom + (bankTo - bankFrom) * ease);
                if (EffectElapsed < CountMs + 300)
                    bankColor = effectNet > 0 ? PixelAssets.Lighten(Pal.Green, 0.35f)
                              : effectNet < 0 ? PixelAssets.Lighten(Pal.Red, 0.3f) : Pal.Cream;
            }
            PixelAssets.DrawText(g, Money.Text(shownBank), amount, bankColor, bankRow, StringAlignment.Far);
        }

        private void DrawMoneyEffect(Graphics g, Rectangle area)
        {
            double ms = EffectElapsed;
            float seconds = (float)(ms / 1000.0);

            // particles with simple gravity
            foreach (Particle p in particles)
            {
                float frames = seconds * 60f;
                float x = p.X + p.VX * frames;
                float y = p.Y + p.VY * frames + 0.12f * frames * frames;
                int alpha = (int)(255 * Math.Max(0, 1 - ms / 1100.0));
                if (alpha <= 0) continue;
                using (var b = new SolidBrush(Color.FromArgb(alpha, p.Color)))
                    g.FillRectangle(b, (int)x, (int)y, p.Size, p.Size);
            }

            // floating +$ / -$ text that pops in, rises and fades out
            string text = effectNet > 0 ? "+" + Money.Text(effectNet) : effectNet < 0 ? Money.Text(effectNet) : "+$0";
            Color color = effectNet > 0 ? PixelAssets.Lighten(Pal.Green, 0.25f)
                        : effectNet < 0 ? Pal.Red : Pal.Blue;
            double rise = Math.Min(1.0, ms / EffectMs);
            int alphaText = ms < EffectMs - 400 ? 255 : (int)(255 * Math.Max(0, (EffectMs - ms) / 400.0));
            float size = ms < 120 ? 32f : 24f; // quick "pop" on the first frames
            int y0 = area.Y + 70 - (int)(rise * 46);
            var rect = new Rectangle(area.X - 20, y0, area.Width + 30, 34);
            PixelAssets.DrawText(g, text, PixelAssets.Font(size), Color.FromArgb(alphaText, color), rect,
                StringAlignment.Center, StringAlignment.Center, alphaText > 128 ? 3 : 0);
        }

        private static System.Drawing.Imaging.ImageAttributes FadeAttributes(float alpha)
        {
            var matrix = new System.Drawing.Imaging.ColorMatrix { Matrix33 = Math.Max(0f, Math.Min(1f, alpha)) };
            var attrs = new System.Drawing.Imaging.ImageAttributes();
            attrs.SetColorMatrix(matrix);
            return attrs;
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
