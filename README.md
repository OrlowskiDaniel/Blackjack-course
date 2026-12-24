
```
 ________  ___       ________  ________  ___  __          ___  ________  ________  ___  __       
|\   __  \|\  \     |\   __  \|\   ____\|\  \|\  \       |\  \|\   __  \|\   ____\|\  \|\  \     
\ \  \|\ /\ \  \    \ \  \|\  \ \  \___|\ \  \/  /|_     \ \  \ \  \|\  \ \  \___|\ \  \/  /|_   
 \ \   __  \ \  \    \ \   __  \ \  \    \ \   ___  \  __ \ \  \ \   __  \ \  \    \ \   ___  \  
  \ \  \|\  \ \  \____\ \  \ \  \ \  \____\ \  \\ \  \|\  \\_\  \ \  \ \  \ \  \____\ \  \\ \  \ 
   \ \_______\ \_______\ \__\ \__\ \_______\ \__\\ \__\ \________\ \__\ \__\ \_______\ \__\\ \__\
    \|_______|\|_______|\|__|\|__|\|_______|\|__| \|__|\|________|\|__|\|__|\|_______|\|__| \|__|
                                                                                                 
                                                                                                 
                                                                                                 
 ________  ___  _____ ______   ___  ___  ___       ________  _________  ________  ________       
|\   ____\|\  \|\   _ \  _   \|\  \|\  \|\  \     |\   __  \|\___   ___\\   __  \|\   __  \      
\ \  \___|\ \  \ \  \\\__\ \  \ \  \\\  \ \  \    \ \  \|\  \|___ \  \_\ \  \|\  \ \  \|\  \     
 \ \_____  \ \  \ \  \\|__| \  \ \  \\\  \ \  \    \ \   __  \   \ \  \ \ \  \\\  \ \   _  _\    
  \|____|\  \ \  \ \  \    \ \  \ \  \\\  \ \  \____\ \  \ \  \   \ \  \ \ \  \\\  \ \  \\  \|   
    ____\_\  \ \__\ \__\    \ \__\ \_______\ \_______\ \__\ \__\   \ \__\ \ \_______\ \__\\ _\   
   |\_________\|__|\|__|     \|__|\|_______|\|_______|\|__|\|__|    \|__|  \|_______|\|__|\|__|  
   \|_________|                                                                                  
                                                                                                 
```
## Blackjack Dealer Simulator
A Windows Forms training application built in C# that simulates a casino blackjack table from the dealer's perspective. Designed to help new casino dealers learn procedure, card handling, and payout rules in a low-pressure environment before working a real table.

## Purpose
Most blackjack training focuses on player strategy. This simulator flips that — the user plays the role of the dealer. Automatic players make decisions using basic strategy while the dealer trainee controls the pace of the game: dealing cards, deciding when to hit or stand on their own hand, and observing how payouts resolve.

## Features

- Two game modes: Dealer Training (automatic players, user controls the dealer) and Solo Blackjack (user plays against the dealer)
- Basic strategy AI in Dealer Training - players hit below 17 and stand on 17+
- Configurable shoe - choose between 1 and 8 decks
- Configurable player count in Dealer Training - 1 to 3 players at the table
- Automatic payout resolution - wins 2×, pushes 1×, and losses 0×
- How to Play reference - in-app image guide accessible from the main menu and the pause menu
- Pause menu - MENU button in the top-right corner or ESC: resume, rules, table settings, new game (asks before resetting your run), main menu, quit
- Keyboard shortcuts - H hit, S stand, 1-3 use item, SPACE deal / place bet / skip the countdown, D deck, ESC menu
- Visible deck - the deck lies on the table and gets thinner as cards are drawn; click it (or press D) to see how many of each card are left. Face-down cards still count as unseen, so the deck never gives away the dealer's hole card
- Pixel-art look - cards, chips, table background, logo and font generated with PixelLab, drawn crisp at 2x
- Every card is shown - hands fan out as cards are dealt (with a slide-in animation), the dealer's hole card stays face down during your turn in Solo mode
- Chip betting in Solo Blackjack - click $1 / $5 / $25 / $100 / $500 chips to build your bet, bets show as chip stacks on the table
- Round results - WIN / PUSH / LOSE / BUST badges with the amount won or lost, plus a money animation (floating +$ / -$, coins bursting out on a win, the lost bet dropping away on a loss, the bank counting to its new amount)
- Special hands in Run Mode - blackjack x1.5, 21 x1.25, five cards x2, flush x1.5, 777 x3 multiply the win and stack with each other; push returns the bet x1. The values live in Progression/SpecialHands.cs and can be buffed during a run
- Item slots in Run Mode - buy single-use items in the shop and keep up to 3 of them between levels. On your turn, click a slot (or press 1 / 2 / 3) to change the value of your last card by +1 to +3 or -1 to -3; the slot shows your new total first, and an item that would bust you can't be used. Items, prices and icons live in Progression/Items.cs
- Test panel that lives in testing branch - a separate testing window for verifying core class logic (Deck, Shoe, Hand, Dealer, Player)


