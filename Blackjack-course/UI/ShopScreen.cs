using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Blackjack_course
{
    // full-window screen shown after every cleared level (run mode), in two pages:
    // 1. reward: the coins the level paid  -> button to the shop
    // 2. shop: spend coins                 -> button to the next level
    //
    // shop page layout (1280 x 720):
    //   [MULTIPLIERS] [LEVEL INFO]
    //   +-------------------- SHOP --------------- COINS: 6 -+
    //   | ITEMS (rerollable)   [REROLL]  | SKILLS (fixed)    |
    //   |  [slot] [slot] [slot]          |  [slot]           |
    //   |--------------------------------|  [slot]           |
    //   | CARD VAULT (fixed)             |  [LUCKY ROULETTE] |
    //   |  [card]   [card]               |  [REMOVE A CARD]  |
    //   +-------------- [ NEXT LEVEL ] ----------------------+
    public class ShopScreen : Panel
    {
        private const int MaxRewardLines = 5;

        private Bitmap backdrop;
        private RunState run;

        private readonly PixelLabel titleLabel = new PixelLabel();
        private readonly PixelLabel subtitleLabel = new PixelLabel();

        // reward page
        private readonly PixelPanel rewardCard = new PixelPanel();
        private readonly PixelLabel rewardHeader = new PixelLabel();
        private readonly List<PixelLabel> rewardNames = new List<PixelLabel>();
        private readonly List<PixelLabel> rewardCoins = new List<PixelLabel>();
        private readonly PixelLabel totalName = new PixelLabel();
        private readonly PixelLabel totalCoins = new PixelLabel();
        private readonly PixelLabel walletLabel = new PixelLabel();
        private readonly PixelLabel walletHint = new PixelLabel();
        private readonly PixelButton toShopBtn = new PixelButton();

        // shop page
        private Control[] shopPage; // every control of the shop page, shown/hidden together
        private readonly PixelLabel shopCoinsLabel = new PixelLabel();
        private readonly ShopShelf itemsShelf;
        private readonly ShopShelf vaultShelf;
        private readonly ShopShelf skillsShelf;
        private readonly PixelPanel removePanel = new PixelPanel();
        private readonly PixelLabel deckSizeLabel = new PixelLabel();
        private readonly PixelButton rerollBtn = new PixelButton();
        private readonly PixelButton removeBtn = new PixelButton();
        private readonly PixelButton multipliersBtn = new PixelButton();
        private readonly PixelButton levelsBtn = new PixelButton();
        private readonly PixelPanel roulettePanel = new PixelPanel();
        private readonly PixelButton rouletteBtn = new PixelButton();
        private readonly PixelButton continueBtn = new PixelButton();

        private string levelTitle, levelSubtitle;
        public bool OnShopPage => continueBtn.Visible;

        public event EventHandler ContinueRequested;
        // fired after coins were spent, so the table can refresh
        public event EventHandler Purchased;
        // the player wants to pick a card to remove from the deck
        public event EventHandler RemoveCardRequested;
        // buttons that open an overlay over the shop
        public event EventHandler RouletteRequested;
        public event EventHandler MultipliersRequested;
        public event EventHandler LevelsRequested;

        public bool IsOpen => Visible;

        public ShopScreen()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint, true);
            BackColor = Pal.Ink;
            Visible = false;

            Setup(titleLabel, "", 36f, new Rectangle(0, 28, 1280, 52), Pal.Gold, ContentAlignment.MiddleCenter);
            Setup(subtitleLabel, "", 14f, new Rectangle(0, 84, 1280, 26), Pal.Cream, ContentAlignment.MiddleCenter);

            BuildRewardPage();

            itemsShelf = new ShopShelf("ITEMS", "REROLLABLE", Pal.Gold, ShopSection.Items, false,
                new Rectangle(24, 96, 776, 314));
            vaultShelf = new ShopShelf("CARD VAULT", "SPECIAL CARDS FOR YOUR DECK - DOES NOT REROLL", Pal.Blue, ShopSection.Vault, true,
                new Rectangle(24, 422, 776, 188));
            skillsShelf = new ShopShelf("SKILLS", "KEPT FOR THE WHOLE RUN", Pal.Purple, ShopSection.Skills, true,
                new Rectangle(816, 96, 440, 300));
            BuildShopPage();

            Controls.AddRange(new Control[] { titleLabel, subtitleLabel, rewardCard, toShopBtn });
            Controls.AddRange(shopPage);
            // the title is as wide as the window and would cover these
            foreach (Control c in new Control[] { shopCoinsLabel, multipliersBtn, levelsBtn }) c.BringToFront();
        }

        // -- building --------------------------------------------

        private void BuildRewardPage()
        {
            rewardCard.AccentColor = Pal.Gold;
            rewardCard.Bounds = new Rectangle(430, 136, 420, 440);
            Setup(rewardHeader, "REWARD", 24f, new Rectangle(20, 18, 380, 36), Pal.Gold, ContentAlignment.MiddleLeft);
            rewardCard.Controls.Add(rewardHeader);

            for (int i = 0; i < MaxRewardLines; i++)
            {
                var name = new PixelLabel();
                var coins = new PixelLabel();
                Setup(name, "", 14f, new Rectangle(20, 70 + i * 34, 290, 28), Pal.Cream, ContentAlignment.MiddleLeft);
                Setup(coins, "", 16f, new Rectangle(310, 70 + i * 34, 90, 28), Pal.Gold, ContentAlignment.MiddleRight);
                rewardNames.Add(name);
                rewardCoins.Add(coins);
                rewardCard.Controls.Add(name);
                rewardCard.Controls.Add(coins);
            }

            Setup(totalName, "TOTAL", 18f, new Rectangle(20, 260, 290, 32), Pal.Cream, ContentAlignment.MiddleLeft);
            Setup(totalCoins, "", 22f, new Rectangle(250, 260, 150, 32), Pal.Gold, ContentAlignment.MiddleRight);
            Setup(walletLabel, "", 28f, new Rectangle(20, 330, 380, 44), Pal.Gold, ContentAlignment.MiddleCenter);
            Setup(walletHint, "OVERWIN: +1 COIN PER 25% OVER THE GOAL", 12f, new Rectangle(20, 386, 380, 24), Pal.Muted, ContentAlignment.MiddleCenter);
            rewardCard.Controls.AddRange(new Control[] { totalName, totalCoins, walletLabel, walletHint });

            SetupBigButton(toShopBtn, "GO TO SHOP", Pal.Purple);
            toShopBtn.Click += (s, e) => ShowShopPage();
        }

        private void BuildShopPage()
        {
            Setup(shopCoinsLabel, "", 24f, new Rectangle(880, 30, 376, 48), Pal.Gold, ContentAlignment.MiddleRight);

            // reroll sits in the header of the rerollable shelf
            rerollBtn.Bounds = new Rectangle(itemsShelf.Width - 236, 10, 220, 44);
            rerollBtn.FaceColor = Pal.Orange;
            rerollBtn.FontPixelSize = 16f;
            rerollBtn.Hint = "R";
            rerollBtn.Click += (s, e) => Reroll();
            itemsShelf.Controls.Add(rerollBtn);
            rerollBtn.BringToFront();

            // pay to take a card out of your deck, the card is picked on the deck screen
            removePanel.AccentColor = Pal.Red;
            removePanel.Bounds = new Rectangle(816, 516, 440, 94);
            var removeHeader = new PixelLabel();
            Setup(removeHeader, "DECK", 16f, new Rectangle(18, 18, 100, 28), Pal.Red, ContentAlignment.MiddleLeft);
            Setup(deckSizeLabel, "", 12f, new Rectangle(18, 48, 100, 24), Pal.Cream, ContentAlignment.MiddleLeft);
            removeBtn.FaceColor = Pal.Red;
            removeBtn.FontPixelSize = 16f;
            removeBtn.Hint = "X";
            removeBtn.Bounds = new Rectangle(122, 16, 302, 62);
            removeBtn.Click += (s, e) => RequestRemoveCard();
            removePanel.Controls.AddRange(new Control[] { removeHeader, deckSizeLabel, removeBtn });

            // spin the wheel for a random upgrade
            roulettePanel.AccentColor = Pal.Orange;
            roulettePanel.Bounds = new Rectangle(816, 408, 440, 96);
            roulettePanel.Paint += (s, e) =>
                PixelAssets.DrawScaled(e.Graphics, PixelAssets.Load("roulette/icon.png"), 32, 16);
            rouletteBtn.FaceColor = Pal.Orange;
            rouletteBtn.FontPixelSize = 16f;
            rouletteBtn.Hint = "S";
            rouletteBtn.Text = "LUCKY ROULETTE";
            rouletteBtn.Bounds = new Rectangle(122, 17, 302, 62);
            rouletteBtn.Click += (s, e) => RouletteRequested?.Invoke(this, EventArgs.Empty);
            roulettePanel.Controls.Add(rouletteBtn);

            SetupTopButton(multipliersBtn, "MULTIPLIERS", "M", Pal.Purple, 24);
            multipliersBtn.Click += (s, e) => MultipliersRequested?.Invoke(this, EventArgs.Empty);
            SetupTopButton(levelsBtn, "LEVEL INFO", "N", Pal.Blue, 254);
            levelsBtn.Click += (s, e) => LevelsRequested?.Invoke(this, EventArgs.Empty);

            SetupBigButton(continueBtn, "NEXT LEVEL", Pal.Green);
            continueBtn.Top = 630;
            continueBtn.Click += (s, e) => Accept();

            foreach (ShopShelf shelf in Shelves)
                shelf.BuyClicked += (s, offer) => Buy(offer);

            shopPage = new Control[] { shopCoinsLabel, itemsShelf, vaultShelf, skillsShelf, roulettePanel, removePanel,
                multipliersBtn, levelsBtn, continueBtn };
        }

        private IEnumerable<ShopShelf> Shelves => new[] { itemsShelf, vaultShelf, skillsShelf };

        private static void SetupTopButton(PixelButton button, string text, string key, Color color, int x)
        {
            button.Text = text;
            button.FaceColor = color;
            button.FontPixelSize = 16f;
            button.Hint = key;
            button.Bounds = new Rectangle(x, 28, 220, 52);
        }

        private static void SetupBigButton(PixelButton button, string text, Color color)
        {
            button.Text = text;
            button.FaceColor = color;
            button.FontPixelSize = 22f;
            button.Hint = "ENTER";
            button.Bounds = new Rectangle(440, 600, 400, 72);
        }

        private static void Setup(PixelLabel label, string text, float size, Rectangle bounds, Color color, ContentAlignment align)
        {
            label.Text = text;
            label.FontPixelSize = size;
            label.Bounds = bounds;
            label.ForeColor = color;
            label.TextAlign = align;
        }

        // -- opening / closing ---------------------------------

        public void Open(Bitmap snapshot, RunState runState, string title, string subtitle, string continueText)
        {
            run = runState;
            SetBackdrop(snapshot);
            levelTitle = title;
            levelSubtitle = subtitle;
            continueBtn.Text = continueText;

            LevelReward reward = run.LastReward ?? new LevelReward();
            for (int i = 0; i < MaxRewardLines; i++)
            {
                bool used = i < reward.Lines.Count;
                rewardNames[i].Text = used ? reward.Lines[i].Label : "";
                rewardCoins[i].Text = used ? $"+{reward.Lines[i].Coins}" : "";
            }
            totalCoins.Text = $"+{reward.Total}";

            RefreshShop();
            ShowRewardPage();
            Visible = true;
            BringToFront();
        }

        public void Close() => Visible = false;

        // ENTER: reward page -> shop, shop -> next level
        public void Accept()
        {
            if (!Visible) return;
            if (!OnShopPage) ShowShopPage();
            else ContinueRequested?.Invoke(this, EventArgs.Empty);
        }

        // R key on the shop page
        public void Reroll()
        {
            if (!Visible || !OnShopPage || run == null || !run.Reroll()) return;
            RefreshShop();
            Purchased?.Invoke(this, EventArgs.Empty);
        }

        // X key on the shop page
        public void RequestRemoveCard()
        {
            if (Visible && OnShopPage && removeBtn.Enabled) RemoveCardRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ShowRewardPage()
        {
            titleLabel.Text = levelTitle;
            subtitleLabel.Text = levelSubtitle;
            subtitleLabel.Visible = true;
            rewardCard.Visible = toShopBtn.Visible = true;
            foreach (Control c in shopPage) c.Visible = false;
            toShopBtn.Focus();
        }

        private void ShowShopPage()
        {
            titleLabel.Text = "SHOP";
            subtitleLabel.Visible = false;
            rewardCard.Visible = toShopBtn.Visible = false;
            foreach (Control c in shopPage) c.Visible = true;
            continueBtn.Focus();
        }

        private void Buy(ShopOffer offer)
        {
            if (run == null || !run.Buy(offer)) return;
            RefreshShop();
            Purchased?.Invoke(this, EventArgs.Empty);
        }

        public void RefreshShop()
        {
            walletLabel.Text = $"COINS: {run.Coins}";
            shopCoinsLabel.Text = $"COINS: {run.Coins}";
            foreach (ShopShelf shelf in Shelves)
                shelf.Show(run);
            rerollBtn.Text = run.RerollCost == 0 ? "REROLL - FREE" : $"REROLL - {run.RerollCost}";
            rerollBtn.Enabled = run.CanReroll;
            deckSizeLabel.Text = $"{run.Deck.CardsLeft} CARDS";
            removeBtn.Text = run.DeckTooSmall ? "DECK TOO SMALL" : $"REMOVE A CARD - {run.RemoveCost}";
            removeBtn.Enabled = run.CanRemoveCard;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (shopPage == null) return; // still being built
            // keep everything centred if the window is not 1280 wide
            titleLabel.Width = subtitleLabel.Width = Width;
            rewardCard.Left = (Width - rewardCard.Width) / 2;
            toShopBtn.Left = (Width - toShopBtn.Width) / 2;
            // the shop page is laid out for 1280 wide: shift it as a whole
            int dx = (Width - 1280) / 2 - (itemsShelf.Left - 24);
            if (dx != 0)
                foreach (Control c in shopPage) c.Left += dx;
        }

        // -- painting --------------------------------------

        private void SetBackdrop(Bitmap snapshot)
        {
            backdrop?.Dispose();
            backdrop = snapshot;
            if (backdrop != null)
            {
                using (var g = Graphics.FromImage(backdrop))
                using (var dim = new SolidBrush(Color.FromArgb(235, 12, 10, 20)))
                    g.FillRectangle(dim, 0, 0, backdrop.Width, backdrop.Height);
            }
            Invalidate(true);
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

    // one shelf of the shop: a header with a tag ("REROLLABLE", "FIXED") and its slots
    public class ShopShelf : PixelPanel
    {
        private const int HeaderHeight = 62;
        private readonly ShopSection section;
        private readonly ShopSlot[] slots;
        private readonly string tag;
        private readonly PixelLabel tagLabel;

        public event EventHandler<ShopOffer> BuyClicked;

        public ShopShelf(string title, string tag, Color accent, ShopSection section, bool wideSlots, Rectangle bounds)
        {
            this.section = section;
            this.tag = tag;
            AccentColor = accent;
            Bounds = bounds;

            var titleLabel = new PixelLabel
            {
                Text = title, FontPixelSize = 20f, ForeColor = accent,
                Bounds = new Rectangle(18, 14, 300, 30)
            };
            tagLabel = new PixelLabel
            {
                Text = tag, FontPixelSize = 12f, ForeColor = Pal.Muted,
                Bounds = new Rectangle(18, 40, 420, 20)
            };
            Controls.Add(titleLabel);
            Controls.Add(tagLabel);

            // slots share the space under the header: side by side, or stacked when the shelf is narrow
            int count = Shop.SlotCount(section);
            slots = new ShopSlot[count];
            int areaW = Width - 32, areaH = Height - HeaderHeight - 16;
            bool stacked = wideSlots && Width < 600;
            for (int i = 0; i < count; i++)
            {
                Rectangle r;
                if (stacked)
                {
                    int h = (areaH - 10 * (count - 1)) / count;
                    r = new Rectangle(16, HeaderHeight + i * (h + 10), areaW, h);
                }
                else
                {
                    int w = (areaW - 12 * (count - 1)) / count;
                    r = new Rectangle(16 + i * (w + 12), HeaderHeight, w, areaH);
                }
                var slot = new ShopSlot(wideSlots) { Bounds = r };
                slot.BuyClicked += (s, e) => BuyClicked?.Invoke(this, ((ShopSlot)s).Offer);
                slots[i] = slot;
                Controls.Add(slot);
            }
        }

        public void Show(RunState run)
        {
            if (section == ShopSection.Items)
                tagLabel.Text = $"{tag} - YOUR SLOTS: {run.Items.Count}/{RunState.ItemSlots}";
            if (section == ShopSection.Skills)
                tagLabel.Text = $"{tag} - SKILL SLOTS: {run.Skills.Count}/{RunState.MaxSkills}";
            List<ShopOffer> offers = run.OffersIn(section).ToList();
            for (int i = 0; i < slots.Length; i++)
            {
                ShopOffer offer = i < offers.Count ? offers[i] : null;
                slots[i].Show(offer, run.CanBuy(offer), run.SlotsFullFor(offer));
            }
        }
    }

    // one shop slot: icon, name, two lines of text and a buy button with the price.
    // Tall slots are cards; wide slots have the icon on the left and the button under the text.
    // Without an offer it shows a locked "coming soon" slot.
    public class ShopSlot : PixelPanel
    {
        private readonly bool wide;
        private readonly PixelLabel iconLabel = new PixelLabel();
        private readonly PixelLabel nameLabel = new PixelLabel();
        private readonly PixelLabel line1Label = new PixelLabel();
        private readonly PixelLabel line2Label = new PixelLabel();
        private readonly PixelButton buyBtn = new PixelButton();

        public ShopOffer Offer { get; private set; }
        public event EventHandler BuyClicked;

        public ShopSlot(bool wide)
        {
            this.wide = wide;
            buyBtn.FontPixelSize = 14f;
            buyBtn.FaceColor = Pal.Green;
            buyBtn.Click += (s, e) => { if (buyBtn.Enabled) BuyClicked?.Invoke(this, EventArgs.Empty); };
            Controls.AddRange(new Control[] { iconLabel, nameLabel, line1Label, line2Label, buyBtn });
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (wide) LayoutWide();
            else LayoutTall();
        }

        private void LayoutTall()
        {
            int w = Width - 20;
            Place(iconLabel, 40f, new Rectangle(10, 14, w, 64), ContentAlignment.MiddleCenter);
            Place(nameLabel, 16f, new Rectangle(10, 90, w, 28), ContentAlignment.MiddleCenter);
            Place(line1Label, 12f, new Rectangle(10, 124, w, 22), ContentAlignment.MiddleCenter);
            Place(line2Label, 12f, new Rectangle(10, 146, w, 22), ContentAlignment.MiddleCenter);
            buyBtn.Bounds = new Rectangle(18, Height - 66, Width - 36, 50);
        }

        private void LayoutWide()
        {
            int textW = Width - 92 - 12;
            int top = (Height - 90) / 2;
            Place(iconLabel, 32f, new Rectangle(12, 0, 70, Height), ContentAlignment.MiddleCenter);
            Place(nameLabel, 16f, new Rectangle(92, top, textW, 20), ContentAlignment.MiddleLeft);
            Place(line1Label, 12f, new Rectangle(92, top + 20, textW, 18), ContentAlignment.MiddleLeft);
            Place(line2Label, 12f, new Rectangle(92, top + 37, textW, 18), ContentAlignment.MiddleLeft);
            buyBtn.Bounds = new Rectangle(92, top + 57, textW, 33);
        }

        private static void Place(PixelLabel label, float size, Rectangle bounds, ContentAlignment align)
        {
            label.FontPixelSize = size;
            label.Bounds = bounds;
            label.TextAlign = align;
        }

        public void Show(ShopOffer offer, bool canBuy, bool slotsFull)
        {
            Offer = offer;
            Invalidate(true); // the icon is painted on the slot itself
            if (offer == null)
            {
                AccentColor = Pal.PanelBorder;
                SetText("?", "COMING SOON", "NOTHING FOR SALE", "HERE YET.");
                iconLabel.ForeColor = Pal.Gray;
                nameLabel.ForeColor = Pal.Muted;
                buyBtn.Visible = false;
                return;
            }

            AccentColor = offer.Sold ? Pal.PanelBorder : Pal.Gold;
            SetText(offer.Item?.Icon != null || offer.Card != null ? "" : offer.Skill?.Symbol ?? "*", offer.Name, offer.Line1, offer.Line2);
            iconLabel.ForeColor = offer.Sold ? Pal.Gray : offer.Skill?.Color ?? Pal.Gold;
            nameLabel.ForeColor = offer.Sold ? Pal.Muted : Pal.Cream;
            buyBtn.Visible = true;
            buyBtn.Text = offer.Sold ? "SOLD" : slotsFull ? "SLOTS FULL" : $"BUY - {offer.Price}";
            buyBtn.Enabled = canBuy;
        }

        // pixel art of the item or the card, in the place of the icon label
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Card card = Offer?.Card;
            Image icon = card != null ? card.CardImage : Offer?.Item?.Icon;
            if (icon == null) return;
            int scale = card != null ? 1 : PixelAssets.Scale;
            Rectangle area = iconLabel.Bounds;
            int w = icon.Width * scale, h = icon.Height * scale;
            var rect = new Rectangle(area.X + (area.Width - w) / 2, area.Y + (area.Height - h) / 2, w, h);
            PixelAssets.PreparePixelGraphics(e.Graphics);
            if (card != null) CardArt.Draw(e.Graphics, card, rect.X, rect.Y, scale);
            else PixelAssets.DrawScaled(e.Graphics, icon, rect.X, rect.Y);
            if (Offer.Sold)
                using (var dim = new SolidBrush(Color.FromArgb(170, 30, 26, 44)))
                    e.Graphics.FillRectangle(dim, rect);
        }

        private void SetText(string icon, string name, string line1, string line2)
        {
            iconLabel.Text = icon;
            nameLabel.Text = name;
            line1Label.Text = line1;
            line2Label.Text = line2;
            line1Label.ForeColor = line2Label.ForeColor = Pal.Muted;
        }
    }
}
