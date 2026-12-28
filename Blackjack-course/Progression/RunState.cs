using System;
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
        public long Chips { get; private set; }
        public long ChipsAtLevelStart { get; private set; }
        public int HandsPlayed { get; private set; }
        public int Coins { get; private set; }

        // special hand multipliers, kept for the whole run so buffs carry over between levels
        public SpecialHandStats Specials { get; } = new SpecialHandStats();

        // the deck of this run: buying and removing cards changes it for all later levels.
        // The shoe on the table is filled with copies of it.
        public Deck Deck { get; } = new Deck();

        // how many copies of the deck are in the shoe
        public const int ShoeDecks = 2;

        // removing cards in the shop: costs more every time, back to the base price in the next shop
        public const int MinDeckSize = 30;
        public int RemovalsThisShop { get; private set; }
        public int RemoveCost => Shop.RemoveBaseCost + RemovalsThisShop;
        public bool DeckTooSmall => Deck.CardsLeft <= MinDeckSize;
        public bool CanRemoveCard => Coins >= RemoveCost && !DeckTooSmall;

        // bought items waiting to be used, kept between levels
        public const int ItemSlots = 3;
        private readonly List<ItemSlot> items = new List<ItemSlot>();
        public IReadOnlyList<ItemSlot> Items => items;
        public bool ItemSlotsFull => items.Count >= ItemSlots;

        // special chips for your bets, chips of the same kind share a place in the rack
        public const int ChipSlots = 4;
        private readonly List<ChipStack> chipRack = new List<ChipStack>();
        public IReadOnlyList<ChipStack> ChipRack => chipRack;
        private bool ChipRackFullFor(SpecialChip chip) => chipRack.Count >= ChipSlots && chipRack.All(s => s.Chip != chip);

        // active skills: usable every round, ready again when the next round starts
        public const int MaxSkills = 3;
        private readonly List<SkillSlot> skills = new List<SkillSlot>();
        public IReadOnlyList<SkillSlot> Skills => skills;
        public bool SkillSlotsFull => skills.Count >= MaxSkills;

        // passive skills: always on
        private readonly List<PassiveSkill> passives = new List<PassiveSkill>();
        public IReadOnlyList<PassiveSkill> Passives => passives;
        private int SkillUsesPerRound => 1 + passives.Sum(p => p.ExtraSkillUses);

        // lucky roulette in the shop: costs more every spin, back to the base price in the next shop
        public int Luck { get; private set; }
        public int LuckChance => Math.Min(100, Luck * Roulette.LuckChancePerPoint);
        public int SpinsThisShop { get; private set; }
        public int SpinCost => Roulette.SpinBaseCost + SpinsThisShop;
        public bool CanSpin => Coins >= SpinCost;

        // higher or lower: turns a card of your deck into a special card. A started game stays
        // open when you leave the table, null = none in this shop yet
        public HighLowGame HighLow { get; private set; }
        public int HighLowsThisShop { get; private set; }
        public int HighLowCost => HighLowGame.BaseCost + HighLowsThisShop;
        public bool CanPlayHighLow => Coins >= HighLowCost;

        // dice table: roll for more uses of an item
        public int RollsThisShop { get; private set; }
        public int RollCost => ItemDice.BaseCost + RollsThisShop;
        public bool CanRollFor(int slot) => slot >= 0 && slot < items.Count &&
                                            items[slot].Uses < ItemDice.MaxUses && Coins >= RollCost;

        // set when the current level is cleared: what it paid and what the shop sells after it
        public LevelReward LastReward { get; private set; }
        public List<ShopOffer> ShopOffers { get; private set; } = new List<ShopOffer>();
        public int RerollsThisShop { get; private set; }
        private int FreeRerolls => passives.Sum(p => p.FreeRerolls);
        public int RerollCost => RerollsThisShop < FreeRerolls ? 0 : Shop.RerollBaseCost + RerollsThisShop - FreeRerolls;
        public bool CanReroll => Coins >= RerollCost;

        public Stage CurrentStage => stages[StageIndex];
        public Level CurrentLevel => CurrentStage.Levels[LevelIndex];
        public int StageCount => StageCatalog.BaseStageCount;

        // after the base stages the run can go on: there is always one more stage, much harder than the last
        public bool IsEndless { get; private set; }
        public IReadOnlyList<Stage> Stages => stages;

        // the level after the current one, null when this is the last (never in endless mode)
        public Level NextLevel => stages.SelectMany(s => s.Levels).SkipWhile(l => l != CurrentLevel).Skip(1).FirstOrDefault();

        // the level you play now, or the next one when you are already in the shop
        public Level UpcomingLevel => LastReward != null ? NextLevel ?? CurrentLevel : CurrentLevel;

        public long LevelProfit => Chips - ChipsAtLevelStart;
        public int HandsLeft => CurrentLevel.HandLimit - HandsPlayed;
        public bool IsLastLevel => StageIndex == stages.Count - 1 && LevelIndex == CurrentStage.Levels.Count - 1;

        public RunState()
        {
            stages = StageCatalog.Build();
            Chips = StageCatalog.StartingChips;
            StartLevel();
        }

        // called after every finished hand with the player's chip count
        // and the coins special cards and chips earned in it. A free hand doesn't use up one of the hands
        public LevelOutcome RecordHand(long chipsNow, int coinsEarned = 0, bool freeHand = false)
        {
            Chips = chipsNow;
            Coins += coinsEarned;
            if (!freeHand) HandsPlayed++;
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
            SpinsThisShop = 0;
            RollsThisShop = 0;
            HighLowsThisShop = 0;
            HighLow = null;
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

        // items, chips and active skills also need a free slot
        public bool CanBuy(ShopOffer offer) => offer != null && !offer.Sold && offer.Price <= Coins &&
                                               !SlotsFullFor(offer);

        public bool SlotsFullFor(ShopOffer offer) => offer != null &&
            ((offer.Item != null && ItemSlotsFull) || (offer.Chip != null && ChipRackFullFor(offer.Chip)) ||
             (offer.Skill is ActiveSkill && SkillSlotsFull));

        public bool Buy(ShopOffer offer)
        {
            if (!CanBuy(offer)) return false;
            Coins -= offer.Price;
            offer.Sold = true;
            if (offer.Item != null) items.Add(new ItemSlot(offer.Item));
            if (offer.Chip != null) AddChips(offer.Chip, offer.Copies);
            if (offer.Skill != null) AddSkill(offer.Skill);
            for (int i = 0; i < offer.Copies && offer.Card != null; i++)
                Deck.Add(offer.Card.Copy());
            return true;
        }

        private void AddChips(SpecialChip chip, int amount)
        {
            ChipStack stack = chipRack.FirstOrDefault(s => s.Chip == chip);
            if (stack == null) chipRack.Add(stack = new ChipStack(chip));
            stack.Add(amount);
        }

        // the bet is placed: the special chip on it leaves the rack
        public void SpendChip(SpecialChip chip)
        {
            ChipStack stack = chipRack.FirstOrDefault(s => s.Chip == chip);
            if (stack == null) return;
            stack.TakeOne();
            if (stack.Count == 0) chipRack.Remove(stack);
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

        // pays for a spin and upgrades the stat it lands on, null when you can't afford it
        public RouletteResult SpinRoulette()
        {
            if (!CanSpin) return null;
            Coins -= SpinCost;
            SpinsThisShop++;

            int index = Deck.RandomBelow(Roulette.Pockets.Count);
            int times = Deck.RandomBelow(100) < LuckChance ? 2 : 1; // a lucky spin counts double
            RoulettePocket pocket = Roulette.Pockets[index];
            float amount = pocket.Amount * times;
            var result = new RouletteResult { PocketIndex = index, Times = times, AmountText = $"+X{amount:0.##}" };

            if (pocket.IsLuck)
            {
                Luck += (int)amount;
                result.StatName = Roulette.Luck;
                result.AmountText = $"+{amount * Roulette.LuckChancePerPoint:0}%";
            }
            else if (pocket.Hand.HasValue)
            {
                SpecialHandStat stat = Specials[pocket.Hand.Value];
                stat.AddBonus(amount);
                result.StatName = stat.Name;
            }
            else
            {
                Specials.AddWinBonus(amount);
                result.StatName = Roulette.EveryWin;
            }
            return result;
        }

        // sits down at the table: new cards to choose from, unless a game is still open
        public HighLowGame OpenHighLow()
        {
            bool open = HighLow != null && (HighLow.State == HighLowState.Guessing ||
                (HighLow.State == HighLowState.Choosing && HighLow.Choices.All(Deck.Cards.Contains)));
            if (!open) HighLow = new HighLowGame(Deck);
            return HighLow;
        }

        // pays and puts this card at stake
        public bool StartHighLow(Card card)
        {
            if (HighLow == null || HighLow.State != HighLowState.Choosing || !CanPlayHighLow) return false;
            Coins -= HighLowCost;
            HighLowsThisShop++;
            HighLow.Choose(card);
            return true;
        }

        public void GuessHighLow(bool higher)
        {
            if (HighLow == null || HighLow.State != HighLowState.Guessing) return;
            HighLow.Guess(higher);
            if (HighLow.State == HighLowState.Won) TakeHighLowPrize();
        }

        // stops with the prize you have now, does nothing without a right guess
        public void StopHighLow()
        {
            if (HighLow == null || HighLow.State != HighLowState.Guessing) return;
            HighLow.Stop();
            if (HighLow.State == HighLowState.Won) TakeHighLowPrize();
        }

        // the card at stake is swapped for a special one with the same rank and suit
        private void TakeHighLowPrize()
        {
            Card card = HighLow.Chosen;
            Deck.Remove(card);
            Deck.Add(new Card(card.Rank, card.Suit, card.CardImage, HighLow.Prize));
        }

        // pays for a roll: the item gets more uses or breaks. null when it can't be rolled for
        public DiceResult RollDice(int slot)
        {
            if (!CanRollFor(slot)) return null;
            Coins -= RollCost;
            RollsThisShop++;
            DiceResult result = ItemDice.Roll(items[slot].Item);
            if (result.Breaks) items.RemoveAt(slot);
            else items[slot].AddUses(result.ExtraUses);
            return result;
        }

        // uses the item in this slot on the table, the slot is empty after the last use.
        // returns the text for the log, empty when it can't be used now
        public string UseItem(int slot, Table table)
        {
            if (slot < 0 || slot >= items.Count || !table.CanUseItem(items[slot].Item)) return "";
            string log = table.UseItem(items[slot].Item);
            items[slot].TakeUse();
            if (items[slot].Uses == 0) items.RemoveAt(slot);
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

        // the run goes on after the last base stage
        public void StartEndless()
        {
            if (!IsLastLevel) return;
            IsEndless = true;
            AddEndlessStage();
        }

        private void AddEndlessStage() => stages.Add(StageCatalog.BuildEndless(stages[stages.Count - 1]));

        // moves to the next level (and the next stage after a special level).
        // returns false when there is nothing left: the run is won.
        public bool AdvanceLevel()
        {
            if (IsLastLevel) return false;
            StopHighLow(); // don't lose a prize that was not taken yet
            LevelIndex++;
            if (LevelIndex >= CurrentStage.Levels.Count)
            {
                LevelIndex = 0;
                StageIndex++;
                if (IsEndless) AddEndlessStage(); // so there is always a next level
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
