using System;
using System.Collections.Generic;
using System.Reflection;
using CultAccess.Diagnostics;
using CultAccess.Util;
using CultAccess.Localization;
using HarmonyLib;
using Lamb.UI;
using Lamb.UI.Menus.PlayerMenu;
using Lamb.UI.PauseDetails;
using Rewired;
using src.UI.Items;
using UnityEngine.UI;

namespace CultAccess.UI
{
    /// <summary>Supplies names and live values for icon-only inventory/player-menu entries.</summary>
    internal static class InventoryMenuDescriber
    {
        private static readonly FieldInfo CurrencyItemsField = AccessTools.Field(
            typeof(InventoryMenu), "_currencies");
        private static readonly FieldInfo FoodItemsField = AccessTools.Field(
            typeof(InventoryMenu), "_food");
        private static readonly FieldInfo OtherItemsField = AccessTools.Field(
            typeof(InventoryMenu), "_items");

        internal static bool TryDescribe(Selectable selectable, out string description)
        {
            description = string.Empty;
            if (selectable == null) return false;

            // Not gated on InventoryMenu. The game reuses GenericInventoryItem in
            // UIItemSelectorOverlayController — the overlay a trade, an offering or a feeding
            // puts up — and requiring the menu sent those entries to the generic reader.
            // The menu is still resolved, because it is what supplies the category and
            // position, and because it is what makes the entry read-only.
            var inventory = selectable.GetComponentInParent<GenericInventoryItem>();
            if (inventory != null)
            {
                description = DescribeInventoryItem(
                    selectable.GetComponentInParent<InventoryMenu>(), inventory);
                return true;
            }

            var weapon = selectable.GetComponentInParent<WeaponItem>();
            if (weapon != null)
            {
                description = DescribeEquipment(
                    weapon.Type, "weapon", CurrentPlayer()?.currentWeaponLevel ?? 0);
                return true;
            }

            var curse = selectable.GetComponentInParent<CurseItem>();
            if (curse != null)
            {
                description = DescribeEquipment(
                    curse.Type, "curse", CurrentPlayer()?.currentCurseLevel ?? 0);
                return true;
            }

            var relic = selectable.GetComponentInParent<RelicPlayerMenuItem>();
            if (relic != null)
            {
                description = DescribeRelic(relic.Data, "inventory.role_relic");
                return true;
            }

            var activeRelic = selectable.GetComponentInParent<ActiveRelicItem>();
            if (activeRelic != null)
            {
                description = DescribeRelic(activeRelic.RelicData, "inventory.role_active_relic");
                return true;
            }

            var fleece = selectable.GetComponentInParent<FleeceItem>();
            if (fleece != null)
            {
                description = DescribeFleece();
                return true;
            }

            var crown = selectable.GetComponentInParent<CrownAbilityItem>();
            if (crown != null)
            {
                description = DescribeUpgrade(crown.Type);
                return true;
            }

            if (selectable.GetComponentInParent<TalismanPiecesItem>() != null)
            {
                var pieces = DataManager.Instance?.CurrentKeyPieces ?? 0;
                description = Strings.Format("inventory.talisman", pieces, 4);
                return true;
            }

            if (selectable.GetComponentInParent<DoctrineFragmentsItem>() != null)
            {
                var pieces = DataManager.Instance?.DoctrineCurrentCount ?? 0;
                description = DoctrineUpgradeSystem.TrySermonsStillAvailable()
                    ? Strings.Format("inventory.commandment_stone", pieces, 3)
                    : Strings.Get("inventory.commandment_stone_done");
                return true;
            }

            return false;
        }

        internal static bool TryDescribeContext(Selectable selectable, out string context)
        {
            context = string.Empty;
            if (selectable == null) return false;

            if (selectable.GetComponentInParent<InventoryMenu>() != null)
            {
                context = Strings.Format(
                    "inventory.context", PageLeftKey(), PageRightKey(), Key(39, "control.key_back"));
                return true;
            }

            if (selectable.GetComponentInParent<CharacterMenu>() != null)
            {
                context = Strings.Format(
                    "inventory.player_context", PageLeftKey(), PageRightKey(), Key(39, "control.key_back"));
                return true;
            }

            return false;
        }

