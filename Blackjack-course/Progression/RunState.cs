using System.Collections.Generic;

namespace Blackjack_course
{
    public enum LevelOutcome { Playing, Cleared, Failed }

    // keeps track of where the player is in a run: which stage and level,
    // how much money was won in this level and how many hands are left.
    // Chips carry over from level to level.
    public class RunState
    {
        private readonly List<Stage> stages;

        public int StageIndex { get; private set; }
        public int LevelIndex { get; private set; }
        public int Chips { get; private set; }
        public int ChipsAtLevelStart { get; private set; }
        public int HandsPlayed { get; private set; }

        public Stage CurrentStage => stages[StageIndex];
        public Level CurrentLevel => CurrentStage.Levels[LevelIndex];
        public int StageCount => stages.Count;

        public int LevelProfit => Chips - ChipsAtLevelStart;
        public int HandsLeft => CurrentLevel.HandLimit - HandsPlayed;
        public bool IsLastLevel => StageIndex == stages.Count - 1 && LevelIndex == CurrentStage.Levels.Count - 1;

        public RunState()
        {
            stages = StageCatalog.Build();
            Chips = StageCatalog.StartingChips;
            StartLevel();
        }

        // called after every finished hand with the player's chip count
        public LevelOutcome RecordHand(int chipsNow)
        {
            Chips = chipsNow;
            HandsPlayed++;
            if (LevelProfit >= CurrentLevel.TargetProfit) return LevelOutcome.Cleared;
            if (Chips <= 0 || HandsLeft <= 0) return LevelOutcome.Failed;
            return LevelOutcome.Playing;
        }

        // moves to the next level (and the next stage after a special level).
        // returns false when there is nothing left: the run is won.
        public bool AdvanceLevel()
        {
            if (IsLastLevel) return false;
            LevelIndex++;
            if (LevelIndex >= CurrentStage.Levels.Count)
            {
                LevelIndex = 0;
                StageIndex++;
            }
            StartLevel();
            return true;
        }

        private void StartLevel()
        {
            ChipsAtLevelStart = Chips;
            HandsPlayed = 0;
        }
    }
}
