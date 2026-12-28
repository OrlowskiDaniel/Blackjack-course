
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
- Keyboard shortcuts - H hit, S stand, 1-3 use item, 4-7 lay a special chip on the bet, Q / W / E use skill, SPACE deal / place bet / skip the countdown, D deck, M multipliers, N next level, ESC menu
- Visible deck - the deck lies on the table and gets thinner as cards are drawn; click it (or press D) to see how many of each card are left. Face-down cards still count as unseen, so the deck never gives away the dealer's hole card
- Pixel-art look - cards, chips, table background, logo and font generated with PixelLab, drawn crisp at 2x
- Every card is shown - hands fan out as cards are dealt (with a slide-in animation), the dealer's hole card stays face down during your turn in Solo mode
- Chip betting in Solo Blackjack - click $1 / $5 / $25 / $100 / $500 chips to build your bet, bets show as chip stacks on the table
- Round results - WIN / PUSH / LOSE / BUST badges with the amount won or lost, plus a money animation (floating +$ / -$, coins bursting out on a win, the lost bet dropping away on a loss, the bank counting to its new amount)
- Stages in Run Mode - a run has 8 stages of two normal levels and one special level. The goals of stage 1 to 3 are set by hand, after that every stage asks 4 times more. Numbers live in Progression/StageCatalog.cs
- Random special levels in Run Mode - every run picks 8 of these 10 rules in a random order, one per stage:

  | Special level | Rule | From stage |
  | --- | --- | --- |
  | THE IRON RULE | pushes count as losses | 1 |
  | BLIND DEAL | your first card is face down while you bet | 1 |
  | PLAIN TABLE | special hands pay nothing extra | 1 |
  | HIGH ROLLER | bet at least a quarter of your chips | 1 |
  | ONE MORE CARD | only one hit per hand | 1 |
  | EMPTY POCKETS | no items, skills or special chips | 2 |
  | TABLE LIMIT | bet at most a quarter of your chips | 2 |
  | THE GREEDY HOUSE | the dealer hits until 18 and the open card is hidden while you bet | 3 |
  | LOAN SHARK | a loss costs half your bet extra | 3 |
  | SHORT NIGHT | 2 hands less | 3 |

  Rules live in Progression/SpecialRules.cs. Every rule has its own background (Resources/backgrounds) and its own moving effect on the felt, such as embers, fog, snow, falling coins or a shark fin. The effects speed up for a moment when a hand ends and wait while a menu is open. They live in UI/ParticleEffects.cs
- Endless mode - after stage 8 you can go on or return to the main menu. The first endless stage asks 6 times more, and that factor itself grows by half every stage. Special levels are DOUBLE TROUBLE: two random rules at once, with the effects of both. Big amounts are shown short ($1.25M) and the betting chips get bigger with your bank
- Special hands in Run Mode - blackjack x1.5, 21 x1.25, five cards x2, flush x1.5, 777 x3 multiply the win and stack with each other; push returns the bet x1. The values live in Progression/SpecialHands.cs and can be buffed during a run
- Multipliers and next level buttons in Run Mode - on the table and in the shop. MULTIPLIERS (M) lists every multiplier of the run with its current value, NEXT LEVEL (N, called LEVEL INFO in the shop) shows the 3 levels of the stage: cleared levels, where you are, and the goal and special rule of the ones that are coming. After a special level it shows the next stage
- Special chips in Run Mode - the shop sells 2 kinds after every level, the rack on the table holds 4 kinds. While you bet, click a chip (or press 4 / 5 / 6 / 7) to lay it on your bet, one per hand; again or CLEAR takes it off. The chip is used up when the bet is placed:

  | Chip | Effect | Price | Chips |
  | --- | --- | --- | --- |
  | DOUBLE | a win pays x2 | 4 | 2 |
  | INSURANCE | your whole bet comes back if you lose | 4 | 2 |
  | COIN | +3 shop coins if you win | 3 | 2 |
  | TIE | a tie counts as a win, also in THE IRON RULE | 3 | 3 |
  | DEVIL | a win pays x3, a loss costs double (never more than you have) | 4 | 2 |
  | TIME | the hand doesn't count for the hand limit | 3 | 2 |

  Chips and prices live in Progression/SpecialChips.cs
- Game room in Run Mode - a button (or G) in the shop opens three games that cost coins. Every next game of the same kind in one shop costs 1 more:

  | Game | Upgrades | How it works | First price |
  | --- | --- | --- | --- |
  | LUCKY ROULETTE | a stat | always gives a random upgrade, see below | 3 |
  | HIGHER OR LOWER | a card you own | pick 1 of 3 cards from your deck and guess if the next card is higher or lower. 1 / 2 / 3 right turns it into a SHIELD / GOLD / WILD card. Take the prize any time, a wrong guess loses it | 3 |
  | DICE TABLE | an item you own | roll two dice: 2-5 breaks the item, 6-8 gives it 1 more use, 9-12 gives 2 more (5 uses at most) | 2 |

  The rules live in Progression/HighLow.cs and Progression/ItemDice.cs
