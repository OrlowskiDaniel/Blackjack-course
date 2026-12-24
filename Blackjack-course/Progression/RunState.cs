using System.Collections.Generic;
using System.Linq;

namespace Blackjack_course
{
    public enum LevelOutcome { Playing, Cleared, Failed }

    // keeps track of where the player is in a run: which stage and level,
    // how much money was won in this level and how many hands are left.
    // Chips carry over from level to level. Coins are the shop money, earned by clearing levels.
    public class RunState
    {
        private readonly List<Stage> stages;

        public int StageIndex { get; private set; }
        public int LevelIndex { get; private set; }
        public int Chips { get; private set; }
        public int ChipsAtLevelStart { get; private set; }
        public int HandsPlayed { get; private set; }
        public int Coins { get; private set; }

        // special hand multipliers, kept for the whole run so buffs carry over between levels
        public SpecialHandStats Specials { get; } = new SpecialHandStats();

        // the deck of this run: buying and removing cards changes it for all later levels.
        // The shoe on the table is filled with copies of it.
        public Deck Deck { get; } = new Deck();

        // removing cards in the shop: costs more every time, back to the base price in the next shop
        public const int MinDeckSize = 30;
        public int RemovalsThisShop { get; private set; }
        public int RemoveCost => Shop.RemoveBaseCost + RemovalsThisShop;
        public bool DeckTooSmall => Deck.CardsLeft <= MinDeckSize;
        public bool CanRemoveCard => Coins >= RemoveCost && !DeckTooSmall;

        // bought items waiting to be used, kept between levels
        public const int ItemSlots = 3;
        private readonly List<Item> items = new List<Item>();
        public IReadOnlyList<Item> Items => items;
        public bool ItemSlotsFull => items.Count >= ItemSlots;

        // set when the current level is cleared: what it paid and what the shop sells after it
        public LevelReward LastReward { get; private set; }
        public List<ShopOffer> ShopOffers { get; private set; } = new List<ShopOffer>();
        public int RerollsThisShop { get; private set; }
        public int RerollCost => Shop.RerollBaseCost + RerollsThisShop;
        public bool CanReroll => Coins >= RerollCost;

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
        // and the coins special cards earned in it
        public LevelOutcome RecordHand(int chipsNow, int coinsEarned = 0)
        {
            Chips = chipsNow;
            Coins += coinsEarned;
            HandsPlayed++;
            if (LevelProfit >= CurrentLevel.TargetProfit) return LevelOutcome.Cleared;
            if (Chips <= 0 || HandsLeft <= 0) return LevelOutcome.Failed;
            return LevelOutcome.Playing;
        }

        // pays the coins for the cleared level and stocks the shop. Only pays once per level.
        public LevelReward ClaimLevelReward()
        {
            if (LastReward != null) return LastReward;
            LastReward = Rewards.ForClearedLevel(CurrentLevel, LevelProfit);
            Coins += LastReward.Total;
            ShopOffers = Shop.RollOffers(CurrentStage);
            RerollsThisShop = 0;
            RemovalsThisShop = 0;
            return LastReward;
        }

        public IEnumerable<ShopOffer> OffersIn(ShopSection section) => ShopOffers.Where(o => o.Section == section);

        // pays for a reroll and replaces the rerollable shelf (the other shelves stay)
        public bool Reroll()
        {
            if (!CanReroll) return false;
            Coins -= RerollCost;
            RerollsThisShop++;
            ShopOffers.RemoveAll(o => o.Section == ShopSection.Items);
            ShopOffers.AddRange(Shop.RollSection(ShopSection.Items, CurrentStage));
            return true;
        }

        // an item also needs a free slot
        public bool CanBuy(ShopOffer offer) => offer != null && !offer.Sold && offer.Price <= Coins &&
                                               (offer.Item == null || !ItemSlotsFull);

        public bool Buy(ShopOffer offer)
        {
            if (!CanBuy(offer)) return false;
            Coins -= offer.Price;
            offer.Sold = true;
            if (offer.Item != null) items.Add(offer.Item);
            for (int i = 0; i < offer.Copies && offer.Card != null; i++)
                Deck.Add(offer.Card.Copy());
            return true;
        }

        // pays to take one card out of the deck for the rest of the run
        public bool RemoveCard(Card card)
        {
            int cost = RemoveCost;
            if (!CanRemoveCard || !Deck.Remove(card)) return false;
            Coins -= cost;
            RemovalsThisShop++;
            return true;
        }

        // uses the item in this slot on the table and empties the slot.
        // returns the text for the log, empty when it can't be used now
        public string UseItem(int slot, Table table)
        {
            if (slot < 0 || slot >= items.Count || !table.CanUseItem(items[slot])) return "";
            string log = table.UseItem(items[slot]);
            items.RemoveAt(slot);
            return log;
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
            LastReward = null;
            ShopOffers = new List<ShopOffer>();
        }
    }
}
