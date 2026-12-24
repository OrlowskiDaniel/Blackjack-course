using System.Collections.Generic;
using System.Linq;

namespace Blackjack_course
{
    // the shelves of the shop
    public enum ShopSection
    {
        Items,    // rerollable: the REROLL button replaces these
        Vault,    // special cards for your deck. Fixed: stays the same for the whole shop visit
        Passives, // special passives: fixed too, rarer and stronger
    }

    // something for sale in the shop between levels.
    // Passives, multipliers and hand effects will be built on this later.
    public class ShopOffer
    {
        public ShopSection Section { get; set; }
        public Item Item { get; set; } // goes into an item slot when bought, null for other offers
        public Card Card { get; set; } // goes into your deck when bought, null for other offers
        public int Copies { get; set; } // how many of the card you get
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

        // everything the shop sells after a level of this stage
        public static List<ShopOffer> RollOffers(Stage stage)
        {
            return RollSection(ShopSection.Items, stage)
                .Concat(RollSection(ShopSection.Vault, stage))
                .Concat(RollSection(ShopSection.Passives, stage))
                .ToList();
        }

        // new offers for one shelf. The passives shelf is still empty
        public static List<ShopOffer> RollSection(ShopSection section, Stage stage)
        {
            if (section == ShopSection.Vault) return RollCards(SlotCount(section));
            if (section != ShopSection.Items) return new List<ShopOffer>();

            return ItemCatalog.Pick(SlotCount(section)).Select(item => new ShopOffer
            {
                Section = section,
                Item = item,
                Name = item.Name,
                Line1 = $"YOUR LAST CARD {item.Symbol}",
                Line2 = "ONE USE",
                Price = item.Price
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