## Project structure
Blackjack-course/
├── Forms/
│   ├── Form1.cs (with its designer and resource files)
│   └── HowToPlayForm.cs (with its designer and resource files)
├── Models/
│   ├── Card.cs
│   ├── Dealer.cs
│   ├── Deck.cs
│   ├── Hand.cs
│   ├── Player.cs
│   ├── Shoe.cs
│   └── Table.cs
├── UI/
│   ├── PixelAssets.cs (asset loading, palette, drawing helpers)
│   ├── PixelControls.cs (pixel buttons, panels, labels, steppers, countdown bar, chips, log)
│   ├── ItemSlots.cs (item slots on the table in run mode)
│   ├── DeckView.cs (deck on the table and the "cards left" screen)
│   ├── PauseMenu.cs (in-game menu overlay and "are you sure?" box)
│   └── SeatView.cs (a seat: cards, hand value, bet chips, result badge)
├── Properties/ (application settings and embedded resources)
├── Resources/
│   ├── cards/
│   ├── chips/
│   ├── items/ (item icons)
│   ├── ui/ (table background, logo, pixel font)
│   ├── gamescreenbg.png
│   └── how_to_play_blackjack.png
├── App.config
├── Program.cs
└── Blackjack-course.csproj

## How to run
Requirements

Windows 10 or later
Visual Studio 2022
.NET Framework (Windows Forms)

### Steps

- Clone or download the repository
- Open Blackjack_course.sln in Visual Studio 2022
- Ensure all images in Resources/ have Copy to Output Directory set to Copy always in the file properties
- Press F5 to build and run


## Game flow
Choose Dealer Training or Solo Blackjack from the Play menu.

Dealer Training: players place fixed bets, the dealer deals two cards to everyone, automatic players follow basic strategy, then the user controls the dealer's hand with Hit or Stand.

Solo Blackjack: the player and the dealer each get their first card face up. The player picks chips (no time limit) and presses Place Bet, which deals the second cards (the dealer's second card face down). From there the player chooses Hit or Stand as normal, the dealer then hits below 17 and the round resolves automatically. Running out of chips offers a new run.

After a round resolves, the result stays on the table for a short countdown (about 2 seconds, press SPACE or click the bar to skip it) and then the next round starts. In Dealer Training you can also press Deal straight away to start and deal the next round. Deck and player settings are in the pause menu and apply when a new game starts.

## Card naming convention
Card images must follow this exact format:
- {Rank}_of_{Suit}.png
- Examples: Two_of_Spades.png, Ace_of_Hearts.png, King_of_Diamonds.png
- Rank names match the Rank enum: Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King, Ace
- Suit names match the Suit enum: Spades, Hearts, Diamonds, Clubs

## Blackjack rules implemented
- Cards values 2–10, Jack/Queen/King = 10, Ace = 11 or 1
- BustTotal exceeds 21
- Dealer must hit below 17
- Natural blackjack Ace + face card on first two cards (detected, not yet paid at 3:2)
- PushEqual returns the bet Win
- Player total beats dealer - pays 2× betLose
- Player total below dealer - bet lost

## Testing panel
Switch to testing branch. Launch the test panel from the main menu. Each button runs an isolated test and prints pass/fail results to the log console.

## Known limitations and future improvements:

- Blackjack pays 1:1 instead of the standard casino 3:2
- Only two card PictureBoxes per player - third cards from hits are not displayed
- No split or double-down actions
- Fixed bet amount per round (no variable betting)


## Built with

C# / .NET Framework
Windows Forms (WinForms)
Visual Studio 2022
