using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Blackjack_course
{
    public enum GameState
    {
        Betting,
        Dealing,     
        PlayerTurns, 
        DealerTurn,  
        Resolving,   
        Done         
    }

    public class Table
    {
        private Shoe shoe;
        private Dealer dealer;
        private List<Player> players;
        private int activePlayerIndex;

        // get properties so form1 can read the and draw the ui
        public GameState State { get; private set; }
        public Dealer Dealer => dealer;
        public List<Player> Players => players;
        public int ActivePlayerIndex => activePlayerIndex;
        public bool IsSoloMode { get; private set; }
        public int CardsLeft => shoe.CardsLeft;
        public int FullShoeCount => shoe.FullCount;
        public List<Card> RemainingCards => shoe.RemainingCards;
        public TableRules Rules { get; private set; }

        // multipliers for special hands, null = the mode plays without them
        public SpecialHandStats Specials { get; private set; }

        // profit multiplier of a plain win: the stage multiplier plus the bonus from skills
        public float WinMultiplier => Rules.WinMultiplier + (Specials?.WinBonus ?? 0f);

        // solo: a skill turned the dealer's face-down card over for this round
        public bool HoleCardRevealed { get; private set; }

        private int DefaultBet = 50;

        // bet the user builds with the chip buttons in solo mode
        public long SoloBet { get; private set; } = 50;

        // the bets the rules allow with the chips the player has now
        public long MinBet => Math.Max(1, (long)Math.Ceiling((double)players[0].Chips * Rules.MinBetShare));
        public long MaxBet => Rules.MaxBetShare >= 1f ? players[0].Chips
            : Math.Min(players[0].Chips, Math.Max(1, (long)((double)players[0].Chips * Rules.MaxBetShare)));
        public bool CanPlaceBet => SoloBet >= MinBet && SoloBet <= MaxBet;

        public void SetSoloBet(long amount)
        {
            if (State != GameState.Betting) return;
            SoloBet = Math.Max(0, Math.Min(amount, MaxBet));
        }

        // run mode: the special chip on top of the bet of this hand, null = none
        public SpecialChip BetChip { get; private set; }

        // lays the chip on the bet, or takes it off again when it already lies there
        public void ToggleBetChip(SpecialChip chip)
        {
            if (!IsSoloMode || Rules.NoExtras || State != GameState.Betting) return;
            BetChip = BetChip == chip ? null : chip;
        }

        public Table(int shoeSize, int amountOfPlayers, bool isSoloMode = false,
            TableRules rules = null, long startingChips = 500, SpecialHandStats specials = null, Deck deck = null)
        {
            IsSoloMode = isSoloMode;
            Rules = rules ?? TableRules.Default;
            Specials = specials;
            if (IsSoloMode) amountOfPlayers = 1;
            shoe = new Shoe(shoeSize, deck);
            shoe.Shuffle();
            dealer = new Dealer();
            players = new List<Player>();

            for (int i = 0; i < amountOfPlayers; i++)
                players.Add(new Player(startingChips)); // 500$ for each player by default

            State = GameState.Betting;
            if (IsSoloMode) DealFirstCards();
        }

        // solo: everyone gets their first card face up before the bet is placed,
        // the second card is dealt once the bet is placed
        private void DealFirstCards()
        {
            HoleCardRevealed = false;
            foreach (Player p in players)
            {
                p.Reset();
                p.Hands[0].Hit(dealer.Deal(shoe));
            }
            dealer.Reset();
            dealer.Hit(dealer.Deal(shoe));
        }

        // form1 calls this with hit, stand, deal...
        public string NextMove(string input)
        {
            switch (State)
            {
                case GameState.Betting: return StartBetting();
                case GameState.Dealing: return DealInitialCards();
                case GameState.PlayerTurns:
                    if (IsSoloMode) return PlaySoloTurn(input);
                    return RunPlayerTurns();
                case GameState.DealerTurn:
                    if (input == "hit") return DealerHit();
                    if (input == "stand") return DealerStand();
                    return "Dealer turn: press hit or stand btn";
                case GameState.Resolving: return Resolve();
                case GameState.Done: return "Round over, press New Round";
            }
            return "";
        }

        private string StartBetting()
        {
            if (IsSoloMode)
            {
                // first cards are already on the table, only take the bet
                players[0].PlaceBet(SoloBet);
                State = GameState.Dealing;
                return $"You bet {Money.Text(players[0].CurrentBet)}{(BetChip != null ? $" with a {BetChip.Name} chip" : "")}.";
            }

            foreach (Player p in players)
            {
                p.Reset();
                p.PlaceBet(DefaultBet);
            }
            dealer.Reset();
            State = GameState.Dealing;
            return "bets placed, press Deal";
        }

        private string DealInitialCards()
        {
            // two steps: give every player 1 card, then repeat
            // make it how real dealers deal cards
            // (in solo mode the first card is already out, so only the second one is dealt)
            for (int round = 0; round < 2; round++)
            {
                foreach (Player p in players)
                    if (p.Hands[0].Cards.Count < 2) p.Hands[0].Hit(dealer.Deal(shoe));

                if (dealer.Hand.Cards.Count < 2) dealer.Hit(dealer.Deal(shoe));
            }

            activePlayerIndex = 0;
            State = GameState.PlayerTurns;
            return IsSoloMode
                ? $"Second card dealt, you have {players[0].Hands[0].Total}. Choose hit or stand."
                : RunPlayerTurns();
        }

        private string RunPlayerTurns()
        {
            while (activePlayerIndex < players.Count)
            {
                Player p = players[activePlayerIndex];
                Hand h = p.Hands[0];

                if (!p.AllowedPlay || !h.CanPlay)
                {
                    activePlayerIndex++; // skip finished players 
                    continue;
                }

                if (p.ShouldHit())
                {
                    h.Hit(dealer.Deal(shoe));
                    // don't advance index same player might need to hit again
                }
                else
                {
                    h.Stand();
                    activePlayerIndex++;
                }
            }

            State = GameState.DealerTurn;
            return "players done, dealer turn choose hit or stand";
        }

        // a special rule can limit how many cards you take
        public bool CanHit => players[0].Hands[0].Cards.Count - 2 < Rules.MaxHits;

        private string PlaySoloTurn(string input)
        {
            Hand hand = players[0].Hands[0];
            if (input == "hit")
            {
                if (!CanHit) return "You can't take more cards in this level.";
                Card card = dealer.Deal(shoe);
                hand.Hit(card);
                if (hand.IsBust) return BustSolo();
                return $"You hit and now have {hand.Total}. Choose hit or stand.";
            }

            if (input == "stand")
            {
                hand.Stand();
                string result = $"You stand at {hand.Total}.\n" + PlayDealerAndResolve();
                return result;
            }

            return "Your turn: press hit or stand.";
        }

        private string BustSolo()
        {
            State = GameState.Resolving;
            return $"You bust at {players[0].Hands[0].Total}!\n{Resolve()}";
        }

        // -- items: change the value of the player's last card -------------

        public int TotalWithItem(Item item) => players[0].Hands[0].TotalWith(item.CardBonus);

        // only during your own turn, and never when it would bust you
        public bool CanUseItem(Item item) =>
            IsSoloMode && !Rules.NoExtras && State == GameState.PlayerTurns && CanChangeLastCard(item.CardBonus);

        // returns the text for the log
        public string UseItem(Item item)
        {
            if (!CanUseItem(item)) return "";
            return $"{item.Name}: {ChangeLastCard(item.CardBonus)}";
        }

        // -- effects for items and active skills, they return the text for the log --

        public bool CanChangeLastCard(int bonus) => players[0].Hands[0].TotalWith(bonus) <= 21;

        public string ChangeLastCard(int bonus)
        {
            Hand hand = players[0].Hands[0];
            Card card = hand.Cards.Last();
            card.AddBonus(bonus);
            return $"{card} is now {Card.BonusText(card.Bonus)}. You have {hand.Total}.";
        }

        public string RevealHoleCard()
        {
            HoleCardRevealed = true;
            return $"The hidden card is {dealer.Hand.Cards[1]}. Dealer has {dealer.Hand.Total}.";
        }

        // the new card can bust you, just like a hit
        public string RedrawLastCard()
        {
            Hand hand = players[0].Hands[0];
            Card card = dealer.Deal(shoe);
            string log = $"{hand.Cards.Last()} is swapped for {card}.";
            if (!hand.Replace(hand.Cards.Count - 1, card)) return log + "\n" + BustSolo();
            return $"{log} You have {hand.Total}.";
        }

        // swaps the dealer's face-up card
        public string RedrawDealerCard()
        {
            Card card = dealer.Deal(shoe);
            card.GiveToDealer();
            string log = $"Dealer's {dealer.Hand.Cards[0]} is swapped for {card}.";
            dealer.Hand.Replace(0, card);
            return log;
        }

        // two new cards in the place of your whole hand
        public string RedrawHand()
        {
            Hand hand = players[0].Hands[0];
            hand.Reset();
            hand.Hit(dealer.Deal(shoe));
            hand.Hit(dealer.Deal(shoe));
            return $"New hand: {hand.Cards[0]} and {hand.Cards[1]}. You have {hand.Total}.";
        }

        private string PlayDealerAndResolve()
        {
            string log = "Dealer turn:";
            while (dealer.Hand.Total < Rules.DealerStandsOn && !dealer.Hand.IsBust)
            {
                Card card = dealer.Deal(shoe);
                dealer.Hit(card);
                log += $"\nDealer hits and now has {dealer.Hand.Total}.";
            }

            if (dealer.Hand.IsBust)
                log += $"\nDealer busts at {dealer.Hand.Total}.";
            else
                log += $"\nDealer stands at {dealer.Hand.Total}.";

            State = GameState.Resolving;
            return log + "\n" + Resolve();
        }

        private string DealerHit()
        {
            Card card = dealer.Deal(shoe);
            dealer.Hit(card);

            if (dealer.Hand.IsBust)
            {
                State = GameState.Resolving;
                return $"Dealer bust at {dealer.Hand.Total}! Resolving...";
            }
            return $"Dealer hits total: {dealer.Hand.Total}";
        }

        private string DealerStand()
        {
            dealer.Stand();
            State = GameState.Resolving;
            return $"Dealer stands at {dealer.Hand.Total}. Resolving...";
        }

        private string Resolve()
        {
            int dealerTotal = dealer.Hand.Total;
            bool dealerBust = dealer.Hand.IsBust;
            string log = "";

            foreach (Player p in players)
            {
                Hand h = p.Hands[0];
                int playerTotal = h.Total;
                List<Card> effectCards = h.Cards.Where(c => c.ActiveEffect != null).ToList();
                // part of the bet that comes back on a loss (shield cards, insurance chip), 0 without one
                float refund = effectCards.Select(c => c.ActiveEffect.LossRefund).Concat(new[] { BetChip?.LossRefund ?? 0f }).Max();
                float extraLoss = Rules.ExtraLoss + (BetChip?.ExtraLoss ?? 0f);
                float lossMultiplier = refund - extraLoss;
                bool tie = playerTotal == dealerTotal;

                if (h.IsBust)
                {
                    p.ResolveBet(lossMultiplier);   // player bust = automatic loss
                    p.LastResult = RoundResult.Bust;
                    log += $"Player bust ({playerTotal}), loses. Chips: {Money.Text(p.Chips)}\n";
                }
                else if (dealerBust || playerTotal > dealerTotal || (tie && BetChip != null && BetChip.TiesWin))
                {
                    // win: stake back + profit, profit scaled by the stage multiplier, skills, special hands, special cards and the special chip
                    if (Specials != null && !Rules.NoSpecialHands) p.LastSpecials = Specials.ForWin(h);
                    float cardMultiplier = effectCards.Aggregate(1f, (total, c) => total * c.ActiveEffect.WinMultiplier);
                    float chipMultiplier = BetChip?.WinMultiplier ?? 1f;
                    p.ResolveBet(1f + WinMultiplier * SpecialHandStats.Combine(p.LastSpecials) * cardMultiplier * chipMultiplier);
                    p.LastCoins = effectCards.Sum(c => c.ActiveEffect.CoinsOnWin) + (BetChip?.CoinsOnWin ?? 0);
                    p.LastResult = RoundResult.Win;
                    foreach (SpecialHandStat s in p.LastSpecials)
                        log += $"{s.Name}! Win x{s.Multiplier:0.##}.\n";
                    if (cardMultiplier != 1f) log += $"Special cards: win x{cardMultiplier:0.##}.\n";
                    if (chipMultiplier != 1f) log += $"{BetChip.Name} chip: win x{chipMultiplier:0.##}.\n";
                    if (p.LastCoins > 0) log += $"Shop: +{p.LastCoins} coin{(p.LastCoins == 1 ? "" : "s")}.\n";
                    log += $"Player wins ({playerTotal} vs {dealerTotal}). Chips: {Money.Text(p.Chips)}\n";
                }
                else if (tie && Rules.PushLoses)
                {
                    p.ResolveBet(lossMultiplier);   // special rule: a tie goes to the house
                    p.LastResult = RoundResult.Lose;
                    log += $"Tie ({playerTotal}) counts as a loss. Chips: {Money.Text(p.Chips)}\n";
                }
                else if (tie)
                {
                    // push: get exact bet back, no profit (unless the push multiplier is buffed)
                    if (Specials != null && !Rules.NoSpecialHands) p.LastSpecials.Add(Specials[SpecialHand.Push]);
                    p.ResolveBet(SpecialHandStats.Combine(p.LastSpecials));
                    p.LastResult = RoundResult.Push;
                    log += $"Push ({playerTotal}). Chips: {Money.Text(p.Chips)}\n";
                }
                else
                {
                    p.ResolveBet(lossMultiplier);   // dealer wins: player loses their bet
                    p.LastResult = RoundResult.Lose;
                    log += $"Player loses ({playerTotal} vs {dealerTotal}). Chips: {Money.Text(p.Chips)}\n";
                }

                bool lost = p.LastResult == RoundResult.Bust || p.LastResult == RoundResult.Lose;
                if (lost && extraLoss > 0)
                    log += $"Extra loss: you lose {Money.Text(-p.LastNet)}.\n";
                else if (lost && refund > 0)
                    log += $"Protected bet: you only lose {Money.Text(-p.LastNet)}.\n";
            }

            State = GameState.Done;
            return log.TrimEnd(); // removes whitespace
        }

        public void NewRound()
        {
            // reshuffle when the shoe runs low
            if (shoe.CardsLeft < 52)
            {
                shoe = new Shoe(shoe.NumDecks, shoe.Template);
                shoe.Shuffle();
            }
            State = GameState.Betting;
            BetChip = null;
            if (IsSoloMode) DealFirstCards();
        }
    }
}
