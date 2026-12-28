using System;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    // one item slot on the table: the item's icon, its bonus, the uses left when there
    // is more than one, and what your total becomes when you use it
    public class ItemSlotView : PixelControl
    {
        private readonly int number; // 1, 2, 3: also the key that uses the slot
        private Item item;
        private int uses;
        private string info = "";
        private bool usable;
        private bool hover;

        public ItemSlotView(int number)
        {
            this.number = number;
        }

        // slot = null shows an empty slot
        public void SetItem(ItemSlot slot, string infoText, bool canUse)
        {
            item = slot?.Item;
            uses = slot?.Uses ?? 0;
            info = infoText;
            usable = canUse;
            Cursor = usable ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);
            if (item == null)
            {
                using (var pen = new Pen(Color.FromArgb(90, Pal.Cream), 2) { DashPattern = new float[] { 3, 3 } })
                    g.DrawRectangle(pen, Rectangle.Inflate(outer, -3, -3));
                PixelAssets.DrawText(g, "EMPTY", PixelAssets.Font(12f), Pal.Gray, outer);
                return;
            }

            Color color = item.CardBonus > 0 ? Pal.Green : Pal.Blue;
            var inner = Rectangle.Inflate(outer, -3, -3);
            PixelAssets.FillNotched(g, usable ? Pal.Gold : color, outer, 4);
            PixelAssets.FillNotched(g, PixelAssets.Darken(color, usable && hover ? 0.35f : 0.6f), inner, 4);
            if (item.Icon != null)
                PixelAssets.DrawScaled(g, item.Icon, (Width - item.Icon.Width * PixelAssets.Scale) / 2, 20);
            // items you can't use right now are dimmed
            if (!usable) PixelAssets.FillNotched(g, Color.FromArgb(120, Pal.Ink), inner, 4);

            PixelAssets.DrawText(g, number.ToString(), PixelAssets.Font(12f), Pal.Muted,
                new Rectangle(9, 7, 20, 14), StringAlignment.Near);
            if (uses > 1)
                PixelAssets.DrawText(g, "X" + uses, PixelAssets.Font(12f), Pal.Gold,
                    new Rectangle(26, 7, 30, 14), StringAlignment.Near);
            PixelAssets.DrawText(g, item.Symbol, PixelAssets.Font(20f), usable ? Color.White : Pal.Cream,
                new Rectangle(Width - 58, 5, 50, 22), StringAlignment.Far);
            PixelAssets.DrawText(g, info, PixelAssets.Font(12f), Pal.Cream,
                new Rectangle(0, Height - 24, Width, 18));
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    }

    // the player's item slots (run mode). Clicking a filled slot asks to use that item.
    public class ItemSlotsPanel : PixelPanel
    {
        private readonly ItemSlotView[] slots = new ItemSlotView[RunState.ItemSlots];
        private readonly PixelLabel title = new PixelLabel
        {
            Text = "ITEMS", FontPixelSize = 14f, ForeColor = Pal.Gold, Bounds = new Rectangle(14, 10, 80, 24)
        };
        private readonly PixelLabel hint = new PixelLabel
        {
            FontPixelSize = 12f, ForeColor = Pal.Muted, Bounds = new Rectangle(94, 10, 236, 24),
            TextAlign = ContentAlignment.MiddleRight
        };

        // the index of the clicked slot
        public event EventHandler<int> SlotClicked;

        public ItemSlotsPanel()
        {
            AccentColor = Pal.Gold;
            Size = new Size(344, 154);
            Controls.Add(title);
            Controls.Add(hint);

            const int gap = 8;
            int w = (Width - 28 - gap * (slots.Length - 1)) / slots.Length;
            for (int i = 0; i < slots.Length; i++)
            {
                int index = i; // own copy for the click handler
                slots[i] = new ItemSlotView(i + 1) { Bounds = new Rectangle(14 + i * (w + gap), 36, w, 108) };
                slots[i].Click += (s, e) => SlotClicked?.Invoke(this, index);
                Controls.Add(slots[i]);
            }
        }

        public void Show(RunState run, Table table)
        {
            bool locked = table.Rules.NoExtras, yourTurn = !locked && table.State == GameState.PlayerTurns;
            hint.Text = locked ? "LOCKED IN THIS LEVEL" : run.Items.Count == 0 ? "BUY ITEMS IN THE SHOP" : yourTurn ? "CHANGES YOUR LAST CARD" : "USE ON YOUR TURN";
            for (int i = 0; i < slots.Length; i++)
            {
                ItemSlot slot = i < run.Items.Count ? run.Items[i] : null;
                Item item = slot?.Item;
                bool canUse = item != null && table.CanUseItem(item);
                string info = "";
                if (canUse) info = $"{table.Players[0].Hands[0].Total} > {table.TotalWithItem(item)}";
                else if (item != null && yourTurn) info = "TOO HIGH";
                slots[i].SetItem(slot, info, canUse);
            }
        }
    }
}
