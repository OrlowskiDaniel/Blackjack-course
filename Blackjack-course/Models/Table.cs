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
        public int FullShoeCount => shoe.NumDecks * 52;
        public List<Card> RemainingCards => shoe.RemainingCards;
        public TableRules Rules { get; private set; }

        // multipliers for special hands, null = the mode plays without them
        public SpecialHandStats Specials { get; private set; }

        private int DefaultBet = 50;

        // bet the user builds with the chip buttons in solo mode
        public int SoloBet { get; private set; } = 50;

        public void SetSoloBet(int amount)
        {
            if (State != GameState.Betting) return;
            int max = players.Count > 0 ? players[0].Chips : 0;
            SoloBet = Math.Max(0, Math.Min(amount, max));
        }

        public Table(int shoeSize, int amountOfPlayers, bool isSoloMode = false,
            TableRules rules = null, int startingChips = 500, SpecialHandStats specials = null)
        {
            IsSoloMode = isSoloMode;
            Rules = rules ?? TableRules.Default;
            Specials = specials;
            if (IsSoloMode) amountOfPlayers = 1;
            shoe = new Shoe(shoeSize);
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
            foreach (Player p in players)
            {
                p.Reset();
                p.Hands[0].Hit(dealer.Deal(shoe));
            }
            dealer.Reset();
            dealer.Hand.Hit(dealer.Deal(shoe));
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
                return $"You bet ${players[0].CurrentBet}.";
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

                if (dealer.Hand.Cards.Count < 2) dealer.Hand.Hit(dealer.Deal(shoe));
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

        private string PlaySoloTurn(string input)
        {
            Hand hand = players[0].Hands[0];
            if (input == "hit")
            {
                Card card = dealer.Deal(shoe);
                hand.Hit(card);
                if (hand.IsBust)
                {
                    State = GameState.Resolving;
                    return $"You bust at {hand.Total}!\n{Resolve()}";
                }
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

        // -- items: change the value of the player's last card -------------

        public int TotalWithItem(Item item) => players[0].Hands[0].TotalWith(item.CardBonus);

        // only during your own turn, and never when it would bust you
        public bool CanUseItem(Item item) =>
            IsSoloMode && State == GameState.PlayerTurns && TotalWithItem(item) <= 21;

        // returns the text for the log
        public string UseItem(Item item)
        {
            if (!CanUseItem(item)) return "";
            Hand hand = players[0].Hands[0];
            Card card = hand.Cards.Last();
            card.AddBonus(item.CardBonus);
            return $"{item.Name}: {card} is now {item.Symbol}. You have {hand.Total}.";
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

                if (h.IsBust)
                {
                    p.ResolveBet(0);   // player bust = automatic loss
                    p.LastResult = RoundResult.Bust;
                    log += $"Player bust ({playerTotal}), loses. Chips: {p.Chips}\n";
                }
                else if (dealerBust || playerTotal > dealerTotal)
                {
                    // win: stake back + profit, profit scaled by the stage multiplier and special hands
                    if (Specials != null) p.LastSpecials = Specials.ForWin(h);
                    p.ResolveBet(1f + Rules.WinMultiplier * SpecialHandStats.Combine(p.LastSpecials));
                    p.LastResult = RoundResult.Win;
                    foreach (SpecialHandStat s in p.LastSpecials)
                        log += $"{s.Name}! Win x{s.Multiplier:0.##}.\n";
                    log += $"Player wins ({playerTotal} vs {dealerTotal}). Chips: {p.Chips}\n";
                }
                else if (playerTotal == dealerTotal && Rules.PushLoses)
                {
                    p.ResolveBet(0);   // special rule: a tie goes to the house
                    p.LastResult = RoundResult.Lose;
                    log += $"Tie ({playerTotal}) counts as a loss. Chips: {p.Chips}\n";
                }
                else if (playerTotal == dealerTotal)
                {
                    // push: get exact bet back, no profit (unless the push multiplier is buffed)
                    if (Specials != null) p.LastSpecials.Add(Specials[SpecialHand.Push]);
                    p.ResolveBet(SpecialHandStats.Combine(p.LastSpecials));
                    p.LastResult = RoundResult.Push;
                    log += $"Push ({playerTotal}). Chips: {p.Chips}\n";
                }
                else
                {
                    p.ResolveBet(0);   // dealer wins: player loses their bet
                    p.LastResult = RoundResult.Lose;
                    log += $"Player loses ({playerTotal} vs {dealerTotal}). Chips: {p.Chips}\n";
                }
            }

            State = GameState.Done;
            return log.TrimEnd(); // removes whitespace
        }

        public void NewRound()
        {
            // reshuffle when the shoe runs low
            if (shoe.CardsLeft < 52)
            {
                shoe = new Shoe(shoe.NumDecks);
                shoe.Shuffle();
            }
            State = GameState.Betting;
            if (IsSoloMode) DealFirstCards();
        }
    }
}
