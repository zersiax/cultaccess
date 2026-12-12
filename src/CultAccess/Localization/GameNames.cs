using System;
using CultAccess.Util;

namespace CultAccess.Localization
{
    /// <summary>
    /// The game's own display names for items and structures. The generic name tables are
    /// wrong for one family of things: cooked meals.
    ///
    /// The cooking menu names a meal from <c>CookingData/&lt;type&gt;/Name</c> ("Basic Berry
    /// Bowl"). The <c>Structures/</c> term for the same meal lying on the ground is a
    /// developer placeholder that reads as "MEAL BERRIES", and the <c>Inventory/</c> term is
    /// missing altogether, so the icon cleaner fell back to the sprite's own name and an
    /// objective came out as "Cook a Meal Meal Berries". Both were heard in a player's log in
    /// December 2026. Asking the cooking table first for anything that is a meal gives every
    /// path the name the cooking menu already uses.
    /// </summary>
    internal static class GameNames
    {
        /// <summary>The item's name, or a humanised type name when the game has none.</summary>
        internal static string Item(InventoryItem.ITEM_TYPE type) =>
            ItemOrNull(type) ?? RichText.Humanise(type.ToString());

        /// <summary>The item's name, or null when the game has no usable one.</summary>
        internal static string ItemOrNull(InventoryItem.ITEM_TYPE type)
        {
            var meal = MealOrNull(type);
            if (meal != null) return meal;

            try
            {
                var localized = InventoryItem.LocalizedName(type);
                return RichText.IsUsableLocalization(localized, $"Inventory/{type}")
                    ? RichText.Clean(localized)
                    : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>A structure's name. Meals on the ground are named as the meal.</summary>
        internal static string Structure(StructureBrain.TYPES type)
        {
            try
            {
                var meal = MealOrNull(CookingData.GetMealFromStructureType(type));
                if (meal != null) return meal;

                var raw = StructuresData.LocalizedName(type);
                if (RichText.IsUsableLocalization(raw, $"Structures/{type}"))
                    return RichText.Clean(raw);
            }
            catch (Exception)
            {
                // A gap in the game's tables is not worth an exception in a name.
            }

            return RichText.Humanise(type.ToString());
        }

        /// <summary>
        /// Every cooked meal's item type starts with MEAL, and only meals have a cooking-table
        /// name, so nothing else is looked up there.
        /// </summary>
        private static string MealOrNull(InventoryItem.ITEM_TYPE type)
        {
            if (type == InventoryItem.ITEM_TYPE.NONE) return null;
            if (!type.ToString().StartsWith("MEAL", StringComparison.Ordinal)) return null;

            try
            {
                var localized = CookingData.GetLocalizedName(type);
                return RichText.IsUsableLocalization(localized, $"CookingData/{type}/Name")
                    ? RichText.Clean(localized)
                    : null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
