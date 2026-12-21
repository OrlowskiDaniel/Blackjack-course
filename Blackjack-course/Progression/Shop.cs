using System.Collections.Generic;
using System.Linq;

namespace Blackjack_course
{
    // the shelves of the shop
    public enum ShopSection
    {
        Items,    // rerollable: the REROLL button replaces these
        Vault,    // fixed: stays the same for the whole shop visit
        Passives, // special passives: fixed too, rarer and stronger
    }

    // something for sale in the shop between levels.
    // Items, passives, multipliers and hand effects will be built on this later.
    public class ShopOffer
    {
        public ShopSection Section { get; set; }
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

        // everything the shop sells after a level of this stage
        public static List<ShopOffer> RollOffers(Stage stage)
        {
            return RollSection(ShopSection.Items, stage)
                .Concat(RollSection(ShopSection.Vault, stage))
                .Concat(RollSection(ShopSection.Passives, stage))
                .ToList();
        }

        // new offers for one shelf. Empty for now: the item catalog comes next.
        public static List<ShopOffer> RollSection(ShopSection section, Stage stage)
        {
            return new List<ShopOffer>();
        }
    }
}
