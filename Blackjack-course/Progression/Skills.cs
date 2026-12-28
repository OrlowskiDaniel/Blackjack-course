using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Blackjack_course
{
    // something from the skills shelf of the shop. Unlike an item it is never used up:
    // you keep it for the rest of the run.
    public abstract class Skill
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; } // one line for the shop
        public string Symbol { get; protected set; }      // short text in the place of an icon
        public Color Color { get; protected set; }
        public int Price { get; protected set; }

        // second line in the shop, says how the skill works
        public abstract string UsageText { get; }

        // false = the shop doesn't sell it to this run (already owned, no free slot, useless now)
        public abstract bool CanOffer(RunState run);
    }

    // a skill with a button on the table: use it during your turn, it is ready again next round.
    // A new active skill = a new subclass that says what Use does.
    public abstract class ActiveSkill : Skill
    {
        public string ShortText { get; protected set; } // fits the slot on the table

        public override string UsageText => "USE IT ONCE EVERY ROUND";

        public override bool CanOffer(RunState run) => !run.SkillSlotsFull && run.Skills.All(s => s.Skill.Name != Name);

        // only during your own turn, skills can add their own rule
        public virtual bool CanUse(Table table) =>
            table.IsSoloMode && !table.Rules.NoExtras && table.State == GameState.PlayerTurns;

        // does the effect and returns the text for the log
        public abstract string Use(Table table);
    }

    public class NudgeSkill : ActiveSkill
    {
        private const int Amount = 1;

        public NudgeSkill()
        {
            Name = "NUDGE"; Price = 6; Symbol = "+1"; Color = Pal.Green;
            Description = "YOUR LAST CARD IS WORTH 1 MORE";
            ShortText = "+1 LAST CARD";
        }

        public override bool CanUse(Table table) => base.CanUse(table) && table.CanChangeLastCard(Amount);
        public override string Use(Table table) => table.ChangeLastCard(Amount);
    }

    public class PeekSkill : ActiveSkill
    {
        public PeekSkill()
        {
            Name = "PEEK"; Price = 5; Symbol = "?"; Color = Pal.Blue;
            Description = "TURN THE DEALER'S HIDDEN CARD";
            ShortText = "SEE HIDDEN CARD";
        }

        public override bool CanUse(Table table) => base.CanUse(table) && !table.HoleCardRevealed;
        public override string Use(Table table) => table.RevealHoleCard();
    }

    public class RedrawSkill : ActiveSkill
    {
        public RedrawSkill()
        {
            Name = "REDRAW"; Price = 6; Symbol = "R"; Color = Pal.Orange;
            Description = "SWAP YOUR LAST CARD FOR A NEW ONE";
            ShortText = "SWAP LAST CARD";
        }

        public override string Use(Table table) => table.RedrawLastCard();
    }

    public class BurnSkill : ActiveSkill
    {
        public BurnSkill()
        {
            Name = "BURN"; Price = 6; Symbol = "B"; Color = Pal.Red;
            Description = "SWAP THE DEALER'S OPEN CARD";
            ShortText = "SWAP DEALER CARD";
        }

        public override string Use(Table table) => table.RedrawDealerCard();
    }

    public class ResetSkill : ActiveSkill
    {
        public ResetSkill()
        {
            Name = "RESET"; Price = 8; Symbol = "2"; Color = Pal.Purple;
            Description = "SWAP YOUR HAND FOR TWO NEW CARDS";
            ShortText = "TWO NEW CARDS";
        }

        public override string Use(Table table) => table.RedrawHand();
    }

    // a skill that always works and has no button. The same one can be bought again in a later
    // shop and adds up, except when Unique.
    public class PassiveSkill : Skill
    {
        public float WinBonus { get; }              // added to the multiplier of every win
        public SpecialHand? BuffedHand { get; }     // this special hand gets HandBonus on its multiplier
        public float HandBonus { get; }
        public int ExtraSkillUses { get; }          // every active skill can be used this much more per round
        public int FreeRerolls { get; }             // free rerolls in every shop
        public bool Unique { get; }

        public override string UsageText => Unique ? "ALWAYS ON" : "ALWAYS ON, ADDS UP";

        public PassiveSkill(string name, string description, string symbol, Color color, int price,
            float winBonus = 0f, SpecialHand? buffedHand = null, float handBonus = 0f,
            int extraSkillUses = 0, int freeRerolls = 0, bool unique = false)
        {
            Name = name;
            Description = description;
            Symbol = symbol;
            Color = color;
            Price = price;
            WinBonus = winBonus;
            BuffedHand = buffedHand;
            HandBonus = handBonus;
            ExtraSkillUses = extraSkillUses;
            FreeRerolls = freeRerolls;
            Unique = unique;
        }

        public override bool CanOffer(RunState run)
        {
            if (Unique && run.Passives.Contains(this)) return false;
            // extra uses do nothing without an active skill
            return ExtraSkillUses == 0 || run.Skills.Count > 0;
        }
    }

    // an active skill the player owns, with the uses that are left this round
    public class SkillSlot
    {
        public ActiveSkill Skill { get; }
        public int UsesLeft { get; private set; }

        public SkillSlot(ActiveSkill skill, int uses)
        {
            Skill = skill;
            UsesLeft = uses;
        }

        public void Recharge(int uses) => UsesLeft = uses;

        public bool CanUse(Table table) => UsesLeft > 0 && Skill.CanUse(table);

        public string Use(Table table)
        {
            if (!CanUse(table)) return "";
            UsesLeft--;
            return Skill.Use(table);
        }
    }

    // every skill the shop can sell. Balancing: edit the values and prices here
    // (prices of active skills are in their own class above)
    public static class SkillCatalog
    {
        private static readonly List<Skill> all = new List<Skill>
        {
            new NudgeSkill(),
            new PeekSkill(),
            new RedrawSkill(),
            new BurnSkill(),
            new ResetSkill(),

            new PassiveSkill("HIGH STAKES", "+X0.25 ON EVERY WIN", "X", Pal.Gold, 6, winBonus: 0.25f),
            new PassiveSkill("NATURAL", "BLACKJACK PAYS +X0.5", "BJ", Pal.Gold, 5,
                buffedHand: SpecialHand.Blackjack, handBonus: 0.5f),
            new PassiveSkill("PERFECT", "21 PAYS +X0.5", "21", Pal.Green, 5,
                buffedHand: SpecialHand.TwentyOne, handBonus: 0.5f),
            new PassiveSkill("PAINTER", "FLUSH PAYS +X0.5", "F", Pal.Blue, 4,
                buffedHand: SpecialHand.Flush, handBonus: 0.5f),
            new PassiveSkill("RECHARGE", "+1 USE PER ROUND FOR ALL SKILLS", "+1", Pal.Purple, 8,
                extraSkillUses: 1, unique: true),
            new PassiveSkill("REGULAR", "+1 FREE REROLL IN EVERY SHOP", "R", Pal.Orange, 4, freeRerolls: 1),
        };

        // one active skill first when there is one to sell, the rest are random passives
        public static List<Skill> Pick(int count, RunState run)
        {
            List<Skill> pool = all.Where(s => s.CanOffer(run)).OrderBy(s => Deck.RandomBelow(1000000)).ToList();
            return pool.OfType<ActiveSkill>().Take(1)
                .Concat(pool.OfType<PassiveSkill>().Cast<Skill>())
                .Take(count).ToList();
        }
    }
}
