using System.Drawing;

namespace Blackjack_course
{
    // draws what a special card looks like: a coloured frame and a tag on top of the normal card
    public static class CardArt
    {
        public static void Draw(Graphics g, Card card, int x, int y, int scale)
        {
            PixelAssets.DrawScaled(g, card.CardImage, x, y, scale);
            DrawEffect(g, card, x, y, scale);
        }

        public static void DrawEffect(Graphics g, Card card, int x, int y, int scale)
        {
            if (card.Effect == null) return;
            // grey when the dealer has the card and the effect does nothing
            bool works = !card.HeldByDealer || card.Effect.DealerBonus != 0;
            Color color = works ? card.Effect.Color : Pal.Gray;

            int w = PixelAssets.CardSize.Width * scale, h = PixelAssets.CardSize.Height * scale;
            int t = 2 * scale; // frame thickness
            using (var brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, x + t, y, w - 2 * t, t);
                g.FillRectangle(brush, x + t, y + h - t, w - 2 * t, t);
                g.FillRectangle(brush, x, y + t, t, h - 2 * t);
                g.FillRectangle(brush, x + w - t, y + t, t, h - 2 * t);
            }

            // left side, so it stays visible under the next card. On the table it sits
            // above the corner that is used for the item bonus
            Rectangle tag = scale > 1 ? new Rectangle(x, y + h - 54, 34, 26) : new Rectangle(x, y + h - 20, 28, 20);
            PixelAssets.FillNotched(g, Pal.Ink, tag, scale > 1 ? 4 : 2);
            PixelAssets.FillNotched(g, color, Rectangle.Inflate(tag, -2, -2), 2);
            PixelAssets.DrawText(g, card.Effect.Symbol, PixelAssets.Font(scale > 1 ? 14f : 12f), Color.White, tag,
                StringAlignment.Center, StringAlignment.Center, scale > 1 ? 2 : 0);
        }
    }
}
