using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    public partial class Form1 : Form
    {
        private Table table;
        private int shoeSize = 8;
        private int playerCount = 3;
        private bool isSoloMode;

        private readonly SeatView[] playerSeats;
        private readonly ChipButton[] chipButtons;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            playerSeats = new[] { player1Seat, player2Seat, player3Seat };
            chipButtons = new[] { chip1Btn, chip5Btn, chip25Btn, chip100Btn, chip500Btn };
            ShowMenu();
        }

        // -- menu screens --------------------------------------

        private void ShowMenu()
        {
            gamePanel.Visible = false;
            modeSelectionPanel.Visible = false;
            logoView.Visible = true;
            menuPanel.Visible = true;
            menuPanel.BringToFront();
        }

        private void playBtn_Click(object sender, EventArgs e)
        {
            menuPanel.Visible = false;
            modeSelectionPanel.Visible = true;
            modeSelectionPanel.BringToFront();
        }

        private void dealerModeButton_Click(object sender, EventArgs e) => StartGame(false);
        private void soloModeButton_Click(object sender, EventArgs e) => StartGame(true);
        private void backButton_Click(object sender, EventArgs e) => ShowMenu();
        private void menuBtn_Click(object sender, EventArgs e) => ShowMenu();
        private void quitbtn_Click(object sender, EventArgs e) => Close();
        private void btnHowToPlay_Click(object sender, EventArgs e) => ShowHowToPlay();
        private void howToPlaybtn2_Click(object sender, EventArgs e) => ShowHowToPlay();

        private void ShowHowToPlay()
        {
            using (var infoWindow = new HowToPlayForm())
            {
                infoWindow.ShowDialog(this);
            }
        }

        private void StartGame(bool soloMode)
        {
            isSoloMode = soloMode;
            logoView.Visible = false;
            menuPanel.Visible = false;
            modeSelectionPanel.Visible = false;
            gamePanel.Visible = true;
            gamePanel.BringToFront();

            LayoutForMode();
            StartNewGame();
        }

        // solo mode: one centred seat + chip tray; training mode: up to 3 seats, wide log
        private void LayoutForMode()
        {
            modeLabel.Text = isSoloMode ? "SOLO BLACKJACK" : "DEALER TRAINING";
            player1Seat.Title = isSoloMode ? "YOU" : "PLAYER 1";
            player1Seat.Left = isSoloMode ? 438 : 16;
            playersStepper.Visible = !isSoloMode;
            // close the gap left by the hidden players stepper
            decksStepper.Top = isSoloMode ? 14 : 58;
            NewGameBtn.Top = isSoloMode ? 62 : 106;
            settingsPanel.Height = isSoloMode ? 124 : 168;
            chipTray.Visible = isSoloMode;
            dealerHitBtn.Text = isSoloMode ? "HIT" : "DEALER HIT";
            standBtn.Text = isSoloMode ? "STAND" : "DEALER STAND";
            controlLabel.Text = isSoloMode ? "YOUR MOVE" : "CONTROL PANEL";

            if (isSoloMode)
                logBox.Bounds = new Rectangle(960, 500, 304, 208);
            else
                logBox.Bounds = new Rectangle(548, 500, 716, 208);
        }

        // -- game setup -----------------------------------

        private void StartNewGame()
        {
            // take values from the steppers
            shoeSize = Math.Max(1, decksStepper.Value);
            playerCount = Math.Max(1, playersStepper.Value);

            table = new Table(shoeSize, isSoloMode ? 1 : playerCount, isSoloMode);

            for (int i = 0; i < playerSeats.Length; i++)
                playerSeats[i].Visible = i < table.Players.Count;

            ClearCardDisplay();
            logBox.Clear();
            Log(isSoloMode
                ? $"Solo game started with a {shoeSize}-deck shoe. Pick your chips and press Deal."
                : $"New game - {playerCount} players, {shoeSize}-deck shoe. Press Deal.");
            RefreshTable();
        }

        private void NewGameBtn_Click(object sender, EventArgs e)
        {
            StartNewGame();
            Log("Game restarted.");
        }

        // -- game button handlers ---------------------------------

        private void dealBtn_Click(object sender, EventArgs e)
        {
            // betting and dealing happen with one press
            if (table.State == GameState.Betting)
            {
                table.NextMove("deal");
                Log(isSoloMode ? $"You bet ${table.Players[0].CurrentBet}." : "Bets placed.");
            }

            if (table.State == GameState.Dealing)
                Log(table.NextMove("deal"));

            // in training mode players act automatically right after dealing
            if (table.State == GameState.PlayerTurns && !isSoloMode)
                Log(table.NextMove(""));

            RefreshTable();
        }

        private void dealerHitBtn_Click(object sender, EventArgs e)
        {
            Log(table.NextMove("hit"));

            // if hitting caused a bust, resolve immediately
            if (table.State == GameState.Resolving)
                Log(table.NextMove(""));

            RefreshTable();
        }

        private void standBtn_Click(object sender, EventArgs e)
        {
            Log(table.NextMove("stand"));

            if (table.State == GameState.Resolving)
                Log(table.NextMove(""));

            RefreshTable();
        }

        private void newRoundBtn_Click(object sender, EventArgs e)
        {
            table.NewRound();
            ClearCardDisplay();
            Log("--- New Round ---");

            if (isSoloMode)
            {
                // keep the last bet if it is still affordable
                table.SetSoloBet(table.SoloBet);
                if (table.Players[0].Chips == 0)
                    Log("You are out of chips! Press NEW GAME to start over.");
            }
            RefreshTable();
        }

        // -- chip tray (solo mode betting) --------------------------

        private void chipBtn_Click(object sender, EventArgs e)
        {
            if (!(sender is ChipButton chip) || table == null) return;
            table.SetSoloBet(table.SoloBet + chip.ChipValue);
            RefreshTable();
        }

        private void clearBetBtn_Click(object sender, EventArgs e)
        {
            if (table == null) return;
            table.SetSoloBet(0);
            RefreshTable();
        }

        // -- steppers (applied on New Game, like before) -----------------

        private void decksStepper_ValueChanged(object sender, EventArgs e)
        {
            if (table != null) Log($"Shoe size set to {decksStepper.Value}. Press NEW GAME to apply.");
        }

        private void playersStepper_ValueChanged(object sender, EventArgs e)
        {
            if (table != null) Log($"Players set to {playersStepper.Value}. Press NEW GAME to apply.");
        }

        // -- drawing the table -----------------------------------

        private void RefreshTable()
        {
            if (table == null) return;
            GameState state = table.State;

            gameStateLabel.Text = "STATUS: " + StateText(state);
            shoeLabel.Text = $"SHOE: {table.CardsLeft} CARDS";

            // dealer hole card stays face down while the solo player is deciding
            bool hideHoleCard = isSoloMode && state == GameState.PlayerTurns;
            Hand dealerHand = table.Dealer.Hand;
            dealerSeat.SetHand(dealerHand.Cards, hideHoleCard ? 1 : -1,
                hideHoleCard && dealerHand.Cards.Count > 0 ? "?" : ValueText(dealerHand));
            dealerSeat.Active = !isSoloMode && state == GameState.DealerTurn;

            for (int i = 0; i < playerSeats.Length; i++)
            {
                SeatView seat = playerSeats[i];
                if (i >= table.Players.Count) continue;

                Player p = table.Players[i];
                Hand hand = p.Hands[0];
                seat.SetHand(hand.Cards, -1, ValueText(hand));

                bool showPendingBet = isSoloMode && state == GameState.Betting;
                int bet = showPendingBet ? table.SoloBet : p.CurrentBet;
                int bank = showPendingBet ? p.Chips - table.SoloBet : p.Chips;
                seat.SetMoney(bet, bank);
                seat.Active = isSoloMode && state == GameState.PlayerTurns;

                if (state == GameState.Done) ShowResultBadge(seat, p);
                else seat.SetBadge("", Pal.Green);
            }

            UpdateButtons();
        }

        private static void ShowResultBadge(SeatView seat, Player p)
        {
            switch (p.LastResult)
            {
                case RoundResult.Win: seat.SetBadge($"WIN +${p.LastNet}", Pal.Green); break;
                case RoundResult.Push: seat.SetBadge("PUSH", Pal.Blue); break;
                case RoundResult.Lose: seat.SetBadge($"LOSE -${-p.LastNet}", Pal.Red); break;
                case RoundResult.Bust: seat.SetBadge($"BUST -${-p.LastNet}", Pal.Red); break;
                default: seat.SetBadge("", Pal.Green); break;
            }
        }

        private static string ValueText(Hand hand)
        {
            if (hand.Cards.Count == 0) return "";
            if (hand.IsBust) return "BUST";
            return hand.Total.ToString();
        }

        private static string StateText(GameState state)
        {
            switch (state)
            {
                case GameState.Betting: return "BETTING";
                case GameState.Dealing: return "DEALING";
                case GameState.PlayerTurns: return "PLAYER TURN";
                case GameState.DealerTurn: return "DEALER TURN";
                case GameState.Resolving: return "PAYING OUT";
                case GameState.Done: return "ROUND OVER";
            }
            return state.ToString().ToUpper();
        }

        // -- button enable/disable based on GameState -----------------------------------

        private void UpdateButtons()
        {
            GameState state = table.State;
            bool isDealerTurn = state == GameState.DealerTurn;
            bool isSoloPlayerTurn = isSoloMode && state == GameState.PlayerTurns;
            bool isBetting = state == GameState.Betting;
            bool isDone = state == GameState.Done;

            bool canAffordBet = !isSoloMode || (table.SoloBet > 0 && table.Players[0].Chips > 0);
            dealBtn.Enabled = (isBetting && canAffordBet) || state == GameState.Dealing;
            dealerHitBtn.Enabled = isDealerTurn || isSoloPlayerTurn;
            standBtn.Enabled = isDealerTurn || isSoloPlayerTurn;
            newRoundBtn.Enabled = isDone;

            int chips = table.Players.Count > 0 ? table.Players[0].Chips : 0;
            foreach (ChipButton chip in chipButtons)
                chip.Enabled = isSoloMode && isBetting && table.SoloBet + chip.ChipValue <= chips;
            clearBetBtn.Enabled = isSoloMode && isBetting && table.SoloBet > 0;
        }

        // hides all cards and badges between rounds
        private void ClearCardDisplay()
        {
            dealerSeat.ClearHand();
            foreach (SeatView seat in playerSeats)
                seat.ClearHand();
        }

        // -- log -----------------------------------------------

        private void Log(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            logBox.Append(message);
        }
    }
}
