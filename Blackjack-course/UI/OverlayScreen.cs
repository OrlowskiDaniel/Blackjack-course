using System;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    // base for the full-window overlays: a centred window over a dimmed picture of the table
    public abstract class OverlayScreen : Panel
    {
        private Bitmap backdrop;
        protected PixelPanel Window { get; } = new PixelPanel { AccentColor = Pal.Gold };

        public bool IsOpen => Visible;

        protected OverlayScreen(Size windowSize)
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint, true);
            BackColor = Pal.Ink;
            Dock = DockStyle.Fill;
            Visible = false;
            Window.Size = windowSize;
            Controls.Add(Window);
            Click += (s, e) => Close(); // clicking next to the window also closes it
        }

        protected void ShowWindow(Bitmap snapshot)
        {
            SetBackdrop(snapshot);
            CenterWindow();
            Visible = true;
            BringToFront();
        }

        public virtual void Close() => Visible = false;

        // ENTER or SPACE
        public virtual void Accept() => Close();

        // other keys, returns true when the window used it
        public virtual bool HandleKey(Keys key) => false;

        protected PixelLabel AddLabel(string text, float size, Color color, Rectangle bounds,
            ContentAlignment align = ContentAlignment.MiddleCenter)
        {
            var label = new PixelLabel { Text = text, FontPixelSize = size, ForeColor = color, Bounds = bounds, TextAlign = align };
            Window.Controls.Add(label);
            return label;
        }

        protected PixelButton AddCloseButton(Rectangle bounds)
        {
            var button = new PixelButton { Text = "CLOSE", Hint = "ESC", FaceColor = Pal.Green, FontPixelSize = 18f, Bounds = bounds };
            button.Click += (s, e) => Close();
            Window.Controls.Add(button);
            return button;
        }

        protected void CenterWindow() =>
            Window.Location = new Point((Width - Window.Width) / 2, (Height - Window.Height) / 2);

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
