using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Blackjack_course
{
    public partial class Form1 : Form
    {
        private Table table;
        private readonly int shoeSize = 8; // solo and training, run mode has its own size (RunState.ShoeDecks)
        private int playerCount = 3;
        private bool isSoloMode;

        // run mode: solo blackjack split into stages and levels (null in the other modes)
        private RunState run;
        private bool IsRunMode => run != null;

        // run mode: shop between levels and the coin counter under the status panel
        private readonly ShopScreen shopScreen = new ShopScreen { Dock = DockStyle.Fill };
        private readonly PixelPanel coinsPanel = new PixelPanel { AccentColor = Pal.Gold, Bounds = new Rectangle(16, 156, 340, 52) };
        private readonly PixelLabel coinsLabel = new PixelLabel
        {
            Bounds = new Rectangle(16, 10, 310, 32), FontPixelSize = 16f, ForeColor = Pal.Gold
        };

        // run mode: progress to the level goal, in the status panel
        private readonly PixelMeter goalMeter = new PixelMeter { Bounds = new Rectangle(16, 48, 308, 36) };

        // run mode: buttons that open the multipliers and the levels of the stage
        private readonly PixelButton multipliersBtn = new PixelButton
        {
            Text = "MULTIPLIERS", Hint = "M", FaceColor = Pal.Purple, FontPixelSize = 18f, Bounds = new Rectangle(16, 218, 340, 62)
        };
        private readonly PixelButton levelsBtn = new PixelButton
        {
            Text = "NEXT LEVEL", Hint = "N", FaceColor = Pal.Blue, FontPixelSize = 18f, Bounds = new Rectangle(16, 288, 340, 62)
        };
        private readonly MultipliersScreen multipliersScreen = new MultipliersScreen();
        private readonly LevelsScreen levelsScreen = new LevelsScreen();
        private readonly GameRoomScreen gameRoomScreen = new GameRoomScreen();
        private readonly RouletteScreen rouletteScreen = new RouletteScreen();
        private readonly HighLowScreen highLowScreen = new HighLowScreen();
        private readonly DiceScreen diceScreen = new DiceScreen();

        // every overlay that can lie over the table or the shop, only one is open at a time
        private readonly OverlayScreen[] overlays;
        private OverlayScreen OpenOverlay => overlays.FirstOrDefault(o => o.IsOpen);

        // run mode: the bought items, between the menu button and the deck
        private readonly ItemSlotsPanel itemsPanel = new ItemSlotsPanel { Location = new Point(920, 92) };

        // run mode: the special chips, between the level button and the chip tray
        private readonly ChipRackPanel chipRackPanel = new ChipRackPanel { Location = new Point(16, 360) };

        // run mode: the active skills, between the player's seat and the window edge
        private readonly SkillSlotsPanel skillsPanel = new SkillSlotsPanel { Location = new Point(1060, 254) };

        // the deck on the table, click it to see which cards are left
        private readonly DeckPile deckPile = new DeckPile();
        private readonly DeckScreen deckScreen = new DeckScreen();

        private readonly SeatView[] playerSeats;
        private readonly ChipButton[] chipButtons;

        // things that happen on their own after a short wait (shown in the countdown bar)
        private enum AutoStep { None, NextRound, GameOver, LevelCleared }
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

            overlays = new OverlayScreen[] { deckScreen, multipliersScreen, levelsScreen, gameRoomScreen, rouletteScreen, highLowScreen, diceScreen };

            gamePanel.IsCovered = () => pauseMenu.IsOpen || shopScreen.IsOpen || OpenOverlay != null;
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

            coinsPanel.Controls.Add(coinsLabel);
            gamePanel.Controls.Add(coinsPanel);
            statusPanel.Controls.Add(goalMeter);
            multipliersBtn.Click += (s, e) => OpenMultipliers();
            levelsBtn.Click += (s, e) => OpenLevels();
            gamePanel.Controls.Add(multipliersBtn);
            gamePanel.Controls.Add(levelsBtn);
            itemsPanel.SlotClicked += (s, slot) => UseItem(slot);
            gamePanel.Controls.Add(itemsPanel);
            chipRackPanel.SlotClicked += (s, slot) => ToggleBetChip(slot);
            gamePanel.Controls.Add(chipRackPanel);
            skillsPanel.SlotClicked += (s, slot) => UseSkill(slot);
            gamePanel.Controls.Add(skillsPanel);
            deckPile.Click += (s, e) => OpenDeckScreen();
            gamePanel.Controls.Add(deckPile);
            tableBg.Controls.AddRange(overlays);
            tableBg.Controls.Add(shopScreen);
            shopScreen.ContinueRequested += (s, e) =>
            {
                shopScreen.Close();
                run.AdvanceLevel();
                StartLevel();
            };
            shopScreen.Purchased += (s, e) => RefreshTable();
            shopScreen.RemoveCardRequested += (s, e) => deckScreen.OpenRemove(TableSnapshot(), run);
            shopScreen.GamesRequested += (s, e) => OpenGameRoom();
            shopScreen.MultipliersRequested += (s, e) => OpenMultipliers();
            shopScreen.LevelsRequested += (s, e) => OpenLevels();
            gameRoomScreen.RouletteRequested += (s, e) => OpenGame(rouletteScreen.Open);
            gameRoomScreen.HighLowRequested += (s, e) => OpenGame(highLowScreen.Open);
            gameRoomScreen.DiceRequested += (s, e) => OpenGame(diceScreen.Open);
            rouletteScreen.Spun += (s, e) => RefreshShopAndTable();
            highLowScreen.Changed += (s, e) => RefreshShopAndTable();
            diceScreen.Rolled += (s, e) => RefreshShopAndTable();
            deckScreen.CardRemoved += (s, e) => RefreshShopAndTable();

            ShowMenu();
        }

        // -- menu screens --------------------------------------

        private void ShowMenu()
        {
            CancelAuto();
            pauseMenu.Close();
            shopScreen.Close();
            run = null;
            ClearTheme();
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

        private void soloModeButton_Click(object sender, EventArgs e) => StartGame(true);
        private void runModeButton_Click(object sender, EventArgs e) => StartGame(true, true);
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

        private void StartGame(bool soloMode, bool runMode = false)
        {
            isSoloMode = soloMode;
            run = runMode ? new RunState() : null;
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
            modeLabel.Text = IsRunMode ? "RUN MODE" : isSoloMode ? "SOLO BLACKJACK" : "DEALER TRAINING";
            player1Seat.Title = isSoloMode ? "YOU" : "PLAYER 1";
            player1Seat.Left = isSoloMode ? 438 : 16;
            chipTray.Visible = isSoloMode;
            coinsPanel.Visible = IsRunMode;
            multipliersBtn.Visible = levelsBtn.Visible = goalMeter.Visible = IsRunMode;
            gameStateLabel.Visible = !IsRunMode; // the goal bar is in its place
            itemsPanel.Visible = IsRunMode;
            skillsPanel.Visible = IsRunMode;
            chipRackPanel.Visible = IsRunMode;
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

            // solo has room for a big deck next to the seat, training keeps it small under the menu button
            deckPile.Bounds = isSoloMode ? new Rectangle(960, 248, 200, 246) : new Rectangle(1096, 92, 168, 152);

            if (IsRunMode) deckPile.Left = 850; // make room for the skills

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
            playerCount = Math.Max(1, pauseMenu.Players);

            if (IsRunMode)
            {
                run = new RunState(); // new game = new run from stage 1
                StartLevel();
                return;
            }
            ClearTheme();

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

        // -- run mode: levels and stages ---------------------------

        // builds a fresh table for the current level, with its rules, chips and background
        private void StartLevel()
        {
            CancelAuto();
            shopScreen.Close();
            lastHandText = null;
            payoutAnimated = false;
            Level level = run.CurrentLevel;

            table = new Table(RunState.ShoeDecks, 1, true, level.Rules, run.Chips, run.Specials, run.Deck);
            table.SetSoloBet(Math.Max(table.MinBet, table.SoloBet * PixelAssets.ChipUnit(run.Chips)));
            for (int i = 0; i < playerSeats.Length; i++)
                playerSeats[i].Visible = i == 0;

            Image background = level.BackgroundFile != null ? PixelAssets.Load(level.BackgroundFile) : null;
            tableBg.SetTheme(background, level.Tint);
            gamePanel.Play(level.Effects.Select(newEffect => newEffect()));

            ClearCardDisplay();
            logBox.Clear();
            Log($"Stage {run.CurrentStage.Number} - {LevelTitle(level)}: win {Money.Text(level.TargetProfit)} in {level.HandLimit} hands." +
                (table.WinMultiplier != 1f ? $" Wins pay x{table.WinMultiplier:0.##}." : ""));
            if (level.IsSpecial) Log($"Special rule: {level.EffectLine1} {level.EffectLine2}");
            RefreshTable();
            ShowLevelIntro();
        }

        // back to the normal table
        private void ClearTheme()
        {
            tableBg.ClearTheme();
            gamePanel.Play(new ParticleEffect[0]);
        }

        private string LevelTitle(Level level) =>
            level.IsSpecial ? level.Name : $"LEVEL {run.LevelIndex + 1}";

        private void ShowLevelIntro()
        {
            Level level = run.CurrentLevel;
            string title = level.IsSpecial ? level.Name : $"STAGE {run.CurrentStage.Number} - LEVEL {run.LevelIndex + 1}";
            string line1 = level.IsSpecial ? level.EffectLine1 : $"WIN {Money.Text(level.TargetProfit)} IN {level.HandLimit} HANDS.";
            string line2 = level.IsSpecial ? level.EffectLine2 : $"WINS PAY X{table.WinMultiplier:0.##} THIS LEVEL.";
            OpenMessageOverTable(title, line1, line2, "START", "MAIN MENU",
                () => pauseMenu.Close(), ShowMenu);
        }

        private void ShowLevelCleared()
        {
            Level level = run.CurrentLevel;
            run.ClaimLevelReward();
            RefreshTable();
            if (run.IsLastLevel)
            {
                // the base run is won: stop here or go on for as long as you can
                OpenMessageOverTable("RUN COMPLETE!", $"YOU BEAT ALL {run.StageCount} STAGES WITH {Money.Text(run.Chips)}.",
                    "GO ON IN ENDLESS MODE? THE GOALS GROW VERY FAST.",
                    "ENDLESS", "MAIN MENU", () => { run.StartEndless(); OpenShop(); }, ShowMenu);
                return;
            }
            OpenShop();
        }

        // after every cleared level: coins for the win, then the shop
        private void OpenShop()
        {
            Level level = run.CurrentLevel;
            string title = level.IsSpecial ? $"STAGE {run.CurrentStage.Number} CLEARED!" : "LEVEL CLEARED!";
            string subtitle = $"YOU WON {Money.Text(run.LevelProfit)} IN {run.HandsPlayed} HANDS (GOAL {Money.Text(level.TargetProfit)}).   CHIPS: {Money.Text(run.Chips)}";
            if (level.IsSpecial) subtitle += "   THE NEXT STAGE PAYS MORE, BUT WANTS MORE.";
            string next = level.IsSpecial ? "NEXT STAGE" : "NEXT LEVEL";
            pauseMenu.Close();
            tableBg.Refresh();
            shopScreen.Open(TableSnapshot(), run, title, subtitle, next);
        }

        // message box over a fresh picture of the table (menu closed first so it is not in the picture)
        private void OpenMessageOverTable(string title, string line1, string line2,
            string yesText, string noText, Action yes, Action no)
        {
            pauseMenu.Close();
            tableBg.Refresh();
            pauseMenu.OpenMessage(TableSnapshot(), title, line1, line2, yesText, noText, yes, no);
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

        // run mode: uses the item in this slot on your last card
        private void UseItem(int slot)
        {
            if (!IsRunMode) return;
            Log(run.UseItem(slot, table));
            RefreshTable();
        }

        // run mode: lays a special chip on the bet, or takes it off again
        private void ToggleBetChip(int slot)
        {
            if (!IsRunMode || slot >= run.ChipRack.Count) return;
            table.ToggleBetChip(run.ChipRack[slot].Chip);
            RefreshTable();
        }

        // run mode: uses the active skill in this slot
        private void UseSkill(int slot)
        {
            if (!IsRunMode) return;
            string log = run.UseSkill(slot, table);
            if (log == "") return; // not ready, or not your turn
            Log(log);
            AfterMove(); // a redrawn card can bust you and end the round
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
                if (isSoloMode && !table.CanPlaceBet) return;
                string betLog = table.NextMove("deal");
                if (table.BetChip != null) run?.SpendChip(table.BetChip);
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
            LevelOutcome outcome = LevelOutcome.Playing;
            if (table.State == GameState.Done && !payoutAnimated)
            {
                payoutAnimated = true;
                gamePanel.Surge(); // the effects of a special level react to the end of the hand
                if (IsRunMode) outcome = run.RecordHand(table.Players[0].Chips, table.Players[0].LastCoins,
                    table.BetChip != null && table.BetChip.FreeHand);
                for (int i = 0; i < table.Players.Count && i < playerSeats.Length; i++)
                    playerSeats[i].PlayMoneyEffect(table.Players[i].LastNet, table.Players[i].Chips);
            }

            RefreshTable();

            if (table.State == GameState.Done)
            {
                if (outcome == LevelOutcome.Cleared)
                    Schedule(AutoStep.LevelCleared, GameOverDelayMs);
                else if (outcome == LevelOutcome.Failed || (isSoloMode && table.Players[0].Chips <= 0))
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
            run?.RechargeSkills();
            payoutAnimated = false;
            ClearCardDisplay();
            Log("--- New Round ---");

            if (isSoloMode)
            {
                // keep the last bet if it is still affordable (and allowed)
                table.SetSoloBet(Math.Max(table.MinBet, table.SoloBet));
                string yours = table.Rules.BlindFirstCard ? "face down" : table.Players[0].Hands[0].Total.ToString();
                string dealers = table.Rules.HideDealerUpCard ? "nothing" : table.Dealer.Hand.Total.ToString();
                Log($"Your first card: {yours}. Dealer shows {dealers}. Place your bet.");
            }
            RefreshTable();
        }

        private void RememberLastHand(Player p)
        {
            switch (p.LastResult)
            {
                case RoundResult.Win: lastHandText = $"{WinName(p, "WON")} +{Money.Text(p.LastNet)}"; lastHandColor = Pal.Green; break;
                case RoundResult.Push: lastHandText = p.LastNet > 0 ? $"PUSH +{Money.Text(p.LastNet)}" : "PUSH, BET RETURNED"; lastHandColor = Pal.Blue; break;
                case RoundResult.Lose: lastHandText = $"LOST {Money.Text(-p.LastNet)}"; lastHandColor = Pal.Red; break;
                case RoundResult.Bust: lastHandText = $"BUST, LOST {Money.Text(-p.LastNet)}"; lastHandColor = Pal.Red; break;
                default: lastHandText = null; break;
            }
        }

        private void ShowGameOver()
        {
            if (IsRunMode)
            {
                Level level = run.CurrentLevel;
                bool broke = run.Chips <= 0;
                OpenMessageOverTable(broke ? "OUT OF CHIPS" : "LEVEL FAILED",
                    broke ? "YOU LOST ALL YOUR CHIPS." : $"YOU NEEDED {Money.Text(level.TargetProfit)}, YOU WON {Money.Text(Math.Max(0, run.LevelProfit))}.",
                    run.IsEndless ? $"YOU REACHED ENDLESS STAGE {run.CurrentStage.Number - run.StageCount}. TRY AGAIN?"
                        : $"RUN ENDED AT STAGE {run.CurrentStage.Number} OF {run.StageCount}. TRY AGAIN?",
                    "NEW RUN", "MAIN MENU",
                    () => { pauseMenu.Close(); StartNewGame(); },
                    ShowMenu);
                return;
            }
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
            // the countdown waits while the menu or an overlay is open
            if (autoStep == AutoStep.None || !gamePanel.Visible || pauseMenu.IsOpen || OpenOverlay != null) return;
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
                case AutoStep.LevelCleared: ShowLevelCleared(); break;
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
            else if (autoStep == AutoStep.LevelCleared)
                SetMeter("LEVEL CLEARED!", 1f, Pal.Gold);
            else if (isSoloMode && table.State == GameState.Betting && lastHandText != null && table.CanPlaceBet)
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
                    if (table.SoloBet > 0 && table.SoloBet < table.MinBet) return $"BET AT LEAST {Money.Text(table.MinBet)}";
                    return table.SoloBet > 0 ? "PRESS PLACE BET WHEN YOU ARE READY" : "PICK CHIPS TO PLACE A BET";
                case GameState.PlayerTurns:
                    return isSoloMode ? table.CanHit ? "HIT OR STAND?" : "NO MORE HITS IN THIS HAND" : "PLAYERS ARE THINKING...";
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

        // -- deck screen -----------------------------------------

        private void OpenDeckScreen()
        {
            if (table == null || !gamePanel.Visible || pauseMenu.IsOpen || shopScreen.IsOpen || OpenOverlay != null) return;
            deckScreen.Open(TableSnapshot(), table.RemainingCards, FaceDownCards());
        }

        // solo: the dealer's second card stays face down while you decide, unless a skill turned it over
        private bool HoleCardHidden => isSoloMode && table.State == GameState.PlayerTurns && !table.HoleCardRevealed;

        // -- multipliers, levels and roulette (run mode) ----------

        private bool CanOpenOverlay => IsRunMode && gamePanel.Visible && !pauseMenu.IsOpen && OpenOverlay == null;

        private void OpenMultipliers()
        {
            if (CanOpenOverlay) multipliersScreen.Open(TableSnapshot(), run);
        }

        private void OpenLevels()
        {
            if (CanOpenOverlay) levelsScreen.Open(TableSnapshot(), run);
        }

        private bool CanOpenGame => CanOpenOverlay && shopScreen.IsOpen && shopScreen.OnShopPage;

        // picture of the shop, also used behind the game that is picked in the game room
        private Bitmap gameRoomSnapshot;

        private void OpenGameRoom()
        {
            if (!CanOpenGame) return;
            gameRoomSnapshot?.Dispose();
            gameRoomSnapshot = TableSnapshot();
            gameRoomScreen.Open(new Bitmap(gameRoomSnapshot), run);
        }

        // from the game room to a game
        private void OpenGame(Action<Bitmap, RunState> open)
        {
            gameRoomScreen.Close();
            open(new Bitmap(gameRoomSnapshot), run);
        }

        private void RefreshShopAndTable()
        {
            shopScreen.RefreshShop();
            RefreshTable();
        }

        // cards on the table that are drawn face down right now (same rules as RefreshTable)
        private List<Card> FaceDownCards()
        {
            var hidden = new List<Card>();
            List<Card> dealerCards = table.Dealer.Hand.Cards;
            bool betting = table.State == GameState.Betting;
            if (HoleCardHidden) hidden.AddRange(dealerCards.Skip(1).Take(1));
            if (betting && table.Rules.HideDealerUpCard) hidden.AddRange(dealerCards.Take(1));
            if (betting && table.Rules.BlindFirstCard) hidden.AddRange(table.Players[0].Hands[0].Cards.Take(1));
            return hidden;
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

        // keyboard: ESC menu, D deck, M multipliers, N next level, H hit, S stand, 1-3 use item, Q/W/E use skill, 4-7 special chip, G game room (shop), SPACE/ENTER deal or skip the countdown
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (pauseMenu.IsOpen)
            {
                if (keyData == Keys.Escape) { pauseMenu.Back(); return true; }
                if (keyData == Keys.Enter) { pauseMenu.Accept(); return true; }
            }
            else if (OpenOverlay != null)
            {
                OverlayScreen overlay = OpenOverlay;
                // the key that opened it also closes it
                bool sameKey = (keyData == Keys.D && overlay == deckScreen) || (keyData == Keys.M && overlay == multipliersScreen) ||
                               (keyData == Keys.N && overlay == levelsScreen) || (keyData == Keys.G && overlay == gameRoomScreen);
                if (keyData == Keys.Escape || sameKey) { overlay.Close(); return true; }
                if (keyData == Keys.Enter || keyData == Keys.Space) { overlay.Accept(); return true; }
                if (overlay.HandleKey(keyData)) return true;
            }
            else if (shopScreen.IsOpen)
            {
                if (keyData == Keys.Enter || keyData == Keys.Space) { shopScreen.Accept(); return true; }
                if (keyData == Keys.Escape) { OpenPauseMenu(); return true; }
                if (keyData == Keys.R) { shopScreen.Reroll(); return true; }
                if (keyData == Keys.X) { shopScreen.RequestRemoveCard(); return true; }
                if (shopScreen.OnShopPage)
                {
                    if (keyData == Keys.M) { OpenMultipliers(); return true; }
                    if (keyData == Keys.N) { OpenLevels(); return true; }
                    if (keyData == Keys.G) { OpenGameRoom(); return true; }
                }
                return base.ProcessCmdKey(ref msg, keyData);
            }
            else if (gamePanel.Visible && table != null)
            {
                switch (keyData)
                {
                    case Keys.Escape:
                        OpenPauseMenu();
                        return true;
                    case Keys.D:
                        OpenDeckScreen();
                        return true;
                    case Keys.M: OpenMultipliers(); return true;
                    case Keys.N: OpenLevels(); return true;
                    case Keys.H:
                        dealerHitBtn_Click(this, EventArgs.Empty);
                        return true;
                    case Keys.S:
                        standBtn_Click(this, EventArgs.Empty);
                        return true;
                    case Keys.D1: case Keys.NumPad1: UseItem(0); return true;
                    case Keys.D2: case Keys.NumPad2: UseItem(1); return true;
                    case Keys.D3: case Keys.NumPad3: UseItem(2); return true;
                    case Keys.Q: UseSkill(0); return true;
                    case Keys.W: UseSkill(1); return true;
                    case Keys.E: UseSkill(2); return true;
                    case Keys.D4: case Keys.NumPad4: ToggleBetChip(0); return true;
                    case Keys.D5: case Keys.NumPad5: ToggleBetChip(1); return true;
                    case Keys.D6: case Keys.NumPad6: ToggleBetChip(2); return true;
                    case Keys.D7: case Keys.NumPad7: ToggleBetChip(3); return true;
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
            table.SetSoloBet(table.SoloBet + chip.Worth);
            RefreshTable();
        }

        private void clearBetBtn_Click(object sender, EventArgs e)
        {
            if (table == null || table.State != GameState.Betting) return;
            table.SetSoloBet(0);
            if (table.BetChip != null) table.ToggleBetChip(table.BetChip); // the special chip comes back too
            RefreshTable();
        }

        // -- drawing the table -----------------------------------

        private void RefreshTable()
        {
            if (table == null) return;
            GameState state = table.State;

            if (IsRunMode)
            {
                // run mode: the status panel shows the level goal instead of the shoe
                Level level = run.CurrentLevel;
                // the bet on the table still counts as yours until the hand is decided
                long profit = table.Players[0].Chips + table.Players[0].CurrentBet - run.ChipsAtLevelStart;
                modeLabel.Text = $"STAGE {run.CurrentStage.Number} - {LevelTitle(level)}";
                modeLabel.ForeColor = level.IsSpecial ? Pal.Red : Pal.Gold;
                goalMeter.Text = $"GOAL: {Money.Text(Math.Max(0, profit))} / {Money.Text(level.TargetProfit)}";
                goalMeter.Progress = (float)profit / level.TargetProfit;
                goalMeter.BarColor = profit >= level.TargetProfit ? Pal.Green : Pal.Orange;
                shoeLabel.Text = $"HANDS LEFT: {run.HandsLeft}   WIN X{table.WinMultiplier:0.##}";
                coinsLabel.Text = $"COINS: {run.Coins}   CLEAR: +{level.CoinReward}";
                itemsPanel.Show(run, table);
                skillsPanel.Show(run, table);
                chipRackPanel.Show(run, table);
            }
            else
            {
                modeLabel.ForeColor = Pal.Gold;
                gameStateLabel.Text = "STATUS: " + StateText(state);
                shoeLabel.Text = $"SHOE: {table.CardsLeft} CARDS";
            }

            deckPile.SetCount(table.CardsLeft, table.FullShoeCount);

            // dealer hole card stays face down while the solo player is deciding
            bool hideHoleCard = HoleCardHidden;
            // special rules: cards that stay face down while you bet
            bool hideDealerFirst = table.Rules.HideDealerUpCard && state == GameState.Betting;
            bool hidePlayerFirst = table.Rules.BlindFirstCard && state == GameState.Betting;
            // last round's hands stay in the model until the next deal, so keep the felt empty while betting
            // (solo deals the first cards before betting, so those stay visible)
            bool emptyTable = state == GameState.Betting && !isSoloMode;
            Hand dealerHand = table.Dealer.Hand;
            if (emptyTable) dealerSeat.SetHand(NoCards, -1, "");
            else if (hideDealerFirst) dealerSeat.SetHand(dealerHand.Cards, 0, dealerHand.Cards.Count > 0 ? "?" : "");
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
                else if (hidePlayerFirst) seat.SetHand(hand.Cards, 0, hand.Cards.Count > 0 ? "?" : "");
                else seat.SetHand(hand.Cards, -1, ValueText(hand));

                bool showPendingBet = isSoloMode && state == GameState.Betting;
                long bet = showPendingBet ? table.SoloBet : p.CurrentBet;
                long bank = showPendingBet ? p.Chips - table.SoloBet : p.Chips;
                seat.SetMoney(bet, bank, state != GameState.Done ? table.BetChip?.Icon : null);
                seat.Active = isSoloMode && state == GameState.PlayerTurns;

                if (state == GameState.Done) ShowResultBadge(seat, p);
                else seat.SetBadge("", Pal.Green);
            }

            UpdateButtons();
            UpdateMeter();
        }

        // name of the best special hand of the last win, or the given text for a plain win
        private static string WinName(Player p, string plain) =>
            p.LastSpecials.Count == 0 ? plain : p.LastSpecials.OrderByDescending(s => s.Multiplier).First().Name;

        private static readonly Card[] NoCards = new Card[0];

        private static void ShowResultBadge(SeatView seat, Player p)
        {
            switch (p.LastResult)
            {
                case RoundResult.Win: seat.SetBadge($"{WinName(p, "WIN")} +{Money.Text(p.LastNet)}", p.LastSpecials.Count > 0 ? Pal.Purple : Pal.Green); break;
                case RoundResult.Push: seat.SetBadge(p.LastNet > 0 ? $"PUSH +{Money.Text(p.LastNet)}" : "PUSH", Pal.Blue); break;
                case RoundResult.Lose: seat.SetBadge($"LOSE -{Money.Text(-p.LastNet)}", Pal.Red); break;
                case RoundResult.Bust: seat.SetBadge($"BUST -{Money.Text(-p.LastNet)}", Pal.Red); break;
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

            bool canAffordBet = !isSoloMode || table.CanPlaceBet;
            dealBtn.Enabled = (isBetting && canAffordBet) || state == GameState.Dealing ||
                              (!isSoloMode && state == GameState.Done);
            dealerHitBtn.Enabled = isDealerTurn || (isSoloPlayerTurn && table.CanHit);
            standBtn.Enabled = isDealerTurn || isSoloPlayerTurn;

            // the chips in the tray get bigger with your bank. The bank doesn't change while you bet
            if (isBetting)
                foreach (ChipButton chip in chipButtons) chip.Unit = PixelAssets.ChipUnit(table.Players[0].Chips);
            foreach (ChipButton chip in chipButtons)
                chip.Enabled = isSoloMode && isBetting && table.SoloBet + chip.Worth <= table.MaxBet;
            bool limited = table.Rules.MinBetShare > 0f || table.Rules.MaxBetShare < 1f;
            chipTrayLabel.Text = limited && isBetting ? $"BET {Money.Text(table.MinBet)} TO {Money.Text(table.MaxBet)}" : "PLACE YOUR BET";
            clearBetBtn.Enabled = isSoloMode && isBetting && (table.SoloBet > 0 || table.BetChip != null);
            placeBetBtn.Enabled = isSoloMode && isBetting && canAffordBet;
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
