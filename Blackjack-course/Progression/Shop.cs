using System.Collections.Generic;
using System.Linq;

namespace Blackjack_course
{
    // the shelves of the shop
    public enum ShopSection
    {
        Items,    // rerollable: the REROLL button replaces these
        Chips,    // special chips to lay on a bet. Fixed: stays the same for the whole shop visit
        Vault,    // special cards for your deck, fixed too
        Skills,   // active skills and passives you keep for the whole run: fixed too, stronger
    }

    // something for sale in the shop between levels.
    public class ShopOffer
    {
        public ShopSection Section { get; set; }
        public Item Item { get; set; } // goes into an item slot when bought, null for other offers
        public SpecialChip Chip { get; set; } // goes into the chip rack when bought, null for other offers
        public Card Card { get; set; } // goes into your deck when bought, null for other offers
        public Skill Skill { get; set; } // kept for the whole run, null for other offers
        public int Copies { get; set; } // how many of the card or chip you get
        public string Name { get; set; }
        public string Line1 { get; set; } = "";
        public string Line2 { get; set; } = "";
        public int Price { get; set; }
        public bool Sold { get; set; }
    }

    public static class Shop
    {
        // how many slots each shelf shows; empty ones say "coming soon"
        public static int SlotCount(ShopSection section) => section == ShopSection.Items ? 3 : 2;

        // the first reroll in a shop costs this, every next one +1 (back to this after each level)
        public const int RerollBaseCost = 2;

        // the first removed card in a shop costs this, every next one +1 (back to this after each level)
        public const int RemoveBaseCost = 2;

        // everything the shop sells to this run after a level
        public static List<ShopOffer> RollOffers(RunState run)
        {
            return RollSection(ShopSection.Items, run)
                .Concat(RollSection(ShopSection.Chips, run))
                .Concat(RollSection(ShopSection.Vault, run))
                .Concat(RollSection(ShopSection.Skills, run))
                .ToList();
        }

        // new offers for one shelf
        public static List<ShopOffer> RollSection(ShopSection section, RunState run)
        {
            if (section == ShopSection.Chips) return RollChips(SlotCount(section));
            if (section == ShopSection.Vault) return RollCards(SlotCount(section));
            if (section == ShopSection.Skills) return RollSkills(SlotCount(section), run);

            return ItemCatalog.Pick(SlotCount(section)).Select(item => new ShopOffer
            {
                Section = section,
                Item = item,
                Name = item.Name,
                Line1 = $"LAST CARD {item.Symbol}",
                Line2 = "ONE USE",
                Price = item.Price
            }).ToList();
        }

        private static List<ShopOffer> RollSkills(int count, RunState run)
        {
            return SkillCatalog.Pick(count, run).Select(skill => new ShopOffer
            {
                Section = ShopSection.Skills,
                Skill = skill,
                Name = skill.Name,
                Line1 = skill.Description,
                Line2 = skill.UsageText,
                Price = skill.Price
            }).ToList();
        }

        private static List<ShopOffer> RollChips(int count)
        {
            return ChipCatalog.Pick(count).Select(chip => new ShopOffer
            {
                Section = ShopSection.Chips,
                Chip = chip,
                Copies = chip.Copies,
                Name = $"{chip.Name} CHIP",
                Line1 = chip.Description,
                Line2 = $"{chip.Copies} CHIPS, ONE PER BET",
                Price = chip.Price
            }).ToList();
        }

        private static List<ShopOffer> RollCards(int count)
        {
            return CardCatalog.Pick(count).Select(kind =>
            {
                Card card = kind.RollCard();
                return new ShopOffer
                {
                    Section = ShopSection.Vault,
                    Card = card,
                    Copies = kind.Copies,
                    Name = card.Title,
                    Line1 = kind.Effect.Description,
                    Line2 = $"ADDS {kind.Copies} COPIES TO YOUR DECK",
                    Price = kind.Price
                };
            }).ToList();
        }
    }
}
