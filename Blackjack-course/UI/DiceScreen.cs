using System;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    // two dice that tumble before they show the result
    public class DiceView : PixelControl
    {
        private const int RollMs = 1100;
        private const int DieSize = 96;
        private readonly Timer timer = new Timer { Interval = 80 };
        private DateTime rollStart;
        private int die1 = 5, die2 = 6;
        private int shown1 = 5, shown2 = 6;

        public bool Rolling => timer.Enabled;
        public event EventHandler Stopped;

        public DiceView()
        {
            Size = new Size(DieSize * 2 + 24, DieSize + 16);
            timer.Tick += (s, e) => Step();
        }

        public void Roll(int first, int second)
        {
            die1 = first;
            die2 = second;
            rollStart = DateTime.Now;
            timer.Start();
        }

        // jumps to the end of the roll
        public void Finish()
        {
            if (!Rolling) return;
            timer.Stop();
            shown1 = die1;
            shown2 = die2;
            Invalidate();
            Stopped?.Invoke(this, EventArgs.Empty);
        }

        private void Step()
        {
            if ((DateTime.Now - rollStart).TotalMilliseconds >= RollMs) { Finish(); return; }
            shown1 = 1 + Deck.RandomBelow(6);
            shown2 = 1 + Deck.RandomBelow(6);
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            // the dice hop while they roll
            int hop1 = Rolling ? Deck.RandomBelow(13) : 8, hop2 = Rolling ? Deck.RandomBelow(13) : 8;
            DrawDie(g, new Rectangle(0, hop1, DieSize, DieSize), shown1);
            DrawDie(g, new Rectangle(DieSize + 24, hop2, DieSize, DieSize), shown2);
        }

        public static void DrawDie(Graphics g, Rectangle r, int value)
        {
            PixelAssets.FillNotched(g, Pal.Ink, r, 8);
            PixelAssets.FillNotched(g, PixelAssets.Darken(Pal.Cream, 0.25f), Rectangle.Inflate(r, -4, -4), 6);
            PixelAssets.FillNotched(g, Pal.Cream, new Rectangle(r.X + 4, r.Y + 4, r.Width - 8, r.Height - 14), 6);

            // the dots lie on a grid of 3 x 3
            int dot = r.Width / 6 / 2 * 2, step = r.Width / 4;
            int cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2 - 3;
            Action<int, int> draw = (col, row) =>
                PixelAssets.FillNotched(g, Pal.Red, new Rectangle(cx + col * step - dot / 2, cy + row * step - dot / 2, dot, dot), 2);
            if (value % 2 == 1) draw(0, 0);
            if (value >= 2) { draw(-1, -1); draw(1, 1); }
            if (value >= 4) { draw(1, -1); draw(-1, 1); }
            if (value == 6) { draw(-1, 0); draw(1, 0); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }
    }

    // shop overlay for the dice table: click an item to roll for it, the rules are in ItemDice
    public class DiceScreen : OverlayScreen
    {
        private readonly PixelLabel coins, info;
        private readonly DiceView dice = new DiceView { Location = new Point(75, 112) };
        private readonly ItemSlotView[] slots = new ItemSlotView[RunState.ItemSlots];
        private readonly PrizeList results = new PrizeList(330, 3) { Location = new Point(420, 146) };
        private RunState run;
        private DiceResult result;

        // fired after a roll was paid for
        public event EventHandler Rolled;

        public DiceScreen() : base(new Size(780, 470))
        {
            Window.AccentColor = Pal.Red;
            AddLabel("DICE TABLE", 32f, Pal.Gold, new Rectangle(20, 16, 740, 44));
            info = AddLabel("", 16f, Pal.Cream, new Rectangle(20, 64, 740, 30));
            coins = AddLabel("", 18f, Pal.Gold, new Rectangle(420, 108, 330, 30));

            results.Add($"2 TO {ItemDice.OneUseFrom - 1}", "THE ITEM BREAKS", Pal.Red);
            results.Add($"{ItemDice.OneUseFrom} TO {ItemDice.TwoUsesFrom - 1}", "THE ITEM GETS 1 MORE USE", Pal.Cream);
            results.Add($"{ItemDice.TwoUsesFrom} TO 12", "THE ITEM GETS 2 MORE USES", Pal.Green);
            Window.Controls.Add(results);
            Window.Controls.Add(dice);

            for (int i = 0; i < slots.Length; i++)
            {
                int index = i; // own copy for the click handler
                slots[i] = new ItemSlotView(i + 1) { Bounds = new Rectangle(30 + i * 124, 246, 112, 112) };
                slots[i].Click += (s, e) => Roll(index);
                Window.Controls.Add(slots[i]);
            }
            AddCloseButton(new Rectangle(270, 384, 240, 58));
            dice.Stopped += (s, e) => ShowResult();
        }

        public void Open(Bitmap snapshot, RunState runState)
        {
            run = runState;
            results.Highlight(-1);
            info.ForeColor = Pal.Cream;
            info.Text = run.Items.Count == 0 ? "YOU HAVE NO ITEMS, BUY ONE FIRST"
                : run.Coins < run.RollCost ? $"YOU NEED {run.RollCost} COINS TO ROLL" : "CLICK AN ITEM TO ROLL FOR IT";
            RefreshSlots();
            ShowWindow(snapshot);
        }

        private void Roll(int slot)
        {
            if (dice.Rolling) return;
            DiceResult roll = run.RollDice(slot);
            if (roll == null) return;
            // the result counts at once, the dice only show it. The slots change when they lie still
            result = roll;
            coins.Text = $"COINS: {run.Coins}";
            info.Text = $"ROLLING FOR {roll.ItemName}...";
            info.ForeColor = Pal.Cream;
            results.Highlight(-1);
            dice.Roll(roll.Die1, roll.Die2);
        }

        private void ShowResult()
        {
            info.Text = $"{result.Total}! {result.ItemName} " +
                (result.Breaks ? "BREAKS" : $"GETS {result.ExtraUses} MORE USE{(result.ExtraUses == 1 ? "" : "S")}");
            info.ForeColor = result.Breaks ? Pal.Red : Pal.Green;
            results.Highlight(result.ExtraUses);
            RefreshSlots();
            Rolled?.Invoke(this, EventArgs.Empty);
        }

        private void RefreshSlots()
        {
            coins.Text = $"COINS: {run.Coins}";
            for (int i = 0; i < slots.Length; i++)
            {
                ItemSlot slot = i < run.Items.Count ? run.Items[i] : null;
                string text = slot == null ? "" : slot.Uses >= ItemDice.MaxUses ? "FULL" : $"ROLL - {run.RollCost}";
                slots[i].SetItem(slot, text, run.CanRollFor(i));
            }
        }

        // ENTER or SPACE skips the rolling dice
        public override void Accept()
        {
            if (dice.Rolling) dice.Finish();
        }

        public override bool HandleKey(Keys key)
        {
            switch (key)
            {
                case Keys.D1: case Keys.NumPad1: Roll(0); return true;
                case Keys.D2: case Keys.NumPad2: Roll(1); return true;
                case Keys.D3: case Keys.NumPad3: Roll(2); return true;
                default: return false;
            }
        }

        public override void Close()
        {
            dice.Finish();
            base.Close();
        }
    }
}