- Lucky roulette in Run Mode - spin the wheel in the game room to upgrade a random stat for the rest of the run: blackjack, 21, 5 cards or flush +x0.25, 777 +x0.5, push +x0.1, every win +x0.1, or luck. Every point of luck gives a 10% chance that a spin counts double. The first spin costs 3 coins, every next one in the same shop 1 more. Pockets and prices live in Progression/Roulette.cs
- Item slots in Run Mode - buy single-use items in the shop and keep up to 3 of them between levels. On your turn, click a slot (or press 1 / 2 / 3) to change the value of your last card by +1 to +3 or -1 to -3; the slot shows your new total first, and an item that would bust you can't be used. Items, prices and icons live in Progression/Items.cs
- Special cards in Run Mode - the shop's card vault sells 2 random special cards after every level. They go into your deck for the rest of the run and only work in your hand, not the dealer's (except the trap):

  | Card | Effect | Price | Copies |
  | --- | --- | --- | --- |
  | GOLD | a win pays x2 | 5 | 3 |
  | COIN | +1 shop coin when you win | 4 | 3 |
  | SHIELD | you lose only half your bet | 4 | 3 |
  | WILD | worth 1 to 11, whatever is best for you | 7 | 2 |
  | TRAP | worth 5 more when the dealer has it, can make the dealer bust | 5 | 3 |
  | FEATHER | worth 0, a safe card on the way to 5 CARDS | 3 | 3 |

  Special cards have a coloured frame and a tag; point at one on the deck screen to read what it does. Cards, prices and copies live in Progression/SpecialCards.cs
- Skills in Run Mode - the shop's skills shelf sells 2 skills after every level: one active skill and one passive (two passives when your 3 skill slots are full). You keep them for the rest of the run. Click an active skill or press Q / W / E during your turn, it is ready again every round:

  | Active skill | Effect | Price |
  | --- | --- | --- |
  | NUDGE | your last card is worth 1 more, never busts you | 6 |
  | PEEK | shows the dealer's hidden card | 5 |
  | REDRAW | swaps your last card for a new one, which can bust you | 6 |
  | BURN | swaps the dealer's open card | 6 |
  | RESET | swaps your whole hand for two new cards | 8 |

  Passives are always on. All except RECHARGE can be bought again in a later shop and add up:

  | Passive | Effect | Price |
  | --- | --- | --- |
  | HIGH STAKES | +x0.25 on every win | 6 |
  | NATURAL | blackjack pays +x0.5 | 5 |
  | PERFECT | 21 pays +x0.5 | 5 |
  | PAINTER | flush pays +x0.5 | 4 |
  | RECHARGE | every active skill has 1 more use per round (only sold when you own one) | 8 |
  | REGULAR | 1 free reroll in every shop | 4 |

  Skills and prices live in Progression/Skills.cs
- Removing cards in Run Mode - pay coins in the shop (button or X) and click a card to take it out of your deck. The first one costs 2, every next one in the same shop 1 more, and the deck can't go below 30 cards. In Run Mode the shoe holds 2 copies of your deck, so a card you buy or remove changes both
- Test panel that lives in testing branch - a separate testing window for verifying core class logic (Deck, Shoe, Hand, Dealer, Player)


## Project structure

```text
Blackjack-course/
├── Forms/
│   ├── Form1.cs          # with its designer and resource files
│   └── HowToPlayForm.cs  # with its designer and resource files
├── Models/
│   ├── Card.cs
│   ├── CardEffect.cs     # what a special card does
│   ├── Dealer.cs
│   ├── Deck.cs
│   ├── Hand.cs
│   ├── Money.cs          # short text for big amounts
│   ├── Player.cs
│   ├── Shoe.cs
│   └── Table.cs
├── UI/
│   ├── PixelAssets.cs    # asset loading, palette, drawing helpers
│   ├── PixelControls.cs  # pixel buttons, panels, labels, steppers, countdown bar, chips, log
│   ├── ParticleEffects.cs # moving effects of the special levels
│   ├── EffectPanel.cs    # plays them on the felt between the controls
│   ├── CardArt.cs        # frame and tag of special cards
│   ├── ChipRack.cs       # special chips on the table in run mode
│   ├── ItemSlots.cs      # item slots on the table in run mode
│   ├── SkillSlots.cs     # active skills on the table in run mode
│   ├── OverlayScreen.cs  # base of the windows that open over the table
│   ├── RunScreens.cs     # multipliers and next level windows
│   ├── RouletteScreen.cs # the roulette wheel in the game room
│   ├── GameRoomScreen.cs # pick a game in the shop
│   ├── HighLowScreen.cs  # higher or lower
│   ├── DiceScreen.cs     # dice table
│   ├── DeckView.cs       # deck on the table and the "cards left" screen
│   ├── PauseMenu.cs      # in-game menu overlay and "are you sure?" box
│   └── SeatView.cs       # a seat: cards, hand value, bet chips, result badge
├── Properties/           # application settings and embedded resources
├── Resources/
│   ├── backgrounds/      # tables of the special levels
│   ├── cards/
│   ├── chips/            # special chips are in chips/special
│   ├── items/            # item icons
│   ├── roulette/         # roulette wheel and icon
│   ├── ui/               # table background, logo, pixel font
│   ├── gamescreenbg.png
│   └── how_to_play_blackjack.png
├── App.config
├── Program.cs
└── Blackjack-course.csproj
```

## How to run

### Requirements

- Windows 10 or later
- Visual Studio 2022
- .NET Framework (Windows Forms)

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

- C# / .NET Framework
- Windows Forms (WinForms)
- Visual Studio 2022
