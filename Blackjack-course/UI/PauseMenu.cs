using System;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack_course
{
    // full-window overlay shown over the table (ESC or the MENU button).
    // It has two pages: the menu itself and a yes/no confirmation box,
    // which is also used for the "out of chips" game-over message.
    public class PauseMenu : Panel
    {
        private Bitmap backdrop;

        private readonly PixelPanel menuCard = new PixelPanel();
        private readonly PixelLabel menuTitle = new PixelLabel();
        private readonly PixelButton resumeBtn = new PixelButton();
        private readonly PixelButton rulesBtn = new PixelButton();
        private readonly PixelButton newGameBtn = new PixelButton();
        private readonly PixelButton mainMenuBtn = new PixelButton();
        private readonly PixelButton quitBtn = new PixelButton();
        private readonly PixelLabel settingsLabel = new PixelLabel();
        private readonly PixelStepper decksStepper = new PixelStepper();
        private readonly PixelStepper playersStepper = new PixelStepper();
        private readonly PixelLabel settingsNote = new PixelLabel();

        private readonly PixelPanel confirmCard = new PixelPanel();
        private readonly PixelLabel confirmTitle = new PixelLabel();
        private readonly PixelLabel confirmText1 = new PixelLabel();
        private readonly PixelLabel confirmText2 = new PixelLabel();
        private readonly PixelButton yesBtn = new PixelButton();
        private readonly PixelButton noBtn = new PixelButton();

        private Action onYes;
        private Action onNo;
        private bool confirmIsBlocking; // game over: ESC can't just close it

        public event EventHandler ResumeRequested;
        public event EventHandler RulesRequested;
        public event EventHandler NewGameRequested;
        public event EventHandler MainMenuRequested;
        public event EventHandler QuitRequested;

        public PauseMenu()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint, true);
            BackColor = Pal.Ink;
            Visible = false;

            BuildMenuCard();
            BuildConfirmCard();
            Controls.Add(menuCard);
            Controls.Add(confirmCard);
        }

        public int Decks { get => decksStepper.Value; set => decksStepper.Value = value; }
        public int Players { get => playersStepper.Value; set => playersStepper.Value = value; }

        public bool IsOpen => Visible;

        // -- building the two cards ----------------------------

        private void BuildMenuCard()
        {
            menuCard.AccentColor = Pal.Gold;
            menuCard.Size = new Size(440, 510);

            Setup(menuTitle, "PAUSED", 32f, new Rectangle(20, 18, 400, 44), Pal.Gold, ContentAlignment.MiddleCenter);
            SetupButton(resumeBtn, "RESUME", Pal.Green, new Rectangle(40, 76, 360, 60), 20f, "ESC");
            SetupButton(rulesBtn, "RULES", Pal.Purple, new Rectangle(40, 146, 175, 52), 16f, "");
            SetupButton(newGameBtn, "NEW GAME", Pal.Orange, new Rectangle(225, 146, 175, 52), 16f, "");

            Setup(settingsLabel, "TABLE SETTINGS", 14f, new Rectangle(40, 214, 360, 24), Pal.Muted, ContentAlignment.MiddleLeft);
            decksStepper.Text = "DECKS";
            decksStepper.Maximum = 8;
            decksStepper.Value = 8;
            decksStepper.Bounds = new Rectangle(40, 244, 360, 36);
            playersStepper.Text = "PLAYERS";
            playersStepper.Maximum = 3;
            playersStepper.Value = 3;
            playersStepper.Bounds = new Rectangle(40, 288, 360, 36);
            Setup(settingsNote, "APPLIED WHEN YOU START A NEW GAME", 12f, new Rectangle(40, 330, 360, 20), Pal.Muted, ContentAlignment.MiddleLeft);

            SetupButton(mainMenuBtn, "MAIN MENU", Pal.Blue, new Rectangle(40, 372, 360, 52), 16f, "");
            SetupButton(quitBtn, "QUIT GAME", Pal.Red, new Rectangle(40, 434, 360, 52), 16f, "");

            menuCard.Controls.AddRange(new Control[]
            {
                menuTitle, resumeBtn, rulesBtn, newGameBtn, settingsLabel,
                decksStepper, playersStepper, settingsNote, mainMenuBtn, quitBtn
            });

            resumeBtn.Click += (s, e) => ResumeRequested?.Invoke(this, EventArgs.Empty);
            rulesBtn.Click += (s, e) => RulesRequested?.Invoke(this, EventArgs.Empty);
            newGameBtn.Click += (s, e) => Confirm("NEW GAME?",
                "THIS WILL RESET YOUR CURRENT RUN.", "ALL CARDS AND CHIPS START OVER.",
                "YES, RESET", "CANCEL",
                () => NewGameRequested?.Invoke(this, EventArgs.Empty), ShowMenuPage);
            mainMenuBtn.Click += (s, e) => Confirm("LEAVE TABLE?",
                "YOUR CURRENT RUN WILL BE LOST.", "",
                "YES, LEAVE", "CANCEL",
                () => MainMenuRequested?.Invoke(this, EventArgs.Empty), ShowMenuPage);
            quitBtn.Click += (s, e) => Confirm("QUIT GAME?",
                "YOUR CURRENT RUN WILL BE LOST.", "",
                "YES, QUIT", "CANCEL",
                () => QuitRequested?.Invoke(this, EventArgs.Empty), ShowMenuPage);
        }

        private void BuildConfirmCard()
        {
            confirmCard.AccentColor = Pal.Red;
            confirmCard.Size = new Size(520, 250);
            confirmCard.Visible = false;

            Setup(confirmTitle, "", 32f, new Rectangle(20, 20, 480, 44), Pal.Gold, ContentAlignment.MiddleCenter);
            Setup(confirmText1, "", 14f, new Rectangle(20, 76, 480, 24), Pal.Cream, ContentAlignment.MiddleCenter);
            Setup(confirmText2, "", 14f, new Rectangle(20, 104, 480, 24), Pal.Muted, ContentAlignment.MiddleCenter);
            SetupButton(yesBtn, "YES", Pal.Red, new Rectangle(40, 156, 210, 60), 18f, "");
            SetupButton(noBtn, "NO", Pal.Gray, new Rectangle(270, 156, 210, 60), 18f, "ESC");

            confirmCard.Controls.AddRange(new Control[] { confirmTitle, confirmText1, confirmText2, yesBtn, noBtn });
            yesBtn.Click += (s, e) => onYes?.Invoke();
            noBtn.Click += (s, e) => onNo?.Invoke();
        }

        private static void Setup(PixelLabel label, string text, float size, Rectangle bounds, Color color, ContentAlignment align)
        {
            label.Text = text;
            label.FontPixelSize = size;
            label.Bounds = bounds;
            label.ForeColor = color;
            label.TextAlign = align;
        }

        private static void SetupButton(PixelButton button, string text, Color color, Rectangle bounds, float size, string hint)
        {
            button.Text = text;
            button.FaceColor = color;
            button.Bounds = bounds;
            button.FontPixelSize = size;
            button.Hint = hint;
        }

        // -- opening / closing ----------------------------------

        // snapshot is the current table, drawn dimmed behind the menu
        public void Open(Bitmap snapshot, bool showPlayersStepper)
        {
            SetBackdrop(snapshot);
            playersStepper.Visible = showPlayersStepper;
            // close the gap when the players setting is hidden (solo mode)
            int shift = showPlayersStepper ? 0 : 44;
            settingsNote.Top = 330 - shift;
            mainMenuBtn.Top = 372 - shift;
            quitBtn.Top = 434 - shift;
            menuCard.Height = 510 - shift;
            ShowMenuPage();
            Visible = true;
            BringToFront();
            resumeBtn.Focus();
        }

        public void Close()
        {
            Visible = false;
            confirmIsBlocking = false;
        }

        // "out of chips" style message that only offers the two choices
        public void OpenMessage(Bitmap snapshot, string title, string line1, string line2,
            string yesText, string noText, Action yes, Action no)
        {
            SetBackdrop(snapshot);
            Confirm(title, line1, line2, yesText, noText, yes, no);
            confirmIsBlocking = true;
            yesBtn.FaceColor = Pal.Green;
            noBtn.FaceColor = Pal.Blue;
            noBtn.Hint = "";
            Visible = true;
            BringToFront();
        }

        // ESC: confirmation -> back to the menu, menu -> resume
        public void Back()
        {
            if (confirmCard.Visible)
            {
                if (!confirmIsBlocking) onNo?.Invoke();
            }
            else ResumeRequested?.Invoke(this, EventArgs.Empty);
        }

        // ENTER on the confirmation box = yes
        public void Accept()
        {
            if (confirmCard.Visible) onYes?.Invoke();
            else ResumeRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ShowMenuPage()
        {
            confirmIsBlocking = false;
            confirmCard.Visible = false;
            menuCard.Visible = true;
            CenterCards();
        }

        private void Confirm(string title, string line1, string line2, string yesText, string noText, Action yes, Action no)
        {
            confirmTitle.Text = title;
            confirmText1.Text = line1;
            confirmText2.Text = line2;
            yesBtn.Text = yesText;
            noBtn.Text = noText;
            yesBtn.FaceColor = Pal.Red;
            noBtn.FaceColor = Pal.Gray;
            noBtn.Hint = "ESC";
            onYes = yes;
            onNo = no;
            menuCard.Visible = false;
            confirmCard.Visible = true;
            CenterCards();
        }

        private void CenterCards()
        {
            menuCard.Location = new Point((Width - menuCard.Width) / 2, (Height - menuCard.Height) / 2);
            confirmCard.Location = new Point((Width - confirmCard.Width) / 2, (Height - confirmCard.Height) / 2);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterCards();
        }

        // -- painting --------------------------------------

        private void SetBackdrop(Bitmap snapshot)
        {
            backdrop?.Dispose();
            backdrop = snapshot;
            if (backdrop != null)
            {
                // darken the snapshot once instead of on every paint
                using (var g = Graphics.FromImage(backdrop))
                using (var dim = new SolidBrush(Color.FromArgb(170, 12, 10, 20)))
                    g.FillRectangle(dim, 0, 0, backdrop.Width, backdrop.Height);
            }
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (backdrop != null) e.Graphics.DrawImageUnscaled(backdrop, 0, 0);
            else using (var b = new SolidBrush(BackColor)) e.Graphics.FillRectangle(b, ClientRectangle);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) backdrop?.Dispose();
            base.Dispose(disposing);
        }
    }
}
