using System;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    // one place in the chip rack: the chip, how many you have and its key
    public class ChipSlotView : PixelControl
    {
        private readonly string key;
        private bool usable, onBet, hover;

        public ChipStack Stack { get; private set; }

        public ChipSlotView(string key)
        {
            this.key = key;
        }

        // stack = null shows an empty place. onBet = one of these lies on the bet now
        public void SetStack(ChipStack stack, bool canUse, bool isOnBet)
        {
            Stack = stack;
            usable = canUse && stack != null;
            onBet = isOnBet;
            Cursor = usable ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);
            Image icon = Stack?.Chip.Icon;
            int size = 32 * PixelAssets.Scale;
            var place = new Rectangle((Width - size) / 2, 4, size, size);
            if (Stack == null)
            {
                using (var pen = new Pen(Color.FromArgb(70, Pal.Cream), 2) { DashPattern = new float[] { 2, 2 } })
                    g.DrawEllipse(pen, Rectangle.Inflate(place, -8, -8));
                return;
            }

            if (onBet) PixelAssets.FillNotched(g, PixelAssets.Darken(Pal.Gold, 0.55f), outer);
            if (hover && usable) place.Y -= 3;
            if (icon != null) g.DrawImage(icon, place);
            else PixelAssets.FillNotched(g, Stack.Chip.Color, Rectangle.Inflate(place, -8, -8));
            if (!usable) PixelAssets.FillNotched(g, Color.FromArgb(120, Pal.Ink), outer);

            PixelAssets.DrawText(g, onBet ? "ON BET" : $"{key}  X{Stack.Count}", PixelAssets.Font(12f),
                onBet ? Pal.Gold : usable ? Pal.Cream : Pal.Muted, new Rectangle(0, Height - 21, Width, 18));
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    }

    // the special chips of the player (run mode). Clicking one lays it on the bet or takes it off again.
    public class ChipRackPanel : PixelPanel
    {
        private static readonly string[] keys = { "4", "5", "6", "7" };
        private readonly ChipSlotView[] slots = new ChipSlotView[RunState.ChipSlots];
        private readonly PixelLabel hint = new PixelLabel
        {
            FontPixelSize = 12f, Bounds = new Rectangle(66, 10, 262, 22), TextAlign = ContentAlignment.MiddleRight
        };
        private string idleHint = "";
        private SpecialChip betChip;

        // the index of the clicked place
        public event EventHandler<int> SlotClicked;

        public ChipRackPanel()
        {
            AccentColor = Pal.Orange;
            Size = new Size(340, 132);
            Controls.Add(new PixelLabel
            {
                Text = "CHIPS", FontPixelSize = 14f, ForeColor = Pal.Orange, Bounds = new Rectangle(14, 10, 52, 22)
            });
            Controls.Add(hint);

            const int gap = 4;
            int w = (Width - 24 - gap * (slots.Length - 1)) / slots.Length;
            for (int i = 0; i < slots.Length; i++)
            {
                int index = i; // own copy for the click handler
                slots[i] = new ChipSlotView(keys[i]) { Bounds = new Rectangle(12 + i * (w + gap), 34, w, 90) };
                slots[i].Click += (s, e) => SlotClicked?.Invoke(this, index);
                slots[i].MouseEnter += (s, e) => ShowHint(((ChipSlotView)s).Stack?.Chip);
                slots[i].MouseLeave += (s, e) => ShowHint(null);
                Controls.Add(slots[i]);
            }
        }

        public void Show(RunState run, Table table)
        {
            bool betting = !table.Rules.NoExtras && table.State == GameState.Betting;
            betChip = table.BetChip;
            idleHint = table.Rules.NoExtras ? "LOCKED IN THIS LEVEL" : run.ChipRack.Count == 0 ? "BUY SPECIAL CHIPS IN THE SHOP" : betting ? "LAY ONE ON YOUR BET" : "USE WHILE YOU BET";
            for (int i = 0; i < slots.Length; i++)
            {
                ChipStack stack = i < run.ChipRack.Count ? run.ChipRack[i] : null;
                slots[i].SetStack(stack, betting, betting && stack != null && stack.Chip == betChip);
            }
            ShowHint(null);
        }

        // what the chip under the mouse does, otherwise the one on the bet
        private void ShowHint(SpecialChip hovered)
        {
            SpecialChip chip = hovered ?? betChip;
            hint.Text = chip != null ? chip.Description : idleHint;
            hint.ForeColor = chip != null ? Pal.Gold : Pal.Muted;
        }
    }
}