        /// <summary>
        /// The inventory page as its three sections, each with how many kinds of thing it
        /// holds. Read from the same lists the entries' positions come from, so the counts
        /// agree with "item 1 of 3" on the entries themselves.
        /// </summary>
        internal static bool TryDescribePanel(UIMenuBase menu, out string description)
        {
            description = string.Empty;
            if (menu == null) return false;

            var inventory = menu as InventoryMenu ?? menu.GetComponentInChildren<InventoryMenu>(false);
            if (inventory == null) return false;

            var sections = new[]
            {
                Section(CurrencyItemsField, inventory, "inventory.currency"),
                Section(FoodItemsField, inventory, "inventory.food"),
                Section(OtherItemsField, inventory, "inventory.items"),
            };

            description = string.Join(". ", sections) + ".";
            return true;
        }

        private static string Section(FieldInfo field, InventoryMenu menu, string nameKey)
        {
            var name = Localization.Strings.Get(nameKey);
            var count = 0;
            try
            {
                count = (field?.GetValue(menu) as List<GenericInventoryItem>)?.Count ?? 0;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not count inventory section {nameKey}: {e.Message}");
            }

            if (count == 0) return Localization.Strings.Format("inventory.section_empty", name);
            if (count == 1) return Localization.Strings.Format("inventory.section_one", name);
            return Localization.Strings.Format("inventory.section_many", name, count);
        }

        /// <summary>
        /// <paramref name="menu"/> may be null: the same entry component is used by the item
        /// selector overlay, which has no <see cref="InventoryMenu"/> above it.
        ///
        /// "Read only" is said only for the real inventory menu, and that is the reason this
        /// takes a nullable menu rather than simply dropping the requirement. In the selector
        /// overlay the entry is the thing being chosen, so announcing it as read-only would
        /// tell the player the opposite of the truth.
        /// </summary>
        private static string DescribeInventoryItem(
            InventoryMenu menu, GenericInventoryItem item)
        {
            var name = ItemName(item.Type);
            string positionKey = null;
            var index = -1;
            var count = 0;

            if (menu != null)
            {
                if (TryPosition(CurrencyItemsField, menu, item, out index, out count))
                    positionKey = "inventory.position_currency";
                else if (TryPosition(FoodItemsField, menu, item, out index, out count))
                    positionKey = "inventory.position_food";
                else if (TryPosition(OtherItemsField, menu, item, out index, out count))
                    positionKey = "inventory.position_items";
            }
            else if (TrySelectorPosition(item, out index, out count))
            {
                positionKey = "inventory.position_choice";
            }

            var spoken = Strings.Format("inventory.item", name, item.Quantity);
            if (positionKey != null && index >= 0)
                spoken = Strings.Format("text.sentences", spoken, Strings.Format(positionKey, index + 1, count));
            if (menu != null)
                spoken = Strings.Format("text.sentences", spoken, Strings.Get("inventory.read_only"));
            return spoken;
        }

        /// <summary>
        /// Position within the item selector overlay, counted from its live children. The
        /// overlay keeps its entries in a private list, and the children are the same set in
        /// the same order without the reflection.
        /// </summary>
        private static bool TrySelectorPosition(
            GenericInventoryItem item, out int index, out int count)
        {
            index = -1;
            count = 0;

            var overlay = item.GetComponentInParent<UIItemSelectorOverlayController>();
            if (overlay == null) return false;

            var items = overlay.GetComponentsInChildren<GenericInventoryItem>(false);
            if (items == null) return false;

            index = Array.IndexOf(items, item);
            count = items.Length;
            return index >= 0;
        }

