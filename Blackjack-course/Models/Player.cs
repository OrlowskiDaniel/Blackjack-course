using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blackjack_course
{
    // how the last round ended for a player (shown as a badge on the table)
    public enum RoundResult { None, Win, Push, Lose, Bust }

    public class Player
    {
        public List<Hand> Hands { get; private set; } = new List<Hand>();
        public int Chips { get; private set; }
        public bool AllowedPlay { get; set; }
        public int CurrentBet { get; private set; }
        public RoundResult LastResult { get; set; } = RoundResult.None;
        // special hands that counted last round (blackjack, 21, push...), empty if none
        public List<SpecialHandStat> LastSpecials { get; set; } = new List<SpecialHandStat>();
        public int LastCoins { get; set; } // shop coins earned by special cards and chips last round
        public int LastNet { get; private set; } // chips won (+) or lost (-) last round

        public Player(int chips)
        {
            Chips = chips;
            AllowedPlay = true;
            Hands.Add(new Hand()); // every player starts with one hand
        }

        // basic strategy: hit everything below 17, stand on 17+
        public bool ShouldHit()
        {
            return Hands[0].Total < 17;
        }

        public void PlaceBet(int amount)
        {
            // math min keeps us from betting more chips than we have
            int bet = Math.Min(amount, Chips);
            CurrentBet = bet;
            Chips -= bet; // chips are held until round is over
        }

        // multiplier: 2.0 = win, 1.0 = push (get back), 0.0 = lose, below 0 = lose more than the bet
        public void ResolveBet(float multiplier)
        {
            // (int) is an explicit cast — converts float to int, drops the decimal
            // have to change it only if I want to add complex rules like double down, split, insurance, etc. for now it's just a simple win/lose/push multiplier
            // rounding first keeps float noise (209.99999) from costing a chip
            int payout = (int)Math.Round((double)CurrentBet * multiplier, 2);
            payout = Math.Max(payout, -Chips); // never lose more than you have
            LastNet = payout - CurrentBet;
            Chips += payout;
            CurrentBet = 0;
        }

        public void Reset()
        {
            AllowedPlay = true;
            CurrentBet = 0;
            LastResult = RoundResult.None;
            LastNet = 0;
            LastCoins = 0;
            LastSpecials = new List<SpecialHandStat>();
            foreach (Hand h in Hands) h.Reset();
        }
    }
}