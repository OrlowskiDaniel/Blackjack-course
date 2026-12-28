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
                bool loses = stat.Kind == SpecialHand.Push && rules.PushLoses, off = rules.NoSpecialHands;
                rows.Add(new Row
                {
                    Name = stat.Name, Description = stat.Description,
                    Value = loses ? "LOSES" : off ? "OFF" : $"X{stat.Multiplier:0.##}",
                    Color = loses || off ? Pal.Red : stat.Bonus > 0 ? Pal.Green : Pal.Cream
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

    // one level of the stage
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
            PixelAssets.DrawText(g, $"WIN {Money.Text(level.TargetProfit)} IN {level.HandLimit} HANDS", PixelAssets.Font(12f), Pal.Cream, line, StringAlignment.Near);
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

    // overlay with the levels of one stage: what is cleared, where you are and what comes next.
    // In the shop after a special level it already shows the next stage.
    public class LevelsScreen : OverlayScreen
    {
        private const int CardHeight = 118, SideMargin = 30, Gap = 12;
        private readonly PixelLabel title, subtitle;
        private readonly List<LevelCard> cards = new List<LevelCard>();

        public LevelsScreen() : base(new Size(1044, 322))
        {
            title = AddLabel("", 32f, Pal.Gold, new Rectangle(20, 16, 1004, 44));
            subtitle = AddLabel("", 14f, Pal.Cream, new Rectangle(20, 62, 1004, 24));
            AddCloseButton(new Rectangle(402, 244, 240, 54));
        }

        public void Open(Bitmap snapshot, RunState run)
        {
            Stage stage = run.Stages.First(s => s.Levels.Contains(run.UpcomingLevel));
            bool inShop = run.LastReward != null; // the current level is already done
            title.Text = stage.Number > run.StageCount ? $"STAGE {stage.Number} - ENDLESS" : $"STAGE {stage.Number} OF {run.StageCount}";
            subtitle.Text = $"WINS PAY X{stage.Multiplier:0.##} IN THIS STAGE";

            BuildCards(stage);
            int upcoming = stage.Levels.IndexOf(run.UpcomingLevel);
            for (int i = 0; i < cards.Count; i++)
            {
                Level level = stage.Levels[i];
                if (i < upcoming) cards[i].Show(level, "CLEARED", Pal.Green);
                else if (i == upcoming && !inShop) cards[i].Show(level, "NOW", Pal.Gold);
                else if (level == run.NextLevel) cards[i].Show(level, "NEXT", Pal.Orange);
                else cards[i].Show(level, "", Pal.PanelBorder);
            }
            ShowWindow(snapshot);
        }

        // side by side, the special level is the widest card
        private void BuildCards(Stage stage)
        {
            foreach (LevelCard old in cards) old.Dispose(); // also takes it off the window
            cards.Clear();
            int x = SideMargin;
            foreach (Level level in stage.Levels)
            {
                var card = new LevelCard { Bounds = new Rectangle(x, 104, level.IsSpecial ? 420 : 270, CardHeight) };
                x += card.Width + Gap;
                cards.Add(card);
                Window.Controls.Add(card);
            }
        }
    }
}
