namespace Blackjack_course
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableBg = new Blackjack_course.TableBackgroundPanel();
            this.logoView = new Blackjack_course.LogoView();
            this.menuPanel = new Blackjack_course.PixelPanel();
            this.playbtn = new Blackjack_course.PixelButton();
            this.btnHowToPlay = new Blackjack_course.PixelButton();
            this.quitbtn = new Blackjack_course.PixelButton();
            this.modeSelectionPanel = new Blackjack_course.PixelPanel();
            this.modeTitle = new Blackjack_course.PixelLabel();
            this.dealerModeButton = new Blackjack_course.PixelButton();
            this.soloModeButton = new Blackjack_course.PixelButton();
            this.backButton = new Blackjack_course.PixelButton();
            this.gamePanel = new System.Windows.Forms.Panel();
            this.statusPanel = new Blackjack_course.PixelPanel();
            this.modeLabel = new Blackjack_course.PixelLabel();
            this.gameStateLabel = new Blackjack_course.PixelLabel();
            this.shoeLabel = new Blackjack_course.PixelLabel();
            this.dealerSeat = new Blackjack_course.SeatView();
            this.settingsPanel = new Blackjack_course.PixelPanel();
            this.playersStepper = new Blackjack_course.PixelStepper();
            this.decksStepper = new Blackjack_course.PixelStepper();
            this.NewGameBtn = new Blackjack_course.PixelButton();
            this.player1Seat = new Blackjack_course.SeatView();
            this.player2Seat = new Blackjack_course.SeatView();
            this.player3Seat = new Blackjack_course.SeatView();
            this.actionBtnPanel = new Blackjack_course.PixelPanel();
            this.controlLabel = new Blackjack_course.PixelLabel();
            this.dealBtn = new Blackjack_course.PixelButton();
            this.dealerHitBtn = new Blackjack_course.PixelButton();
            this.standBtn = new Blackjack_course.PixelButton();
            this.newRoundBtn = new Blackjack_course.PixelButton();
            this.howToPlaybtn2 = new Blackjack_course.PixelButton();
            this.menuBtn = new Blackjack_course.PixelButton();
            this.chipTray = new Blackjack_course.PixelPanel();
            this.chipTrayLabel = new Blackjack_course.PixelLabel();
            this.chip1Btn = new Blackjack_course.ChipButton();
            this.chip5Btn = new Blackjack_course.ChipButton();
            this.chip25Btn = new Blackjack_course.ChipButton();
            this.chip100Btn = new Blackjack_course.ChipButton();
            this.chip500Btn = new Blackjack_course.ChipButton();
            this.clearBetBtn = new Blackjack_course.PixelButton();
            this.logBox = new Blackjack_course.LogView();
            this.tableBg.SuspendLayout();
            this.menuPanel.SuspendLayout();
            this.modeSelectionPanel.SuspendLayout();
            this.gamePanel.SuspendLayout();
            this.statusPanel.SuspendLayout();
            this.settingsPanel.SuspendLayout();
            this.actionBtnPanel.SuspendLayout();
            this.chipTray.SuspendLayout();
            this.SuspendLayout();
            //
            // tableBg
            //
            this.tableBg.Controls.Add(this.gamePanel);
            this.tableBg.Controls.Add(this.modeSelectionPanel);
            this.tableBg.Controls.Add(this.menuPanel);
            this.tableBg.Controls.Add(this.logoView);
            this.tableBg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableBg.Location = new System.Drawing.Point(0, 0);
            this.tableBg.Name = "tableBg";
            this.tableBg.Size = new System.Drawing.Size(1280, 720);
            this.tableBg.TabIndex = 0;
            //
            // logoView
            //
            this.logoView.Location = new System.Drawing.Point(320, 24);
            this.logoView.Name = "logoView";
            this.logoView.Size = new System.Drawing.Size(640, 330);
            this.logoView.TabIndex = 0;
            //
            // menuPanel
            //
            this.menuPanel.Controls.Add(this.playbtn);
            this.menuPanel.Controls.Add(this.btnHowToPlay);
            this.menuPanel.Controls.Add(this.quitbtn);
            this.menuPanel.Location = new System.Drawing.Point(480, 380);
            this.menuPanel.Name = "menuPanel";
            this.menuPanel.Size = new System.Drawing.Size(320, 250);
            this.menuPanel.TabIndex = 1;
            //
            // playbtn
            //
            this.playbtn.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(214)))));
            this.playbtn.FontPixelSize = 24F;
            this.playbtn.Location = new System.Drawing.Point(24, 22);
            this.playbtn.Name = "playbtn";
            this.playbtn.Size = new System.Drawing.Size(272, 64);
            this.playbtn.TabIndex = 0;
            this.playbtn.Text = "PLAY";
            this.playbtn.Click += new System.EventHandler(this.playBtn_Click);
            //
            // btnHowToPlay
            //
            this.btnHowToPlay.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(138)))), ((int)(((byte)(36)))));
            this.btnHowToPlay.Location = new System.Drawing.Point(24, 98);
            this.btnHowToPlay.Name = "btnHowToPlay";
            this.btnHowToPlay.Size = new System.Drawing.Size(272, 56);
            this.btnHowToPlay.TabIndex = 1;
            this.btnHowToPlay.Text = "HOW TO PLAY";
            this.btnHowToPlay.Click += new System.EventHandler(this.btnHowToPlay_Click);
            //
            // quitbtn
            //
            this.quitbtn.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(59)))), ((int)(((byte)(59)))));
            this.quitbtn.Location = new System.Drawing.Point(24, 166);
            this.quitbtn.Name = "quitbtn";
            this.quitbtn.Size = new System.Drawing.Size(272, 56);
            this.quitbtn.TabIndex = 2;
            this.quitbtn.Text = "QUIT";
            this.quitbtn.Click += new System.EventHandler(this.quitbtn_Click);
            //
            // modeSelectionPanel
            //
            this.modeSelectionPanel.Controls.Add(this.modeTitle);
            this.modeSelectionPanel.Controls.Add(this.dealerModeButton);
            this.modeSelectionPanel.Controls.Add(this.soloModeButton);
            this.modeSelectionPanel.Controls.Add(this.backButton);
            this.modeSelectionPanel.Location = new System.Drawing.Point(420, 370);
            this.modeSelectionPanel.Name = "modeSelectionPanel";
            this.modeSelectionPanel.Size = new System.Drawing.Size(440, 300);
            this.modeSelectionPanel.TabIndex = 2;
            this.modeSelectionPanel.Visible = false;
            //
            // modeTitle
            //
            this.modeTitle.FontPixelSize = 22F;
            this.modeTitle.Location = new System.Drawing.Point(20, 18);
            this.modeTitle.Name = "modeTitle";
            this.modeTitle.Size = new System.Drawing.Size(400, 36);
            this.modeTitle.TabIndex = 0;
            this.modeTitle.Text = "CHOOSE A GAME MODE";
            this.modeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // dealerModeButton
            //
            this.dealerModeButton.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(214)))));
            this.dealerModeButton.FontPixelSize = 20F;
            this.dealerModeButton.Location = new System.Drawing.Point(40, 70);
            this.dealerModeButton.Name = "dealerModeButton";
            this.dealerModeButton.Size = new System.Drawing.Size(360, 64);
            this.dealerModeButton.TabIndex = 1;
            this.dealerModeButton.Text = "DEALER TRAINING";
            this.dealerModeButton.Click += new System.EventHandler(this.dealerModeButton_Click);
            //
            // soloModeButton
            //
            this.soloModeButton.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(154)))), ((int)(((byte)(110)))));
            this.soloModeButton.FontPixelSize = 20F;
            this.soloModeButton.Location = new System.Drawing.Point(40, 146);
            this.soloModeButton.Name = "soloModeButton";
            this.soloModeButton.Size = new System.Drawing.Size(360, 64);
            this.soloModeButton.TabIndex = 2;
            this.soloModeButton.Text = "SOLO BLACKJACK";
            this.soloModeButton.Click += new System.EventHandler(this.soloModeButton_Click);
            //
            // backButton
            //
            this.backButton.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(59)))), ((int)(((byte)(59)))));
            this.backButton.Location = new System.Drawing.Point(40, 226);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(140, 48);
            this.backButton.TabIndex = 3;
            this.backButton.Text = "BACK";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            //
            // gamePanel
            //
            this.gamePanel.BackColor = System.Drawing.Color.Transparent;
            this.gamePanel.Controls.Add(this.statusPanel);
            this.gamePanel.Controls.Add(this.dealerSeat);
            this.gamePanel.Controls.Add(this.settingsPanel);
            this.gamePanel.Controls.Add(this.player1Seat);
            this.gamePanel.Controls.Add(this.player2Seat);
            this.gamePanel.Controls.Add(this.player3Seat);
            this.gamePanel.Controls.Add(this.actionBtnPanel);
            this.gamePanel.Controls.Add(this.chipTray);
            this.gamePanel.Controls.Add(this.logBox);
            this.gamePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gamePanel.Location = new System.Drawing.Point(0, 0);
            this.gamePanel.Name = "gamePanel";
            this.gamePanel.Size = new System.Drawing.Size(1280, 720);
            this.gamePanel.TabIndex = 3;
            this.gamePanel.Visible = false;
            //
            // statusPanel
            //
            this.statusPanel.Controls.Add(this.modeLabel);
            this.statusPanel.Controls.Add(this.gameStateLabel);
            this.statusPanel.Controls.Add(this.shoeLabel);
            this.statusPanel.Location = new System.Drawing.Point(16, 12);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(340, 136);
            this.statusPanel.TabIndex = 0;
            //
            // modeLabel
            //
            this.modeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(66)))));
            this.modeLabel.FontPixelSize = 18F;
            this.modeLabel.Location = new System.Drawing.Point(16, 14);
            this.modeLabel.Name = "modeLabel";
            this.modeLabel.Size = new System.Drawing.Size(310, 30);
            this.modeLabel.TabIndex = 0;
            this.modeLabel.Text = "DEALER TRAINING";
            //
            // gameStateLabel
            //
            this.gameStateLabel.FontPixelSize = 14F;
            this.gameStateLabel.Location = new System.Drawing.Point(16, 52);
            this.gameStateLabel.Name = "gameStateLabel";
            this.gameStateLabel.Size = new System.Drawing.Size(310, 28);
            this.gameStateLabel.TabIndex = 1;
            this.gameStateLabel.Text = "STATUS: BETTING";
            //
            // shoeLabel
            //
            this.shoeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(163)))), ((int)(((byte)(191)))));
            this.shoeLabel.FontPixelSize = 14F;
            this.shoeLabel.Location = new System.Drawing.Point(16, 88);
            this.shoeLabel.Name = "shoeLabel";
            this.shoeLabel.Size = new System.Drawing.Size(310, 28);
            this.shoeLabel.TabIndex = 2;
            this.shoeLabel.Text = "SHOE: 416 CARDS";
            //
            // dealerSeat
            //
            this.dealerSeat.Location = new System.Drawing.Point(372, 12);
            this.dealerSeat.Name = "dealerSeat";
            this.dealerSeat.ShowChips = false;
            this.dealerSeat.Size = new System.Drawing.Size(536, 232);
            this.dealerSeat.TabIndex = 1;
            this.dealerSeat.Title = "DEALER";
            //
            // settingsPanel
            //
            this.settingsPanel.Controls.Add(this.playersStepper);
            this.settingsPanel.Controls.Add(this.decksStepper);
            this.settingsPanel.Controls.Add(this.NewGameBtn);
            this.settingsPanel.Location = new System.Drawing.Point(924, 12);
            this.settingsPanel.Name = "settingsPanel";
            this.settingsPanel.Size = new System.Drawing.Size(340, 168);
            this.settingsPanel.TabIndex = 2;
            //
            // playersStepper
            //
            this.playersStepper.Location = new System.Drawing.Point(16, 14);
            this.playersStepper.Maximum = 3;
            this.playersStepper.Name = "playersStepper";
            this.playersStepper.Size = new System.Drawing.Size(308, 36);
            this.playersStepper.TabIndex = 0;
            this.playersStepper.Text = "PLAYERS";
            this.playersStepper.Value = 3;
            this.playersStepper.ValueChanged += new System.EventHandler(this.playersStepper_ValueChanged);
            //
            // decksStepper
            //
            this.decksStepper.Location = new System.Drawing.Point(16, 58);
            this.decksStepper.Name = "decksStepper";
            this.decksStepper.Size = new System.Drawing.Size(308, 36);
            this.decksStepper.TabIndex = 1;
            this.decksStepper.Text = "DECKS";
            this.decksStepper.Value = 8;
            this.decksStepper.ValueChanged += new System.EventHandler(this.decksStepper_ValueChanged);
            //
            // NewGameBtn
            //
            this.NewGameBtn.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(138)))), ((int)(((byte)(36)))));
            this.NewGameBtn.Location = new System.Drawing.Point(16, 106);
            this.NewGameBtn.Name = "NewGameBtn";
            this.NewGameBtn.Size = new System.Drawing.Size(308, 48);
            this.NewGameBtn.TabIndex = 2;
            this.NewGameBtn.Text = "NEW GAME / RESET";
            this.NewGameBtn.Click += new System.EventHandler(this.NewGameBtn_Click);
            //
            // player1Seat
            //
            this.player1Seat.Location = new System.Drawing.Point(16, 256);
            this.player1Seat.Name = "player1Seat";
            this.player1Seat.Size = new System.Drawing.Size(404, 232);
            this.player1Seat.TabIndex = 3;
            this.player1Seat.Title = "PLAYER 1";
            //
            // player2Seat
            //
            this.player2Seat.Location = new System.Drawing.Point(438, 256);
            this.player2Seat.Name = "player2Seat";
            this.player2Seat.Size = new System.Drawing.Size(404, 232);
            this.player2Seat.TabIndex = 4;
            this.player2Seat.Title = "PLAYER 2";
            //
            // player3Seat
            //
            this.player3Seat.Location = new System.Drawing.Point(860, 256);
            this.player3Seat.Name = "player3Seat";
            this.player3Seat.Size = new System.Drawing.Size(404, 232);
            this.player3Seat.TabIndex = 5;
            this.player3Seat.Title = "PLAYER 3";
            //
            // actionBtnPanel
            //
            this.actionBtnPanel.Controls.Add(this.controlLabel);
            this.actionBtnPanel.Controls.Add(this.dealBtn);
            this.actionBtnPanel.Controls.Add(this.dealerHitBtn);
            this.actionBtnPanel.Controls.Add(this.standBtn);
            this.actionBtnPanel.Controls.Add(this.newRoundBtn);
            this.actionBtnPanel.Controls.Add(this.howToPlaybtn2);
            this.actionBtnPanel.Controls.Add(this.menuBtn);
            this.actionBtnPanel.Location = new System.Drawing.Point(16, 500);
            this.actionBtnPanel.Name = "actionBtnPanel";
            this.actionBtnPanel.Size = new System.Drawing.Size(520, 208);
            this.actionBtnPanel.TabIndex = 6;
            //
            // controlLabel
            //
            this.controlLabel.Location = new System.Drawing.Point(16, 12);
            this.controlLabel.Name = "controlLabel";
            this.controlLabel.Size = new System.Drawing.Size(300, 26);
            this.controlLabel.TabIndex = 0;
            this.controlLabel.Text = "CONTROL PANEL";
            //
            // dealBtn
            //
            this.dealBtn.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(214)))));
            this.dealBtn.Location = new System.Drawing.Point(16, 46);
            this.dealBtn.Name = "dealBtn";
            this.dealBtn.Size = new System.Drawing.Size(156, 64);
            this.dealBtn.TabIndex = 1;
            this.dealBtn.Text = "DEAL";
            this.dealBtn.FontPixelSize = 20F;
            this.dealBtn.Click += new System.EventHandler(this.dealBtn_Click);
            //
            // dealerHitBtn
            //
            this.dealerHitBtn.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(59)))), ((int)(((byte)(59)))));
            this.dealerHitBtn.Location = new System.Drawing.Point(182, 46);
            this.dealerHitBtn.Name = "dealerHitBtn";
            this.dealerHitBtn.Size = new System.Drawing.Size(156, 64);
            this.dealerHitBtn.TabIndex = 2;
            this.dealerHitBtn.Text = "DEALER HIT";
            this.dealerHitBtn.Click += new System.EventHandler(this.dealerHitBtn_Click);
            //
            // standBtn
            //
            this.standBtn.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(138)))), ((int)(((byte)(36)))));
            this.standBtn.Location = new System.Drawing.Point(348, 46);
            this.standBtn.Name = "standBtn";
            this.standBtn.Size = new System.Drawing.Size(156, 64);
            this.standBtn.TabIndex = 3;
            this.standBtn.Text = "STAND";
            this.standBtn.Click += new System.EventHandler(this.standBtn_Click);
            //
            // newRoundBtn
            //
            this.newRoundBtn.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(154)))), ((int)(((byte)(110)))));
            this.newRoundBtn.Location = new System.Drawing.Point(16, 126);
            this.newRoundBtn.Name = "newRoundBtn";
            this.newRoundBtn.Size = new System.Drawing.Size(156, 56);
            this.newRoundBtn.TabIndex = 4;
            this.newRoundBtn.Text = "NEW ROUND";
            this.newRoundBtn.Click += new System.EventHandler(this.newRoundBtn_Click);
            //
            // howToPlaybtn2
            //
            this.howToPlaybtn2.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(79)))), ((int)(((byte)(209)))));
            this.howToPlaybtn2.Location = new System.Drawing.Point(182, 126);
            this.howToPlaybtn2.Name = "howToPlaybtn2";
            this.howToPlaybtn2.Size = new System.Drawing.Size(156, 56);
            this.howToPlaybtn2.TabIndex = 5;
            this.howToPlaybtn2.Text = "RULES";
            this.howToPlaybtn2.Click += new System.EventHandler(this.howToPlaybtn2_Click);
            //
            // menuBtn
            //
            this.menuBtn.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(66)))), ((int)(((byte)(102)))));
            this.menuBtn.Location = new System.Drawing.Point(348, 126);
            this.menuBtn.Name = "menuBtn";
            this.menuBtn.Size = new System.Drawing.Size(156, 56);
            this.menuBtn.TabIndex = 6;
            this.menuBtn.Text = "MENU";
            this.menuBtn.Click += new System.EventHandler(this.menuBtn_Click);
            //
            // chipTray
            //
            this.chipTray.Controls.Add(this.chipTrayLabel);
            this.chipTray.Controls.Add(this.chip1Btn);
            this.chipTray.Controls.Add(this.chip5Btn);
            this.chipTray.Controls.Add(this.chip25Btn);
            this.chipTray.Controls.Add(this.chip100Btn);
            this.chipTray.Controls.Add(this.chip500Btn);
            this.chipTray.Controls.Add(this.clearBetBtn);
            this.chipTray.Location = new System.Drawing.Point(548, 500);
            this.chipTray.Name = "chipTray";
            this.chipTray.Size = new System.Drawing.Size(400, 208);
            this.chipTray.TabIndex = 7;
            //
            // chipTrayLabel
            //
            this.chipTrayLabel.Location = new System.Drawing.Point(16, 12);
            this.chipTrayLabel.Name = "chipTrayLabel";
            this.chipTrayLabel.Size = new System.Drawing.Size(368, 26);
            this.chipTrayLabel.TabIndex = 0;
            this.chipTrayLabel.Text = "PLACE YOUR BET";
            //
            // chip1Btn
            //
            this.chip1Btn.ChipValue = 1;
            this.chip1Btn.Location = new System.Drawing.Point(14, 40);
            this.chip1Btn.Name = "chip1Btn";
            this.chip1Btn.Size = new System.Drawing.Size(74, 100);
            this.chip1Btn.TabIndex = 1;
            this.chip1Btn.Click += new System.EventHandler(this.chipBtn_Click);
            //
            // chip5Btn
            //
            this.chip5Btn.ChipValue = 5;
            this.chip5Btn.Location = new System.Drawing.Point(88, 40);
            this.chip5Btn.Name = "chip5Btn";
            this.chip5Btn.Size = new System.Drawing.Size(74, 100);
            this.chip5Btn.TabIndex = 2;
            this.chip5Btn.Click += new System.EventHandler(this.chipBtn_Click);
            //
            // chip25Btn
            //
            this.chip25Btn.ChipValue = 25;
            this.chip25Btn.Location = new System.Drawing.Point(162, 40);
            this.chip25Btn.Name = "chip25Btn";
            this.chip25Btn.Size = new System.Drawing.Size(74, 100);
            this.chip25Btn.TabIndex = 3;
            this.chip25Btn.Click += new System.EventHandler(this.chipBtn_Click);
            //
            // chip100Btn
            //
            this.chip100Btn.ChipValue = 100;
            this.chip100Btn.Location = new System.Drawing.Point(236, 40);
            this.chip100Btn.Name = "chip100Btn";
            this.chip100Btn.Size = new System.Drawing.Size(74, 100);
            this.chip100Btn.TabIndex = 4;
            this.chip100Btn.Click += new System.EventHandler(this.chipBtn_Click);
            //
            // chip500Btn
            //
            this.chip500Btn.ChipValue = 500;
            this.chip500Btn.Location = new System.Drawing.Point(310, 40);
            this.chip500Btn.Name = "chip500Btn";
            this.chip500Btn.Size = new System.Drawing.Size(74, 100);
            this.chip500Btn.TabIndex = 5;
            this.chip500Btn.Click += new System.EventHandler(this.chipBtn_Click);
            //
            // clearBetBtn
            //
            this.clearBetBtn.FaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(59)))), ((int)(((byte)(59)))));
            this.clearBetBtn.FontPixelSize = 14F;
            this.clearBetBtn.Location = new System.Drawing.Point(16, 148);
            this.clearBetBtn.Name = "clearBetBtn";
            this.clearBetBtn.Size = new System.Drawing.Size(368, 44);
            this.clearBetBtn.TabIndex = 6;
            this.clearBetBtn.Text = "CLEAR BET";
            this.clearBetBtn.Click += new System.EventHandler(this.clearBetBtn_Click);
            //
            // logBox
            //
            this.logBox.Location = new System.Drawing.Point(960, 500);
            this.logBox.Name = "logBox";
            this.logBox.Size = new System.Drawing.Size(304, 208);
            this.logBox.TabIndex = 8;
            //
            // Form1
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(46)))), ((int)(((byte)(37)))));
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.tableBg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Blackjack Dealer Simulator";
            this.tableBg.ResumeLayout(false);
            this.menuPanel.ResumeLayout(false);
            this.modeSelectionPanel.ResumeLayout(false);
            this.gamePanel.ResumeLayout(false);
            this.statusPanel.ResumeLayout(false);
            this.settingsPanel.ResumeLayout(false);
            this.actionBtnPanel.ResumeLayout(false);
            this.chipTray.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Blackjack_course.TableBackgroundPanel tableBg;
        private Blackjack_course.LogoView logoView;
        private Blackjack_course.PixelPanel menuPanel;
        private Blackjack_course.PixelButton playbtn;
        private Blackjack_course.PixelButton btnHowToPlay;
        private Blackjack_course.PixelButton quitbtn;
        private Blackjack_course.PixelPanel modeSelectionPanel;
        private Blackjack_course.PixelLabel modeTitle;
        private Blackjack_course.PixelButton dealerModeButton;
        private Blackjack_course.PixelButton soloModeButton;
        private Blackjack_course.PixelButton backButton;
        private System.Windows.Forms.Panel gamePanel;
        private Blackjack_course.PixelPanel statusPanel;
        private Blackjack_course.PixelLabel modeLabel;
        private Blackjack_course.PixelLabel gameStateLabel;
        private Blackjack_course.PixelLabel shoeLabel;
        private Blackjack_course.SeatView dealerSeat;
        private Blackjack_course.PixelPanel settingsPanel;
        private Blackjack_course.PixelStepper playersStepper;
        private Blackjack_course.PixelStepper decksStepper;
        private Blackjack_course.PixelButton NewGameBtn;
        private Blackjack_course.SeatView player1Seat;
        private Blackjack_course.SeatView player2Seat;
        private Blackjack_course.SeatView player3Seat;
        private Blackjack_course.PixelPanel actionBtnPanel;
        private Blackjack_course.PixelLabel controlLabel;
        private Blackjack_course.PixelButton dealBtn;
        private Blackjack_course.PixelButton dealerHitBtn;
        private Blackjack_course.PixelButton standBtn;
        private Blackjack_course.PixelButton newRoundBtn;
        private Blackjack_course.PixelButton howToPlaybtn2;
        private Blackjack_course.PixelButton menuBtn;
        private Blackjack_course.PixelPanel chipTray;
        private Blackjack_course.PixelLabel chipTrayLabel;
        private Blackjack_course.ChipButton chip1Btn;
        private Blackjack_course.ChipButton chip5Btn;
        private Blackjack_course.ChipButton chip25Btn;
        private Blackjack_course.ChipButton chip100Btn;
        private Blackjack_course.ChipButton chip500Btn;
        private Blackjack_course.PixelButton clearBetBtn;
        private Blackjack_course.LogView logBox;
    }
}
