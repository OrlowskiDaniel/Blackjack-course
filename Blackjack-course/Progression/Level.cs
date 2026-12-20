using System.Drawing;

namespace Blackjack_course
{
    public enum LevelKind { Normal, Special }

    // one level of a stage: win TargetProfit dollars within HandLimit hands
    public class Level
    {
        public string Name { get; set; }
        public LevelKind Kind { get; set; } = LevelKind.Normal;
        public int TargetProfit { get; set; }
        public int HandLimit { get; set; } = 6;
        public TableRules Rules { get; set; } = TableRules.Default;

        // short text shown before a special level starts (two lines fit the message box)
        public string EffectLine1 { get; set; } = "";
        public string EffectLine2 { get; set; } = "";

        // look of the table: an image in Resources/backgrounds (optional)
        // and a colour laid over the felt, used when the image is missing
        public string BackgroundFile { get; set; }
        public Color Tint { get; set; } = Color.Transparent;

        public bool IsSpecial => Kind == LevelKind.Special;
    }
}
