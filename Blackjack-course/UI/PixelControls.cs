using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    // base for every painted control: double buffered, transparent, pixel-art graphics
    public abstract class PixelControl : Control
    {
        protected PixelControl()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            ForeColor = Pal.Cream;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            PixelAssets.PreparePixelGraphics(e.Graphics);
            PaintPixel(e.Graphics);
        }

        protected abstract void PaintPixel(Graphics g);

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }
    }

    // chunky coloured button: bevelled face on a dark "side" that lifts on hover and
    // sinks when pressed; an optional key hint (e.g. "H", "ESC") sits in a little keycap
    public class PixelButton : PixelControl
    {
        private bool hover;
        private bool pressed;
        private Color faceColor = Pal.Blue;
        private float fontSize = 16f;
        private string hint = "";
        private bool menuIcon;

        public PixelButton()
        {
            Cursor = Cursors.Hand;
            Size = new Size(160, 48);
        }

        [Category("Appearance")]
        public Color FaceColor
        {
            get => faceColor;
            set { faceColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(16f)]
        public float FontPixelSize
        {
            get => fontSize;
            set { fontSize = value; Invalidate(); }
        }

        // keyboard shortcut shown in the bottom-right corner of the button
        [Category("Appearance"), DefaultValue("")]
        public string Hint
        {
            get => hint;
            set { hint = value ?? ""; Invalidate(); }
        }

        // draws a three-bar "menu" icon to the left of the text
        [Category("Appearance"), DefaultValue(false)]
        public bool MenuIcon
        {
            get => menuIcon;
            set { menuIcon = value; Invalidate(); }
        }

        protected override void PaintPixel(Graphics g)
        {
            const int depth = 6;
            // face offset from the top: 2 when hovered (lifted), depth when pressed (sunk)
            int lift = !Enabled ? depth - 2 : pressed ? depth : hover ? 0 : 2;
            var face = new Rectangle(0, lift, Width - 1, Height - depth - 1);

            Color baseColor = Enabled ? faceColor : Desaturate(faceColor);
            if (Enabled && hover && !pressed) baseColor = PixelAssets.Lighten(baseColor, 0.12f);

            // dark side of the button underneath the face
            var side = new Rectangle(0, depth, Width - 1, Height - depth - 1);
            PixelAssets.FillNotched(g, Pal.Ink, side);
            PixelAssets.FillNotched(g, PixelAssets.Darken(baseColor, 0.5f), Rectangle.Inflate(side, -2, -2));

            // face: ink outline, colour, light top band and dark bottom band
            PixelAssets.FillNotched(g, Pal.Ink, face);
            var inner = Rectangle.Inflate(face, -2, -2);
            PixelAssets.FillNotched(g, baseColor, inner);
            using (var hi = new SolidBrush(PixelAssets.Lighten(baseColor, 0.3f)))
                g.FillRectangle(hi, inner.X + 4, inner.Y + 2, inner.Width - 8, 2);
            using (var lo = new SolidBrush(PixelAssets.Darken(baseColor, 0.18f)))
                g.FillRectangle(lo, inner.X + 2, inner.Bottom - 4, inner.Width - 4, 2);

            Color textColor = Enabled ? Color.White : Color.FromArgb(200, 210, 205, 225);
            Font font = PixelAssets.Font(fontSize);
            var textRect = face;

            if (menuIcon)
            {
                // icon + text, centred together
                int textW = string.IsNullOrEmpty(Text) ? 0
                    : (int)g.MeasureString(Text, font, int.MaxValue, StringFormat.GenericTypographic).Width + 10;
                int iconW = 20, total = iconW + textW;
                int ix = face.X + (face.Width - total) / 2, iy = face.Y + face.Height / 2 - 8;
                using (var shadow = new SolidBrush(Pal.Shadow))
                using (var bar = new SolidBrush(textColor))
                    for (int i = 0; i < 3; i++)
                    {
                        g.FillRectangle(shadow, ix + 2, iy + i * 6 + 2, iconW, 4);
                        g.FillRectangle(bar, ix, iy + i * 6, iconW, 4);
                    }
                textRect = new Rectangle(ix + iconW + 10, face.Y, textW, face.Height);
                PixelAssets.DrawText(g, Text, font, textColor, textRect, StringAlignment.Near);
            }
            else
            {
                PixelAssets.DrawText(g, Text, font, textColor, textRect);
            }

            if (hint.Length > 0 && Enabled)
            {
                Font hintFont = PixelAssets.Font(12f);
                int hw = (int)g.MeasureString(hint, hintFont, int.MaxValue, StringFormat.GenericTypographic).Width + 10;
                var cap = new Rectangle(inner.Right - hw - 4, inner.Bottom - 22, hw, 18);
                PixelAssets.FillNotched(g, Color.FromArgb(150, Pal.Ink), cap, 2);
                PixelAssets.DrawText(g, hint, hintFont, Color.FromArgb(230, Pal.Cream), cap,
                    StringAlignment.Center, StringAlignment.Center, 0);
            }
        }

        private static Color Desaturate(Color c)
        {
            int grey = (c.R * 30 + c.G * 59 + c.B * 11) / 100;
            Color mixed = Color.FromArgb((c.R + grey * 2) / 3, (c.G + grey * 2) / 3, (c.B + grey * 2) / 3);
            return PixelAssets.Darken(mixed, 0.35f);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { pressed = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); }
    }

    // progress bar used for the "next round in..." / "dealing in..." countdowns;
    // clicking it skips the wait
    public class PixelMeter : PixelControl
    {
        private float progress;
        private Color barColor = Pal.Gold;
        private string hint = "";

        public PixelMeter()
        {
            Size = new Size(300, 36);
        }

        // 0..1, how much of the bar is filled
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Progress
        {
            get => progress;
            set { progress = Math.Max(0f, Math.Min(1f, value)); Invalidate(); }
        }

        [Category("Appearance")]
        public Color BarColor
        {
            get => barColor;
            set { barColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue("")]
        public string Hint
        {
            get => hint;
            set { hint = value ?? ""; Invalidate(); }
        }

        protected override void PaintPixel(Graphics g)
        {
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);
            PixelAssets.FillNotched(g, Pal.Ink, outer);
            var inner = Rectangle.Inflate(outer, -3, -3);
            PixelAssets.FillNotched(g, Color.FromArgb(255, 36, 31, 52), inner, 2);

            int fill = (int)(inner.Width * progress);
            if (fill > 0)
            {
                var bar = new Rectangle(inner.X, inner.Y, fill, inner.Height);
                using (var b = new SolidBrush(PixelAssets.Darken(barColor, 0.25f))) g.FillRectangle(b, bar);
                using (var hi = new SolidBrush(PixelAssets.Darken(barColor, 0.05f)))
                    g.FillRectangle(hi, bar.X, bar.Y, bar.Width, 4);
            }

            PixelAssets.DrawText(g, Text, PixelAssets.Font(14f), Pal.Cream, inner);

            if (hint.Length > 0)
            {
                Font hintFont = PixelAssets.Font(12f);
                int hw = (int)g.MeasureString(hint, hintFont, int.MaxValue, StringFormat.GenericTypographic).Width + 10;
                var cap = new Rectangle(inner.Right - hw - 4, inner.Y + (inner.Height - 18) / 2, hw, 18);
                PixelAssets.FillNotched(g, Pal.Ink, cap, 2);
                PixelAssets.DrawText(g, hint, hintFont, Pal.Muted, cap, StringAlignment.Center, StringAlignment.Center, 0);
            }
        }
    }

    // text label drawn with the pixel font and a hard shadow
    public class PixelLabel : PixelControl
    {
        private float fontSize = 16f;
        private ContentAlignment align = ContentAlignment.MiddleLeft;

        public PixelLabel()
        {
            Size = new Size(200, 28);
        }

        [Category("Appearance"), DefaultValue(16f)]
        public float FontPixelSize
        {
            get => fontSize;
            set { fontSize = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(ContentAlignment.MiddleLeft)]
        public ContentAlignment TextAlign
        {
            get => align;
            set { align = value; Invalidate(); }
        }

        protected override void PaintPixel(Graphics g)
        {
            StringAlignment h = StringAlignment.Near, v = StringAlignment.Center;
            switch (align)
            {
                case ContentAlignment.TopCenter: case ContentAlignment.MiddleCenter: case ContentAlignment.BottomCenter:
                    h = StringAlignment.Center; break;
                case ContentAlignment.TopRight: case ContentAlignment.MiddleRight: case ContentAlignment.BottomRight:
                    h = StringAlignment.Far; break;
            }
            switch (align)
            {
                case ContentAlignment.TopLeft: case ContentAlignment.TopCenter: case ContentAlignment.TopRight:
                    v = StringAlignment.Near; break;
                case ContentAlignment.BottomLeft: case ContentAlignment.BottomCenter: case ContentAlignment.BottomRight:
                    v = StringAlignment.Far; break;
            }
            PixelAssets.DrawText(g, Text, PixelAssets.Font(fontSize), ForeColor,
                new Rectangle(0, 0, Width - 2, Height - 2), h, v);
        }
    }

    // dark translucent panel with a chunky border
    public class PixelPanel : Panel
    {
        private Color accent = Pal.PanelBorder;

        public PixelPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        [Category("Appearance")]
        public Color AccentColor
        {
            get => accent;
            set { accent = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            PixelAssets.PreparePixelGraphics(g);
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);
            PixelAssets.FillNotched(g, Pal.Ink, outer, 6);
            PixelAssets.FillNotched(g, accent, Rectangle.Inflate(outer, -2, -2), 6);
            PixelAssets.FillNotched(g, Pal.PanelFill, Rectangle.Inflate(outer, -6, -6), 4);
            base.OnPaint(e);
        }
    }

    // full-window panel that paints the table background at an exact 2x scale
    public class TableBackgroundPanel : Panel
    {
        public TableBackgroundPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(15, 46, 37);
        }

        private Image customImage;
        private Color tint = Color.Transparent;
        private Bitmap scaled; // the finished background. Every see-through control paints it, so it has to be fast

        // special levels: their own background image (if it exists) or a colour over the normal felt
        public void SetTheme(Image image, Color overlay)
        {
            customImage = image;
            tint = overlay;
            scaled?.Dispose();
            scaled = null;
            Invalidate(true);
        }

        public void ClearTheme() => SetTheme(null, Color.Transparent);

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientSize.Width == 0 || ClientSize.Height == 0) return;
            if (scaled == null || scaled.Size != ClientSize)
            {
                scaled?.Dispose();
                scaled = new Bitmap(ClientSize.Width, ClientSize.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                using (var g = Graphics.FromImage(scaled)) PaintTheme(g);
            }
            e.Graphics.DrawImageUnscaled(scaled, 0, 0);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) scaled?.Dispose();
            base.Dispose(disposing);
        }

        private void PaintTheme(Graphics g)
        {
            Image bg = DesignMode ? null : (customImage ?? PixelAssets.TableBackground);
            if (bg == null)
            {
                using (var brush = new SolidBrush(BackColor)) g.FillRectangle(brush, ClientRectangle);
            }
            else
            {
                PixelAssets.PreparePixelGraphics(g);
                // cover the whole panel with an integer scale, centred
                int scale = Math.Max(1, (int)Math.Ceiling(Math.Max((double)Width / bg.Width, (double)Height / bg.Height)));
                int w = bg.Width * scale, h = bg.Height * scale;
                g.DrawImage(bg, new Rectangle((Width - w) / 2, (Height - h) / 2, w, h));
            }
            // the tint only colours the default felt, a custom image is shown as it is
            if (customImage == null && tint.A > 0)
                using (var brush = new SolidBrush(tint)) g.FillRectangle(brush, ClientRectangle);
        }
    }

    // a value picker drawn as  CAPTION  [-] 3 [+]
    public class PixelStepper : PixelControl
    {
        private int minimum = 1, maximum = 8, value = 1;
        private Rectangle minusBox, plusBox;

        public event EventHandler ValueChanged;

        public PixelStepper()
        {
            Size = new Size(240, 32);
            Cursor = Cursors.Hand;
        }

        [DefaultValue(1)] public int Minimum { get => minimum; set { minimum = value; Value = Math.Max(Value, value); } }
        [DefaultValue(8)] public int Maximum { get => maximum; set { maximum = value; Value = Math.Min(Value, value); } }

        [DefaultValue(1)]
        public int Value
        {
            get => value;
            set
            {
                int clamped = Math.Max(minimum, Math.Min(maximum, value));
                if (clamped == this.value) return;
                this.value = clamped;
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void PaintPixel(Graphics g)
        {
            int box = Height - 4;
            plusBox = new Rectangle(Width - box - 2, 2, box, box);
            var valueBox = new Rectangle(plusBox.X - 44, 2, 40, box);
            minusBox = new Rectangle(valueBox.X - box - 4, 2, box, box);

            PixelAssets.DrawText(g, Text, PixelAssets.Font(14f), Pal.Cream,
                new Rectangle(0, 0, minusBox.X - 6, Height), StringAlignment.Near);

            DrawBox(g, minusBox, "-", Enabled && value > minimum);
            DrawBox(g, plusBox, "+", Enabled && value < maximum);
            PixelAssets.FillNotched(g, Pal.Ink, valueBox);
            PixelAssets.DrawText(g, value.ToString(), PixelAssets.Font(16f), Pal.Gold, valueBox);
        }

        private void DrawBox(Graphics g, Rectangle r, string symbol, bool active)
        {
            PixelAssets.FillNotched(g, Pal.Ink, r);
            PixelAssets.FillNotched(g, active ? Pal.Orange : Pal.Gray, Rectangle.Inflate(r, -2, -2));
            PixelAssets.DrawText(g, symbol, PixelAssets.Font(16f), active ? Color.White : Pal.Muted, r);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled) return;
            if (minusBox.Contains(e.Location)) Value--;
            else if (plusBox.Contains(e.Location)) Value++;
        }

        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
    }

    // clickable chip used in the betting tray
    public class ChipButton : PixelControl
    {
        private bool hover;
        private int chipValue = 5;
        private long unit = 1;

        public ChipButton()
        {
            Size = new Size(72, 96);
            Cursor = Cursors.Hand;
        }

        [DefaultValue(5)]
        public int ChipValue
        {
            get => chipValue;
            set { chipValue = value; Invalidate(); }
        }

        // rich players get bigger chips: the chip is worth its value times this
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public long Unit
        {
            get => unit;
            set { if (unit != value) { unit = value; Invalidate(); } }
        }

        public long Worth => chipValue * unit;

        protected override void PaintPixel(Graphics g)
        {
            Image chip = DesignMode ? null : PixelAssets.Chip(chipValue);
            int lift = hover && Enabled ? 6 : 0;
            int size = chip != null ? chip.Width * PixelAssets.Scale : 64;
            int x = (Width - size) / 2;
            int y = 8 - lift;

            if (chip != null)
            {
                // shadow under the chip
                using (var shadow = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                    g.FillEllipse(shadow, x + 6, 8 + size - 10, size - 12, 10);
                if (!Enabled)
                {
                    using (var attrs = DisabledAttributes())
                        g.DrawImage(chip, new Rectangle(x, y, size, size), 0, 0, chip.Width, chip.Height, GraphicsUnit.Pixel, attrs);
                }
                else
                {
                    g.DrawImage(chip, new Rectangle(x, y, size, size));
                }
            }
            else
            {
                g.FillEllipse(Brushes.DarkRed, x, y, size, size);
            }

            PixelAssets.DrawText(g, Money.Text(Worth), PixelAssets.Font(14f), Enabled ? Pal.Gold : Pal.Muted,
                new Rectangle(0, size + 10, Width, Height - size - 10));
        }

        private static System.Drawing.Imaging.ImageAttributes DisabledAttributes()
        {
            var matrix = new System.Drawing.Imaging.ColorMatrix(new[]
            {
                new float[] { 0.3f, 0.3f, 0.3f, 0, 0 },
                new float[] { 0.5f, 0.5f, 0.5f, 0, 0 },
                new float[] { 0.1f, 0.1f, 0.1f, 0, 0 },
                new float[] { 0, 0, 0, 0.6f, 0 },
                new float[] { 0, 0, 0, 0, 1 },
            });
            var attrs = new System.Drawing.Imaging.ImageAttributes();
            attrs.SetColorMatrix(matrix);
            return attrs;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); }
    }

    // scrolling game log drawn with the pixel font
    public class LogView : PixelControl
    {
        private readonly System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string>();
        private const int MaxLines = 200;

        public LogView()
        {
            Size = new Size(400, 150);
        }

        public void Append(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            foreach (string line in message.Split('\n'))
                if (!string.IsNullOrWhiteSpace(line)) lines.Add(line.Trim());
            while (lines.Count > MaxLines) lines.RemoveAt(0);
            Invalidate();
        }

        public void Clear()
        {
            lines.Clear();
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);
            PixelAssets.FillNotched(g, Pal.Ink, outer, 6);
            PixelAssets.FillNotched(g, Pal.PanelBorder, Rectangle.Inflate(outer, -2, -2), 6);
            PixelAssets.FillNotched(g, Color.FromArgb(235, 20, 17, 30), Rectangle.Inflate(outer, -6, -6), 4);

            Font font = PixelAssets.Font(12f);
            int lineHeight = 16;
            int textWidth = Width - 24;
            int y = Height - 10 - lineHeight;

            // newest line at the bottom, older lines fade out upwards
            for (int i = lines.Count - 1; i >= 0 && y > 4; i--)
            {
                var wrapped = Wrap(g, lines[i], font, textWidth);
                for (int w = wrapped.Count - 1; w >= 0 && y > 4; w--)
                {
                    Color color = i == lines.Count - 1 ? Pal.Gold : Pal.Cream;
                    PixelAssets.DrawText(g, wrapped[w], font, color,
                        new Rectangle(12, y, textWidth, lineHeight), StringAlignment.Near, StringAlignment.Center, 1);
                    y -= lineHeight;
                }
            }
        }

        private static System.Collections.Generic.List<string> Wrap(Graphics g, string text, Font font, int width)
        {
            var result = new System.Collections.Generic.List<string>();
            string current = "";
            foreach (string word in text.Split(' '))
            {
                string attempt = current.Length == 0 ? word : current + " " + word;
                if (current.Length > 0 && g.MeasureString(attempt, font, int.MaxValue, StringFormat.GenericTypographic).Width > width)
                {
                    result.Add(current);
                    current = word;
                }
                else current = attempt;
            }
            if (current.Length > 0) result.Add(current);
            return result;
        }
    }

    // big title for the main menu: logo art + game name
    public class LogoView : PixelControl
    {
        public LogoView()
        {
            Size = new Size(640, 330);
        }

        protected override void PaintPixel(Graphics g)
        {
            Image logo = DesignMode ? null : PixelAssets.Logo;
            int logoBottom = 0;
            if (logo != null)
            {
                int scale = 2;
                int w = logo.Width * scale, h = logo.Height * scale;
                g.DrawImage(logo, new Rectangle((Width - w) / 2, 0, w, h));
                logoBottom = h;
            }

            var titleRect = new Rectangle(0, logoBottom + 4, Width, 64);
            PixelAssets.DrawText(g, "BLACKJACK", PixelAssets.Font(56f), Pal.Gold, titleRect, StringAlignment.Center, StringAlignment.Center, 5);
            PixelAssets.DrawText(g, "DEALER SIMULATOR", PixelAssets.Font(20f), Pal.Cream,
                new Rectangle(0, titleRect.Bottom + 2, Width, 30), StringAlignment.Center, StringAlignment.Center, 3);
        }
    }
}
