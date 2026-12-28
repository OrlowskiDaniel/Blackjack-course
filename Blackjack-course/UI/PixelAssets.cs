using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;

namespace Blackjack_course
{
    // central place that loads the pixel-art assets (cards, chips, background, font)
    // and holds the shared colour palette + drawing helpers used by the custom controls
    public static class PixelAssets
    {
        // every pixel-art image is drawn at 2x so it stays crisp
        public const int Scale = 2;

        // chip denominations, from low to high (file names are chips/chip_<value>.png)
        public static readonly int[] ChipValues = { 1, 5, 25, 100, 500 };

        private static readonly Dictionary<string, Image> images = new Dictionary<string, Image>();
        private static readonly Dictionary<float, Font> fonts = new Dictionary<float, Font>();
        private static PrivateFontCollection fontCollection;
        private static FontFamily pixelFamily;
        private static bool fontLoaded;

        // a thinner font with more space between the letters, for all small text. It is always
        // drawn at its own pixel size: scaling a pixel font to 12 or 14 makes it unreadable
        private const float SmallTextLimit = 14f;
        private const float SmallFontSize = 16f; // letters are 9 pixels high at this size
        private static PrivateFontCollection smallCollection;
        private static Font smallFont;

        // Resources folder next to the exe (copied there on build)
        public static string ResourceRoot =>
            Path.Combine(Path.GetDirectoryName(typeof(PixelAssets).Assembly.Location) ?? "", "Resources");

        // -- images -----------------------------------------------

        public static Image Load(string relativePath)
        {
            if (images.TryGetValue(relativePath, out Image cached)) return cached;

            string path = Path.Combine(ResourceRoot, relativePath);
            Image image = null;
            if (File.Exists(path))
            {
                // copy into a new bitmap so the file is not locked while the game runs
                using (var stream = File.OpenRead(path))
                using (var loaded = Image.FromStream(stream))
                    image = new Bitmap(loaded);
            }
            images[relativePath] = image;
            return image;
        }

        public static Image CardFace(Rank rank, Suit suit) => Load($"cards/{rank}_of_{suit}.png");
        public static Image CardBack => Load("cards/Card_Back.png");
        public static Image Chip(int value) => Load($"chips/chip_{value}.png");
        public static Image TableBackground => Load("ui/table_bg.png");
        public static Image Logo => Load("ui/logo.png");

        // native size of one card in pixels (before Scale)
        public static Size CardSize => CardBack != null ? CardBack.Size : new Size(64, 88);

        // -- font -------------------------------------------------

        // pixel font at a size given in screen pixels. Sizes up to 14 all give the small font
        public static Font Font(float pixelSize)
        {
            if (fonts.TryGetValue(pixelSize, out Font cached)) return cached;
            EnsureFontLoaded();
            if (pixelSize <= SmallTextLimit && smallFont != null) return smallFont;

            Font font = pixelFamily != null
                ? new Font(pixelFamily, pixelSize, FontStyle.Regular, GraphicsUnit.Pixel)
                : new Font("Consolas", pixelSize * 0.85f, FontStyle.Bold, GraphicsUnit.Pixel);
            fonts[pixelSize] = font;
            return font;
        }