        private static string DescribeEquipment(EquipmentType type, string kind, int level)
        {
            if (type == EquipmentType.None) return Strings.Get($"inventory.no_{kind}");
            var role = Strings.Get($"inventory.role_{kind}");
            try
            {
                var data = EquipmentManager.GetEquipmentData(type);
                var name = CleanOrFallback(data?.GetLocalisedTitle(), type.ToString());
                var description = RichText.Clean(data?.GetLocalisedDescription());
                var spoken = level > 0
                    ? Strings.Format("inventory.named_role_level", name, role, level)
                    : Strings.Format("inventory.named_role", name, role);
                return WithEffect(spoken, description);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not describe equipped {kind}: {e.Message}");
                return Strings.Format("inventory.named_role", RichText.Humanise(type.ToString()), role);
            }
        }

        private static string DescribeRelic(RelicData data, string roleKey)
        {
            if (data == null) return Strings.Get("inventory.no_relic");
            var role = Strings.Get(roleKey);
            try
            {
                var name = CleanOrFallback(
                    RelicData.GetTitleLocalisation(data.RelicType), data.RelicType.ToString());
                var effect = RichText.Clean(
                    RelicData.GetDescriptionLocalisation(data.RelicType));
                return WithEffect(Strings.Format("inventory.named_role", name, role), effect);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not describe player relic: {e.Message}");
                return Strings.Format(
                    "inventory.named_role", RichText.Humanise(data.RelicType.ToString()), role);
            }
        }

        private static string DescribeFleece()
        {
            var fleece = DataManager.Instance?.PlayerFleece ?? 0;
            var role = Strings.Get("inventory.role_fleece");
            try
            {
                var name = CleanOrFallback(
                    FleeceSelectionMenu.LocalisedName(fleece.ToString()),
                    Strings.Format("inventory.fleece_number", fleece));
                var effect = RichText.Clean(
                    FleeceSelectionMenu.LocalisedDescription(fleece.ToString()));
                return WithEffect(Strings.Format("inventory.named_role", name, role), effect);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not describe equipped fleece: {e.Message}");
                return Strings.Format(
                    "inventory.named_role", Strings.Format("inventory.fleece_number", fleece), role);
            }
        }

        private static string DescribeUpgrade(UpgradeSystem.Type type)
        {
            var role = Strings.Get("inventory.role_crown");
            try
            {
                var name = CleanOrFallback(UpgradeSystem.GetLocalizedName(type), type.ToString());
                var effect = RichText.Clean(UpgradeSystem.GetLocalizedDescription(type));
                var state = Strings.Get(UpgradeSystem.GetUnlocked(type) ? "control.unlocked" : "control.locked");
                return WithEffect(Strings.Format("inventory.named_role_state", name, role, state), effect);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not describe player upgrade: {e.Message}");
                return Strings.Format("inventory.named_role", RichText.Humanise(type.ToString()), role);
            }
        }

        private static string WithEffect(string spoken, string effect) =>
            effect.Length == 0 ? spoken : Strings.Format("text.sentences", spoken, effect);

        private static bool TryPosition(
            FieldInfo field, InventoryMenu menu, GenericInventoryItem target,
            out int index, out int count)
        {
            index = -1;
            count = 0;
            try
            {
                var items = field?.GetValue(menu) as List<GenericInventoryItem>;
                if (items == null || !items.Contains(target)) return false;
                index = items.IndexOf(target);
                count = items.Count;
                return true;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not read inventory item position: {e.Message}");
                return false;
            }
        }

        private static PlayerFarming CurrentPlayer() =>
            CharacterMenu.OpeningPlayerFarming != null
                ? CharacterMenu.OpeningPlayerFarming
                : PlayerFarming.Instance;

        private static string ItemName(InventoryItem.ITEM_TYPE type) =>
            Localization.GameNames.Item(type);

        private static string PageLeftKey() => Key(43, "control.key_page_left");

        private static string PageRightKey() => Key(44, "control.key_page_right");

        /// <summary>The bound key's name, or a word for the action when nothing is bound.</summary>
        private static string Key(int action, string fallbackKey)
        {
            var key = BindingDump.KeyboardBindingsForAction(action);
            return key.Length > 0 ? key : Strings.Get(fallbackKey);
        }

        private static string CleanOrFallback(string value, string fallback)
        {
            var clean = RichText.Clean(value);
            return clean.Length > 0 ? clean : RichText.Humanise(fallback);
        }
    }
}
