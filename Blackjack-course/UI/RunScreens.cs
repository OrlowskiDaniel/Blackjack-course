using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Blackjack_course
{
    // list of all multipliers of the run: name, what it is for and the current value.
    // Buffed values are green, the highlighted row is gold.
    public class StatList : PixelControl
    {
        private class Row
        {
            public string Name, Description, Value;
            public Color Color;
        }

        private const int RowHeight = 42;
        private readonly bool showDescriptions;
        private List<Row> rows = new List<Row>();
        private string highlighted;

        public StatList(bool showDescriptions, int width)
        {
            this.showDescriptions = showDescriptions;
            Size = new Size(width, RowHeight * (new SpecialHandStats().All.Count + 2));
        }

        // highlight = name of the row to mark, null for none
        public void Show(RunState run, string highlight = null)
        {
            highlighted = highlight;
            TableRules rules = run.UpcomingLevel.Rules;
            float bonus = run.Specials.WinBonus;
            rows = new List<Row>
            {
                new Row
                {
                    Name = Roulette.EveryWin, Value = $"X{rules.WinMultiplier + bonus:0.##}",
                    Description = $"stage x{rules.WinMultiplier:0.##}" + (bonus > 0 ? $" + bonus x{bonus:0.##}" : ""),
                    Color = bonus > 0 ? Pal.Green : Pal.Cream
                }
            };
            foreach (SpecialHandStat stat in run.Specials.All)
            {
                bool loses = stat.Kind == SpecialHand.Push && rules.PushLoses;
                rows.Add(new Row
                {
                    Name = stat.Name, Description = stat.Description,
                    Value = loses ? "LOSES" : $"X{stat.Multiplier:0.##}",
                    Color = loses ? Pal.Red : stat.Bonus > 0 ? Pal.Green : Pal.Cream
                });
            }
            rows.Add(new Row
            {
                Name = Roulette.Luck, Description = "chance that a roulette spin counts double",
                Value = $"{run.LuckChance}%", Color = run.Luck > 0 ? Pal.Green : Pal.Cream
            });
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                Row row = rows[i];
                bool marked = row.Name == highlighted;
                var r = new Rectangle(0, i * RowHeight, Width - 1, RowHeight - 4);
                if (marked) PixelAssets.FillNotched(g, Pal.Gold, r);
                PixelAssets.FillNotched(g, marked ? PixelAssets.Darken(Pal.Gold, 0.75f) : Color.FromArgb(255, 36, 31, 52),
                    marked ? Rectangle.Inflate(r, -3, -3) : r);
                var text = new Rectangle(14, r.Y, Width - 28, r.Height);
                PixelAssets.DrawText(g, row.Name, PixelAssets.Font(16f), marked ? Pal.Gold : Pal.Cream, text, StringAlignment.Near);
                if (showDescriptions)
                    PixelAssets.DrawText(g, row.Description.ToUpper(), PixelAssets.Font(12f), Pal.Muted,
                        new Rectangle(190, r.Y, Width - 300, r.Height), StringAlignment.Near);
                PixelAssets.DrawText(g, row.Value, PixelAssets.Font(18f), marked ? Pal.Gold : row.Color, text, StringAlignment.Far);
            }
        }
    }

    // overlay with every multiplier of the run and the passives you own
    public class MultipliersScreen : OverlayScreen
    {
        private readonly StatList stats = new StatList(true, 720) { Location = new Point(30, 72) };
        private readonly PixelLabel passives;

        public MultipliersScreen() : base(new Size(780, 552))
        {
            AddLabel("MULTIPLIERS", 32f, Pal.Gold, new Rectangle(20, 16, 740, 44));
            Window.Controls.Add(stats);
            passives = AddLabel("", 12f, Pal.Cream, new Rectangle(20, 414, 740, 44));
            AddCloseButton(new Rectangle(270, 472, 240, 54));
        }

        public void Open(Bitmap snapshot, RunState run)
        {
            stats.Show(run);
            IEnumerable<string> owned = run.Passives.GroupBy(p => p.Name)
                .Select(group => group.Key + (group.Count() > 1 ? $" (X{group.Count()})" : ""));
            passives.Text = run.Passives.Count == 0
                ? "SPECIAL HANDS IN ONE WIN MULTIPLY EACH OTHER"
                : "PASSIVES: " + string.Join(", ", owned);
            ShowWindow(snapshot);
        }
    }

    // one level on the run map
    public class LevelCard : PixelControl
    {
        private Level level;
        private string tag = "";
        private Color color = Pal.PanelBorder;

        public void Show(Level shownLevel, string tagText, Color tagColor)
        {
            level = shownLevel;
            tag = tagText;
            color = tagColor;
            Invalidate();
        }

        protected override void PaintPixel(Graphics g)
        {
            if (level == null) return;
            var outer = new Rectangle(0, 0, Width - 1, Height - 1);
            PixelAssets.FillNotched(g, color, outer);
            PixelAssets.FillNotched(g, Color.FromArgb(255, 30, 26, 44), Rectangle.Inflate(outer, -3, -3));

            var line = new Rectangle(14, 12, Width - 28, 24);
            PixelAssets.DrawText(g, level.Name, PixelAssets.Font(16f), level.IsSpecial ? Pal.Red : Pal.Cream, line, StringAlignment.Near);
            PixelAssets.DrawText(g, tag, PixelAssets.Font(12f), color, line, StringAlignment.Far);
            line.Y += 28;
            PixelAssets.DrawText(g, $"WIN ${level.TargetProfit} IN {level.HandLimit} HANDS", PixelAssets.Font(12f), Pal.Cream, line, StringAlignment.Near);
            line.Y += 22;
            if (!level.IsSpecial)
                PixelAssets.DrawText(g, $"PAYS {level.CoinReward} COINS", PixelAssets.Font(12f), Pal.Gold, line, StringAlignment.Near);
            else
            {
                PixelAssets.DrawText(g, level.EffectLine1, PixelAssets.Font(12f), Pal.Muted, line, StringAlignment.Near);
                line.Y += 20;
                PixelAssets.DrawText(g, level.EffectLine2, PixelAssets.Font(12f), Pal.Muted, line, StringAlignment.Near);
                PixelAssets.DrawText(g, $"PAYS {level.CoinReward} COINS", PixelAssets.Font(12f), Pal.Gold,
                    new Rectangle(14, 40, Width - 28, 24), StringAlignment.Far);
            }
        }
    }

    // overlay with all levels of the run: what is cleared, where you are and what comes next
    public class LevelsScreen : OverlayScreen
    {
        private const int CardHeight = 118;
        private readonly PixelLabel subtitle;
        private readonly List<LevelCard> cards = new List<LevelCard>();

        public LevelsScreen() : base(new Size(1160, 580))
        {
            AddLabel("YOUR RUN", 32f, Pal.Gold, new Rectangle(20, 16, 1120, 44));
            subtitle = AddLabel("", 14f, Pal.Cream, new Rectangle(20, 62, 1120, 24));
            AddCloseButton(new Rectangle(460, 502, 240, 54));
        }

        public void Open(Bitmap snapshot, RunState run)
        {
            BuildCards(run.Stages);
            bool cleared = run.LastReward != null; // in the shop the current level is already done
            Level next = run.NextLevel;
            subtitle.Text = next == null ? "THIS IS THE LAST LEVEL"
                : $"NEXT: {next.Name} - WIN ${next.TargetProfit} IN {next.HandLimit} HANDS";

            List<Level> levels = run.Stages.SelectMany(s => s.Levels).ToList();
            int current = levels.IndexOf(run.CurrentLevel);
            for (int i = 0; i < levels.Count; i++)
            {
                if (i < current || (i == current && cleared)) cards[i].Show(levels[i], "CLEARED", Pal.Green);
                else if (i == current) cards[i].Show(levels[i], "NOW", Pal.Gold);
                else if (i == current + 1) cards[i].Show(levels[i], "NEXT", Pal.Orange);
                else cards[i].Show(levels[i], "", Pal.PanelBorder);
            }
            ShowWindow(snapshot);
        }

        // one row for every stage, the special level is the widest card
        private void BuildCards(IReadOnlyList<Stage> stages)
        {
            if (cards.Count > 0) return;
            for (int row = 0; row < stages.Count; row++)
            {
                int y = 100 + row * (CardHeight + 12);
                AddLabel($"STAGE {stages[row].Number}", 16f, Pal.Gold, new Rectangle(24, y + 24, 120, 28), ContentAlignment.MiddleLeft);
                AddLabel($"WINS X{stages[row].Multiplier:0.##}", 12f, Pal.Muted, new Rectangle(24, y + 54, 120, 24), ContentAlignment.MiddleLeft);
                int x = 150;
                foreach (Level level in stages[row].Levels)
                {
                    var card = new LevelCard { Bounds = new Rectangle(x, y, level.IsSpecial ? 420 : 270, CardHeight) };
                    x += card.Width + 12;
                    cards.Add(card);
                    Window.Controls.Add(card);
                }
            }
        }
    }
}
