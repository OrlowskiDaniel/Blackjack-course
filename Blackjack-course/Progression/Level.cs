using System;
using System.Collections.Generic;
using System.Drawing;

namespace Blackjack_course
{
    public enum LevelKind { Normal, Special }

    // one level of a stage: win TargetProfit dollars within HandLimit hands
    public class Level
    {
        public string Name { get; set; }
        public LevelKind Kind { get; set; } = LevelKind.Normal;
        public long TargetProfit { get; set; }
        public int HandLimit { get; set; } = 6;
        public TableRules Rules { get; set; } = TableRules.Default;

        // shop coins paid for clearing this level (overwin bonus comes on top)
        public int CoinReward { get; set; } = 3;

        // short text shown before a special level starts (two lines fit the message box)
        public string EffectLine1 { get; set; } = "";
        public string EffectLine2 { get; set; } = "";

        // look of the table: an image in Resources/backgrounds (optional)
        // and a colour laid over the felt, used when the image is missing
        public string BackgroundFile { get; set; }
        public Color Tint { get; set; } = Color.Transparent;

        // makes the moving effects on the table, empty for a normal level
        public List<Func<ParticleEffect>> Effects { get; } = new List<Func<ParticleEffect>>();

        public bool IsSpecial => Kind == LevelKind.Special;
    }
}
