using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Blackjack_course
{
    // the roulette wheel. The rim and hub are pixel art (Resources/roulette/wheel.png) with a
    // see-through ring, the coloured pockets are drawn under it.
    public class RouletteWheel : PixelControl
    {
        private const int ArtSize = 200;
        private const int PocketRadius = 81;  // reaches just under the rim, in art pixels
        private const int LabelRadius = 65;
        private const int SpinMs = 3600;
        private const int Turns = 5;

        private readonly Timer timer = new Timer { Interval = 15 };
        private Bitmap wheel; // pockets + art, drawn once and then only rotated
        private DateTime spinStart;
        private float angle, fromAngle, toAngle;

        public bool Spinning => timer.Enabled;
        public event EventHandler Stopped;

        private static float PocketAngle => 360f / Roulette.Pockets.Count;

        public RouletteWheel()
        {
            Size = new Size(ArtSize * PixelAssets.Scale, ArtSize * PixelAssets.Scale + 16);
            timer.Tick += (s, e) => Step();
        }

        // turns until this pocket is under the pointer
        public void SpinTo(int pocketIndex)
        {
            fromAngle = angle % 360f;
            // not always the exact middle of the pocket
            float offset = (Deck.RandomBelow(61) - 30) / 100f * PocketAngle;
            toAngle = 360f * (Turns + 1) - pocketIndex * PocketAngle + offset;
            spinStart = DateTime.Now;
            timer.Start();
        }

        // jumps to the end of the spin
        public void Finish()
        {
            if (!Spinning) return;
            timer.Stop();
            angle = toAngle;
            Invalidate();
            Stopped?.Invoke(this, EventArgs.Empty);
        }

        private void Step()
        {
            double t = (DateTime.Now - spinStart).TotalMilliseconds / SpinMs;
            if (t >= 1) { Finish(); return; }
            // fast at first, then slower and slower
            angle = fromAngle + (toAngle - fromAngle) * (float)(1 - Math.Pow(1 - t, 3));
            Invalidate();
        }

        private static Bitmap BuildWheel()
        {
            var bmp = new Bitmap(ArtSize, ArtSize);
            using (var g = Graphics.FromImage(bmp))
            {
                PixelAssets.PreparePixelGraphics(g);
                const int c = ArtSize / 2;
                var circle = new Rectangle(c - PocketRadius, c - PocketRadius, PocketRadius * 2, PocketRadius * 2);
                for (int i = 0; i < Roulette.Pockets.Count; i++)
                    using (var brush = new SolidBrush(PixelAssets.Darken(Roulette.Pockets[i].Color, 0.15f)))
                        g.FillPie(brush, circle, (i - 0.5f) * PocketAngle - 90, PocketAngle);
                // gold lines between the pockets
                using (var pen = new Pen(PixelAssets.Darken(Pal.Gold, 0.3f), 2))
                    for (int i = 0; i < Roulette.Pockets.Count; i++)
                        g.DrawLine(pen, new Point(c, c), PointAt((i + 0.5f) * PocketAngle, PocketRadius, c, c));
                Image art = PixelAssets.Load("roulette/wheel.png");
                if (art != null) g.DrawImage(art, new Rectangle(0, 0, ArtSize, ArtSize));
            }
            return bmp;
        }

        // 0 degrees is the top, clockwise
        private static PointF PointAt(float degrees, float radius, float cx, float cy)
        {
            double rad = (degrees - 90) * Math.PI / 180;
            return new PointF(cx + (float)Math.Cos(rad) * radius, cy + (float)Math.Sin(rad) * radius);
        }

        protected override void PaintPixel(Graphics g)
        {
            if (wheel == null) wheel = BuildWheel();
            const int scale = PixelAssets.Scale;
            float cx = Width / 2f, cy = Height - ArtSize * scale / 2f;

            GraphicsState state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(angle);
            g.DrawImage(wheel, new RectangleF(-ArtSize * scale / 2f, -ArtSize * scale / 2f, ArtSize * scale, ArtSize * scale));
            g.Restore(state);

            // the labels stay upright, so they can be read while the wheel turns
            for (int i = 0; i < Roulette.Pockets.Count; i++)
            {
                PointF p = PointAt(i * PocketAngle + angle, LabelRadius * scale, cx, cy);
                PixelAssets.DrawText(g, Roulette.Pockets[i].Label, PixelAssets.Font(16f), Color.White,
                    new Rectangle((int)p.X - 40, (int)p.Y - 14, 80, 28));
            }

            // pointer at the top
            int x = Width / 2;
            using (var ink = new SolidBrush(Pal.Ink))
            using (var gold = new SolidBrush(Pal.Gold))
            {
                g.FillPolygon(ink, new[] { new Point(x - 22, 0), new Point(x + 22, 0), new Point(x, 52) });
                g.FillPolygon(gold, new[] { new Point(x - 15, 4), new Point(x + 15, 4), new Point(x, 41) });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
                wheel?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // shop overlay: pay coins to spin the wheel, it upgrades the stat it lands on
    public class RouletteScreen : OverlayScreen
    {
        private readonly RouletteWheel wheel = new RouletteWheel { Location = new Point(30, 78) };
        private readonly StatList stats = new StatList(false, 420) { Location = new Point(460, 114) };
        private readonly PixelLabel coins, info;
        private readonly PixelButton spinBtn = new PixelButton
        {
            Hint = "SPACE", FaceColor = Pal.Purple, FontPixelSize = 20f, Bounds = new Rectangle(460, 506, 260, 62)
        };

        private RunState run;
        private RouletteResult result;

        // fired after a spin was paid for
        public event EventHandler Spun;

        public RouletteScreen() : base(new Size(910, 590))
        {
            Window.AccentColor = Pal.Purple;
            AddLabel("LUCKY ROULETTE", 32f, Pal.Gold, new Rectangle(20, 16, 870, 44));
            coins = AddLabel("", 18f, Pal.Gold, new Rectangle(460, 72, 420, 32));
            info = AddLabel("", 18f, Pal.Cream, new Rectangle(20, 510, 430, 50));
            spinBtn.Click += (s, e) => Spin();
            Window.Controls.AddRange(new Control[] { wheel, stats, spinBtn });
            AddCloseButton(new Rectangle(732, 506, 148, 62));
            wheel.Stopped += (s, e) => ShowResult();
        }

        public void Open(Bitmap snapshot, RunState runState)
        {
            run = runState;
            info.Text = "SPIN TO UPGRADE A STAT";
            info.ForeColor = Pal.Cream;
            stats.Show(run);
            RefreshSpin();
            ShowWindow(snapshot);
        }

        private void Spin()
        {
            if (wheel.Spinning || !run.CanSpin) return;
            // the upgrade is yours at once, the wheel only shows it
            result = run.SpinRoulette();
            info.Text = "GOOD LUCK...";
            info.ForeColor = Pal.Cream;
            wheel.SpinTo(result.PocketIndex);
            RefreshSpin();
            Spun?.Invoke(this, EventArgs.Empty);
        }

        private void ShowResult()
        {
            info.Text = $"{(result.Times > 1 ? "LUCKY! " : "")}{result.StatName} {result.AmountText}";
            info.ForeColor = result.Times > 1 ? Pal.Gold : Pal.Green;
            stats.Show(run, result.StatName);
            RefreshSpin();
        }

        private void RefreshSpin()
        {
            coins.Text = $"COINS: {run.Coins}";
            spinBtn.Text = $"SPIN - {run.SpinCost}";
            spinBtn.Enabled = !wheel.Spinning && run.CanSpin;
        }

        // ENTER or SPACE: spin, or skip the turning wheel
        public override void Accept()
        {
            if (wheel.Spinning) wheel.Finish();
            else Spin();
        }

        public override void Close()
        {
            wheel.Finish();
            base.Close();
        }
    }
}
