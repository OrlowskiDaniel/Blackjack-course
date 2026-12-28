using System;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    // one skill slot on the table: the key, the name, what it does and the uses left this round
    public class SkillSlotView : PixelControl
    {
        private readonly string key;
        private SkillSlot slot;
        private int usesLeft;
        private bool usable;
        private bool hover;

        public SkillSlotView(string key)
        {
            this.key = key;
        }

        // skillSlot = null shows an empty slot
        public void SetSkill(SkillSlot skillSlot, bool canUse)
        {
            slot = skillSlot;
            usesLeft = slot?.UsesLeft ?? 0;
            usable = canUse;
            Cursor = usable ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);
            if (slot == null)
            {
                using (var pen = new Pen(Color.FromArgb(90, Pal.Cream), 2) { DashPattern = new float[] { 3, 3 } })
                    g.DrawRectangle(pen, Rectangle.Inflate(outer, -3, -3));
                PixelAssets.DrawText(g, "EMPTY", PixelAssets.Font(12f), Pal.Gray, outer);
                return;
            }

            Color color = slot.Skill.Color;
            PixelAssets.FillNotched(g, usable ? Pal.Gold : PixelAssets.Darken(color, 0.3f), outer, 4);
            PixelAssets.FillNotched(g, PixelAssets.Darken(color, !usable ? 0.75f : hover ? 0.35f : 0.55f),
                Rectangle.Inflate(outer, -3, -3), 4);

            Color text = usable ? Color.White : Pal.Muted;
            PixelAssets.DrawText(g, slot.Skill.Name, PixelAssets.Font(16f), text,
                new Rectangle(10, 6, Width - 60, 22), StringAlignment.Near);
            PixelAssets.DrawText(g, usesLeft > 0 ? $"{key} X{usesLeft}" : "USED", PixelAssets.Font(12f), usable ? Pal.Gold : Pal.Muted,
                new Rectangle(Width - 58, 8, 48, 18), StringAlignment.Far);
            PixelAssets.DrawText(g, slot.Skill.ShortText, PixelAssets.Font(12f), usable ? Pal.Cream : Pal.Muted,
                new Rectangle(10, Height - 26, Width - 20, 18), StringAlignment.Near);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    }

    // the player's active skills (run mode). Clicking a ready skill asks to use it.
    public class SkillSlotsPanel : PixelPanel
    {
        private static readonly string[] keys = { "Q", "W", "E" };
        private readonly PixelLabel hint = new PixelLabel
        {
            FontPixelSize = 12f, ForeColor = Pal.Muted, Bounds = new Rectangle(90, 10, 100, 24),
            TextAlign = ContentAlignment.MiddleRight
        };
        private readonly SkillSlotView[] slots = new SkillSlotView[RunState.MaxSkills];

        // the index of the clicked slot
        public event EventHandler<int> SlotClicked;

        public SkillSlotsPanel()
        {
            AccentColor = Pal.Purple;
            Size = new Size(204, 236);
            Controls.Add(new PixelLabel
            {
                Text = "SKILLS", FontPixelSize = 14f, ForeColor = Pal.Purple, Bounds = new Rectangle(14, 10, 80, 24)
            });
            Controls.Add(hint);

            const int gap = 6;
            int h = (Height - 36 - 12 - gap * (slots.Length - 1)) / slots.Length;
            for (int i = 0; i < slots.Length; i++)
            {
                int index = i; // own copy for the click handler
                slots[i] = new SkillSlotView(keys[i]) { Bounds = new Rectangle(12, 36 + i * (h + gap), Width - 24, h) };
                slots[i].Click += (s, e) => SlotClicked?.Invoke(this, index);
                Controls.Add(slots[i]);
            }
        }

        public void Show(RunState run, Table table)
        {
            hint.Text = table.Rules.NoExtras ? "LOCKED" : "EVERY ROUND";
            for (int i = 0; i < slots.Length; i++)
            {
                SkillSlot slot = i < run.Skills.Count ? run.Skills[i] : null;
                slots[i].SetSkill(slot, slot != null && slot.CanUse(table));
            }
        }
    }
}
