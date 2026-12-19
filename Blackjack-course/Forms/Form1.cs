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

        // things that happen on their own after a short wait (shown in the countdown bar)
        private enum AutoStep { None, NextRound, GameOver }
        private const int TickMs = 50;
        private const int NextRoundDelayMs = 1800;
        private const int GameOverDelayMs = 1600;
        private readonly Timer flowTimer = new Timer { Interval = TickMs };
        private AutoStep autoStep = AutoStep.None;
        private int autoLeftMs, autoTotalMs;

        // solo: result of the previous hand, shown in the bar while betting on the next one
        private string lastHandText;
        private bool payoutAnimated; // money effect already played for this round
        private Color lastHandColor;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            playerSeats = new[] { player1Seat, player2Seat, player3Seat };
            chipButtons = new[] { chip1Btn, chip5Btn, chip25Btn, chip100Btn, chip500Btn };

            flowTimer.Tick += flowTimer_Tick;
            flowTimer.Start();

            pauseMenu.ResumeRequested += (s, e) => pauseMenu.Close();
            pauseMenu.RulesRequested += (s, e) => ShowHowToPlay();
            pauseMenu.NewGameRequested += (s, e) =>
            {
                pauseMenu.Close();
                StartNewGame();
            };
            pauseMenu.MainMenuRequested += (s, e) => ShowMenu();
            pauseMenu.QuitRequested += (s, e) => Close();

            ShowMenu();
        }

        // -- menu screens --------------------------------------

        private void ShowMenu()
        {
            CancelAuto();
            pauseMenu.Close();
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
        private void quitbtn_Click(object sender, EventArgs e) => Close();
        private void btnHowToPlay_Click(object sender, EventArgs e) => ShowHowToPlay();
        private void pauseBtn_Click(object sender, EventArgs e) => OpenPauseMenu();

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
            chipTray.Visible = isSoloMode;
            controlLabel.Text = isSoloMode ? "YOUR MOVE" : "DEALER CONTROLS";

            // solo: dealing is automatic, so only two big HIT / STAND buttons
            dealBtn.Visible = !isSoloMode;
            if (isSoloMode)
            {
                dealerHitBtn.SetBounds(16, 46, 236, 92);
                standBtn.SetBounds(268, 46, 236, 92);
                dealerHitBtn.Text = "HIT";
                standBtn.Text = "STAND";
                dealerHitBtn.FontPixelSize = standBtn.FontPixelSize = 24f;
            }
            else
            {
                dealerHitBtn.SetBounds(182, 46, 156, 92);
                standBtn.SetBounds(348, 46, 156, 92);
                dealerHitBtn.Text = "DEALER HIT";
                standBtn.Text = "DEALER STAND";
                dealerHitBtn.FontPixelSize = standBtn.FontPixelSize = 16f;
            }

            if (isSoloMode)
                logBox.Bounds = new Rectangle(960, 500, 304, 208);
            else
                logBox.Bounds = new Rectangle(548, 500, 716, 208);
        }

        // -- game setup -----------------------------------

        private void StartNewGame()
        {
            // take values from the steppers
            CancelAuto();
            lastHandText = null;
            payoutAnimated = false;
            shoeSize = Math.Max(1, pauseMenu.Decks);
            playerCount = Math.Max(1, pauseMenu.Players);

            table = new Table(shoeSize, isSoloMode ? 1 : playerCount, isSoloMode);

            for (int i = 0; i < playerSeats.Length; i++)
                playerSeats[i].Visible = i < table.Players.Count;

            ClearCardDisplay();
            logBox.Clear();
            Log(isSoloMode
                ? $"Solo game started with a {shoeSize}-deck shoe. Look at your first card, pick your chips and press Place Bet."
                : $"New game - {playerCount} players, {shoeSize}-deck shoe. Press Deal.");
            RefreshTable();
        }

        // -- game button handlers ---------------------------------

        private void dealBtn_Click(object sender, EventArgs e) => Deal();
        private void placeBetBtn_Click(object sender, EventArgs e) => Deal();

        private void dealerHitBtn_Click(object sender, EventArgs e)
        {
            if (!dealerHitBtn.Enabled) return;
            Log(table.NextMove("hit"));
            AfterMove();
        }

        private void standBtn_Click(object sender, EventArgs e)
        {
            if (!standBtn.Enabled) return;
            Log(table.NextMove("stand"));
            AfterMove();
        }

        // betting and dealing happen in one step (solo: placing the bet deals the second cards)
        private void Deal()
        {
            if (table == null) return;
            CancelAuto();

            // training: the results stay on the table until the dealer deals again
            if (table.State == GameState.Done && !isSoloMode)
                BeginNextRound();

            if (table.State == GameState.Betting)
            {
                if (isSoloMode && (table.SoloBet <= 0 || table.SoloBet > table.Players[0].Chips)) return;
                string betLog = table.NextMove("deal");
                Log(isSoloMode ? betLog : "Bets placed.");
            }

            // second cards go out as soon as the bet is placed
            if (table.State == GameState.Dealing)
                Log(table.NextMove("deal"));

            // in training mode players act automatically right after dealing
            if (table.State == GameState.PlayerTurns && !isSoloMode)
                Log(table.NextMove(""));

            AfterMove();
        }

        // pays out when the round is decided, then queues the next round
        private void AfterMove()
        {
            for (int guard = 0; table.State == GameState.Resolving && guard < 5; guard++)
                Log(table.NextMove(""));

            // money win/lose animation, started once when the round is paid out
            if (table.State == GameState.Done && !payoutAnimated)
            {
                payoutAnimated = true;
                for (int i = 0; i < table.Players.Count && i < playerSeats.Length; i++)
                    playerSeats[i].PlayMoneyEffect(table.Players[i].LastNet, table.Players[i].Chips);
            }

            RefreshTable();

            if (table.State == GameState.Done)
            {
                if (isSoloMode && table.Players[0].Chips <= 0)
                    Schedule(AutoStep.GameOver, GameOverDelayMs);
                else
                {
                    if (isSoloMode) RememberLastHand(table.Players[0]);
                    // short pause so the dealer's hand and the result can be seen
                    Schedule(AutoStep.NextRound, NextRoundDelayMs);
                }
            }
        }

        private void BeginNextRound()
        {
            table.NewRound();
            payoutAnimated = false;
            ClearCardDisplay();
            Log("--- New Round ---");

            if (isSoloMode)
            {
                // keep the last bet if it is still affordable
                table.SetSoloBet(table.SoloBet);
                Log($"Your first card: {table.Players[0].Hands[0].Total}. Dealer shows {table.Dealer.Hand.Total}. Place your bet.");
            }
            RefreshTable();
        }

        private void RememberLastHand(Player p)
        {
            switch (p.LastResult)
            {
                case RoundResult.Win: lastHandText = $"WON ${p.LastNet}"; lastHandColor = Pal.Green; break;
                case RoundResult.Push: lastHandText = "PUSH, BET RETURNED"; lastHandColor = Pal.Blue; break;
                case RoundResult.Lose: lastHandText = $"LOST ${-p.LastNet}"; lastHandColor = Pal.Red; break;
                case RoundResult.Bust: lastHandText = $"BUST, LOST ${-p.LastNet}"; lastHandColor = Pal.Red; break;
                default: lastHandText = null; break;
            }
        }

        private void ShowGameOver()
        {
            pauseMenu.OpenMessage(TableSnapshot(), "OUT OF CHIPS",
                "YOU LOST ALL YOUR CHIPS.", "START A NEW RUN?",
                "NEW GAME", "MAIN MENU",
                () => { pauseMenu.Close(); StartNewGame(); },
                ShowMenu);
        }

        // -- automatic steps (countdown bar) ------------------------

        private void Schedule(AutoStep step, int delayMs)
        {
            autoStep = step;
            autoLeftMs = autoTotalMs = delayMs;
            UpdateMeter();
        }

        private void CancelAuto()
        {
            autoStep = AutoStep.None;
            UpdateMeter();
        }

        private void flowTimer_Tick(object sender, EventArgs e)
        {
            // the countdown waits while the menu is open
            if (autoStep == AutoStep.None || !gamePanel.Visible || pauseMenu.IsOpen) return;
            autoLeftMs -= TickMs;
            if (autoLeftMs <= 0) RunAutoStep();
            else UpdateMeter();
        }

        private void RunAutoStep()
        {
            AutoStep step = autoStep;
            autoStep = AutoStep.None;
            switch (step)
            {
                case AutoStep.NextRound: BeginNextRound(); break;
                case AutoStep.GameOver: ShowGameOver(); break;
            }
            UpdateMeter();
        }

        // clicking the bar (or SPACE) skips the wait
        private void roundMeter_Click(object sender, EventArgs e)
        {
            if (autoStep == AutoStep.NextRound) RunAutoStep();
        }

        private void UpdateMeter()
        {
            if (table == null) return;
            bool skippable = autoStep == AutoStep.NextRound;
            if (autoStep == AutoStep.NextRound)
            {
                int seconds = (autoLeftMs + 999) / 1000;
                float done = autoTotalMs > 0 ? 1f - (float)autoLeftMs / autoTotalMs : 0f;
                SetMeter($"NEXT ROUND IN {seconds}", done, Pal.Green);
            }
            else if (autoStep == AutoStep.GameOver)
                SetMeter("ROUND OVER", 1f, Pal.Red);
            else if (isSoloMode && table.State == GameState.Betting && lastHandText != null)
                SetMeter("LAST HAND: " + lastHandText, 1f, lastHandColor);
            else
                SetMeter(IdleMeterText(), 0f, Pal.Gold);
            roundMeter.Hint = skippable ? "SPACE" : "";
            roundMeter.Cursor = skippable ? Cursors.Hand : Cursors.Default;
        }

        private void SetMeter(string text, float progress, Color color)
        {
            roundMeter.Text = text;
            roundMeter.Progress = progress;
            roundMeter.BarColor = color;
        }

        private string IdleMeterText()
        {
            switch (table.State)
            {
                case GameState.Betting:
                    if (!isSoloMode) return "PRESS DEAL TO START THE ROUND";
                    return table.SoloBet > 0 ? "PRESS PLACE BET WHEN YOU ARE READY" : "PICK CHIPS TO PLACE A BET";
                case GameState.PlayerTurns:
                    return isSoloMode ? "HIT OR STAND?" : "PLAYERS ARE THINKING...";
                case GameState.DealerTurn:
                    return isSoloMode ? "DEALER IS PLAYING..." : "YOUR CALL: HIT OR STAND";
                case GameState.Done:
                    return isSoloMode ? "" : "PRESS DEAL FOR THE NEXT ROUND";
                default:
                    return "";
            }
        }

        // -- pause menu ------------------------------------------

        private void OpenPauseMenu()
        {
            if (!gamePanel.Visible || pauseMenu.IsOpen) return;
            pauseMenu.Open(TableSnapshot(), !isSoloMode);
        }

        // picture of the table to show (dimmed) behind the menu
        private Bitmap TableSnapshot()
        {
            var bmp = new Bitmap(tableBg.Width, tableBg.Height);
            try
            {
                // copy exactly what is on screen (DrawToBitmap mixes up transparent controls)
                using (var g = Graphics.FromImage(bmp))
                    g.CopyFromScreen(tableBg.PointToScreen(Point.Empty), Point.Empty, bmp.Size);
            }
            catch (Exception)
            {
                tableBg.DrawToBitmap(bmp, new Rectangle(Point.Empty, bmp.Size));
            }
            return bmp;
        }

        // keyboard: ESC menu, H hit, S stand, SPACE/ENTER deal or skip the countdown
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (pauseMenu.IsOpen)
            {
                if (keyData == Keys.Escape) { pauseMenu.Back(); return true; }
                if (keyData == Keys.Enter) { pauseMenu.Accept(); return true; }
            }
            else if (gamePanel.Visible && table != null)
            {
                switch (keyData)
                {
                    case Keys.Escape:
                        OpenPauseMenu();
                        return true;
                    case Keys.H:
                        dealerHitBtn_Click(this, EventArgs.Empty);
                        return true;
                    case Keys.S:
                        standBtn_Click(this, EventArgs.Empty);
                        return true;
                    case Keys.Space:
                    case Keys.Enter:
                        if (autoStep == AutoStep.NextRound) RunAutoStep();
                        else if (!isSoloMode && dealBtn.Enabled) Deal();
                        else if (isSoloMode && placeBetBtn.Enabled) Deal();
                        return true;
                }
            }
            else if (modeSelectionPanel.Visible && keyData == Keys.Escape)
            {
                ShowMenu();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // -- chip tray (solo mode betting) --------------------------

        private void chipBtn_Click(object sender, EventArgs e)
        {
            if (!(sender is ChipButton chip) || table == null) return;
            if (table.State != GameState.Betting) return;
            table.SetSoloBet(table.SoloBet + chip.ChipValue);
            RefreshTable();
        }

        private void clearBetBtn_Click(object sender, EventArgs e)
        {
            if (table == null || table.State != GameState.Betting) return;
            table.SetSoloBet(0);
            RefreshTable();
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
            // last round's hands stay in the model until the next deal, so keep the felt empty while betting
            // (solo deals the first cards before betting, so those stay visible)
            bool emptyTable = state == GameState.Betting && !isSoloMode;
            Hand dealerHand = table.Dealer.Hand;
            if (emptyTable) dealerSeat.SetHand(NoCards, -1, "");
            else dealerSeat.SetHand(dealerHand.Cards, hideHoleCard ? 1 : -1,
                hideHoleCard && dealerHand.Cards.Count > 0 ? "?" : ValueText(dealerHand));
            dealerSeat.Active = !isSoloMode && state == GameState.DealerTurn;

            for (int i = 0; i < playerSeats.Length; i++)
            {
                SeatView seat = playerSeats[i];
                if (i >= table.Players.Count) continue;

                Player p = table.Players[i];
                Hand hand = p.Hands[0];
                if (emptyTable) seat.SetHand(NoCards, -1, "");
                else seat.SetHand(hand.Cards, -1, ValueText(hand));

                bool showPendingBet = isSoloMode && state == GameState.Betting;
                int bet = showPendingBet ? table.SoloBet : p.CurrentBet;
                int bank = showPendingBet ? p.Chips - table.SoloBet : p.Chips;
                seat.SetMoney(bet, bank);
                seat.Active = isSoloMode && state == GameState.PlayerTurns;

                if (state == GameState.Done) ShowResultBadge(seat, p);
                else seat.SetBadge("", Pal.Green);
            }

            UpdateButtons();
            UpdateMeter();
        }

        private static readonly Card[] NoCards = new Card[0];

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

            bool canAffordBet = !isSoloMode || (table.SoloBet > 0 && table.Players[0].Chips > 0);
            dealBtn.Enabled = (isBetting && canAffordBet) || state == GameState.Dealing ||
                              (!isSoloMode && state == GameState.Done);
            dealerHitBtn.Enabled = isDealerTurn || isSoloPlayerTurn;
            standBtn.Enabled = isDealerTurn || isSoloPlayerTurn;

            int chips = table.Players.Count > 0 ? table.Players[0].Chips : 0;
            foreach (ChipButton chip in chipButtons)
                chip.Enabled = isSoloMode && isBetting && table.SoloBet + chip.ChipValue <= chips;
            clearBetBtn.Enabled = isSoloMode && isBetting && table.SoloBet > 0;
            placeBetBtn.Enabled = isSoloMode && isBetting && canAffordBet && table.SoloBet <= chips;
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
