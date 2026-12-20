using System.Collections.Generic;

namespace Blackjack_course
{
    // a group of levels: some normal ones and one special level at the end.
    // Every stage pays more per win (Multiplier) but asks for a lot more money.
    public class Stage
    {
        public int Number { get; set; }
        public float Multiplier { get; set; } = 1f;
        public List<Level> Levels { get; } = new List<Level>();
    }
}
