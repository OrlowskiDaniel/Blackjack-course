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

        // active skills: usable every round, ready again when the next round starts
        public const int MaxSkills = 3;
        private readonly List<SkillSlot> skills = new List<SkillSlot>();
        public IReadOnlyList<SkillSlot> Skills => skills;
        public bool SkillSlotsFull => skills.Count >= MaxSkills;

        // passive skills: always on
        private readonly List<PassiveSkill> passives = new List<PassiveSkill>();
        public IReadOnlyList<PassiveSkill> Passives => passives;
        private int SkillUsesPerRound => 1 + passives.Sum(p => p.ExtraSkillUses);

        // set when the current level is cleared: what it paid and what the shop sells after it
        public LevelReward LastReward { get; private set; }
        public List<ShopOffer> ShopOffers { get; private set; } = new List<ShopOffer>();
        public int RerollsThisShop { get; private set; }
        private int FreeRerolls => passives.Sum(p => p.FreeRerolls);
        public int RerollCost => RerollsThisShop < FreeRerolls ? 0 : Shop.RerollBaseCost + RerollsThisShop - FreeRerolls;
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
            ShopOffers = Shop.RollOffers(this);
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
            ShopOffers.AddRange(Shop.RollSection(ShopSection.Items, this));
            return true;
        }

        // items and active skills also need a free slot
        public bool CanBuy(ShopOffer offer) => offer != null && !offer.Sold && offer.Price <= Coins &&
                                               !SlotsFullFor(offer);

        public bool SlotsFullFor(ShopOffer offer) => offer != null &&
            ((offer.Item != null && ItemSlotsFull) || (offer.Skill is ActiveSkill && SkillSlotsFull));

        public bool Buy(ShopOffer offer)
        {
            if (!CanBuy(offer)) return false;
            Coins -= offer.Price;
            offer.Sold = true;
            if (offer.Item != null) items.Add(offer.Item);
            if (offer.Skill != null) AddSkill(offer.Skill);
            for (int i = 0; i < offer.Copies && offer.Card != null; i++)
                Deck.Add(offer.Card.Copy());
            return true;
        }

        private void AddSkill(Skill skill)
        {
            if (skill is ActiveSkill active) skills.Add(new SkillSlot(active, SkillUsesPerRound));
            if (skill is PassiveSkill passive)
            {
                passives.Add(passive);
                Specials.AddWinBonus(passive.WinBonus);
                if (passive.BuffedHand.HasValue) Specials[passive.BuffedHand.Value].AddBonus(passive.HandBonus);
            }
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

        // uses the active skill in this slot, it stays in the slot.
        // returns the text for the log, empty when it can't be used now
        public string UseSkill(int slot, Table table)
        {
            return slot < 0 || slot >= skills.Count ? "" : skills[slot].Use(table);
        }

        // every active skill is ready again. Called at the start of each round
        public void RechargeSkills()
        {
            foreach (SkillSlot slot in skills) slot.Recharge(SkillUsesPerRound);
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
            RechargeSkills();
            LastReward = null;
            ShopOffers = new List<ShopOffer>();
        }
    }
}