        private static void EnsureFontLoaded()
        {
            if (fontLoaded) return;
            fontLoaded = true;
            pixelFamily = LoadFamily("JackpotPixel.ttf", out fontCollection);
            FontFamily smallFamily = LoadFamily("JackpotPixelSmall.ttf", out smallCollection);
            if (smallFamily != null)
                smallFont = new Font(smallFamily, SmallFontSize, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        // null when the file is missing or broken. The collection has to stay alive as long as the font
        private static FontFamily LoadFamily(string fileName, out PrivateFontCollection collection)
        {
            collection = new PrivateFontCollection();
            string path = Path.Combine(ResourceRoot, "ui", fileName);
            if (!File.Exists(path)) return null;
            try
            {
                collection.AddFontFile(path);
                return collection.Families.Length > 0 ? collection.Families[0] : null;
            }
            catch (Exception)
            {
                return null; // fall back to Consolas
            }
        }

        // -- drawing helpers --------------------------------------

        // nearest-neighbour scaling, no anti-aliasing: keeps pixel art sharp
        public static void PreparePixelGraphics(Graphics g)
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.SmoothingMode = SmoothingMode.None;
            g.CompositingQuality = CompositingQuality.HighSpeed;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
        }

        public static void DrawScaled(Graphics g, Image image, int x, int y, int scale = Scale)
        {
            if (image == null) return;
            g.DrawImage(image, new Rectangle(x, y, image.Width * scale, image.Height * scale));
        }

        // rectangle with chunky notched corners, the shape used for every panel and button
        public static void FillNotched(Graphics g, Brush brush, Rectangle r, int notch = 4)
        {
            if (r.Width <= notch * 2 || r.Height <= notch * 2)
            {
                g.FillRectangle(brush, r);
                return;
            }
            g.FillRectangle(brush, r.X + notch, r.Y, r.Width - notch * 2, r.Height);
            g.FillRectangle(brush, r.X, r.Y + notch, r.Width, r.Height - notch * 2);
            int half = notch / 2;
            g.FillRectangle(brush, r.X + half, r.Y + half, r.Width - half * 2, r.Height - half * 2);
        }

        public static void FillNotched(Graphics g, Color color, Rectangle r, int notch = 4)
        {
            using (var brush = new SolidBrush(color))
                FillNotched(g, brush, r, notch);
        }

        // text with a hard drop shadow
        public static void DrawText(Graphics g, string text, Font font, Color color, Rectangle bounds,
            StringAlignment horizontal = StringAlignment.Center,
            StringAlignment vertical = StringAlignment.Center,
            int shadow = 2)
        {
            if (string.IsNullOrEmpty(text)) return;
            using (var format = new StringFormat(StringFormat.GenericTypographic))
            {
                format.Alignment = horizontal;
                format.LineAlignment = vertical;
                format.Trimming = StringTrimming.None;
                format.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces;
                format.FormatFlags &= ~StringFormatFlags.LineLimit; // also draw when the box is a bit too low
                if (ReferenceEquals(font, smallFont))
                {
                    // start on a whole pixel (centred text can end up on a half one) and keep the shadow thin
                    SizeF size = g.MeasureString(text, font, int.MaxValue, format);
                    bounds = new Rectangle(
                        AlignStart(bounds.X, bounds.Width, size.Width, horizontal),
                        AlignStart(bounds.Y, bounds.Height, size.Height, vertical),
                        (int)Math.Ceiling(size.Width) + 2, (int)Math.Ceiling(size.Height));
                    format.Alignment = format.LineAlignment = StringAlignment.Near;
                    shadow = Math.Min(shadow, 1);
                }
                if (shadow > 0)
                {
                    var shadowBounds = new Rectangle(bounds.X + shadow, bounds.Y + shadow, bounds.Width, bounds.Height);
                    using (var shadowBrush = new SolidBrush(Pal.Shadow))
                        g.DrawString(text, font, shadowBrush, shadowBounds, format);
                }
                using (var brush = new SolidBrush(color))
                    g.DrawString(text, font, brush, bounds, format);
            }
        }

        private static int AlignStart(int start, int space, float used, StringAlignment align)
        {
            if (align == StringAlignment.Near) return start;
            float free = space - used;
            return start + (int)Math.Round(align == StringAlignment.Center ? free / 2 : free);
        }

        public static Color Darken(Color c, float amount)
        {
            float k = 1f - amount;
            return Color.FromArgb(c.A, (int)(c.R * k), (int)(c.G * k), (int)(c.B * k));
        }

        public static Color Lighten(Color c, float amount)
        {
            return Color.FromArgb(c.A,
                c.R + (int)((255 - c.R) * amount),
                c.G + (int)((255 - c.G) * amount),
                c.B + (int)((255 - c.B) * amount));
        }

        // what a $1 chip is worth next to this many chips: 1, and 10 times more for every extra digit
        // from 10000 on. Keeps the chip tray and the stacks useful with a lot of money
        public static long ChipUnit(long amount)
        {
            long unit = 1;
            while (amount / unit >= 10000) unit *= 10;
            return unit;
        }

        // breaks an amount into chip denominations, biggest first (e.g. 130 -> 100, 25, 5).
        // Big amounts are counted in ChipUnits, so the stack stays small
        public static List<int> BreakIntoChips(long amount)
        {
            amount /= ChipUnit(amount);
            var chips = new List<int>();
            for (int i = ChipValues.Length - 1; i >= 0 && amount > 0; i--)
            {
                while (amount >= ChipValues[i])
                {
                    chips.Add(ChipValues[i]);
                    amount -= ChipValues[i];
                }
            }
            return chips;
        }
    }

    // shared palette so every control uses the same colours
    public static class Pal
    {
        public static readonly Color Ink = ColorTranslator.FromHtml("#1a1423");
        public static readonly Color Shadow = Color.FromArgb(200, 11, 10, 16);
        public static readonly Color PanelFill = Color.FromArgb(215, 30, 26, 44);
        public static readonly Color PanelBorder = ColorTranslator.FromHtml("#4a4266");
        public static readonly Color PanelInner = ColorTranslator.FromHtml("#3d3456");
        public static readonly Color Cream = ColorTranslator.FromHtml("#f4ecd8");
        public static readonly Color Muted = ColorTranslator.FromHtml("#a9a3bf");
        public static readonly Color Red = ColorTranslator.FromHtml("#e33b3b");
        public static readonly Color Blue = ColorTranslator.FromHtml("#3d6fd6");
        public static readonly Color Orange = ColorTranslator.FromHtml("#f08a24");
        public static readonly Color Green = ColorTranslator.FromHtml("#3c9a6e");
        public static readonly Color Gold = ColorTranslator.FromHtml("#f5c542");
        public static readonly Color Purple = ColorTranslator.FromHtml("#8a4fd1");
        public static readonly Color Gray = ColorTranslator.FromHtml("#5a5a6e");
    }
}
