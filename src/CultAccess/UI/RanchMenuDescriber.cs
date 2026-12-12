using System;
using System.Collections.Generic;
using System.Reflection;
using CultAccess.Localization;
using CultAccess.Status;
using CultAccess.Util;
using HarmonyLib;
using Lamb.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CultAccess.UI
{
    /// <summary>
    /// Woolhaven's ranch menus. Read from the game's code (1.5.26.1060), not yet heard in game.
    ///
    /// Two kinds of tile:
    /// - <c>RanchSelectItem</c> subclasses (<c>RanchMenuItem</c> in the ranch overview and the
    ///   select and sacrifice lists, <c>RanchMatingMenuItem</c> in the mating menu). Name, age,
    ///   harvest and meat are text; hunger and adoration are bars; the animal is a rendered
    ///   rig. A slot with no animal shows an "empty" picture. The overview puts animals past
    ///   the ranch's capacity in a separate container, <c>overCapacityContent</c>.
    /// - <c>RanchAssignMenuItem</c>, an animal kind and how many you own, drawn as an icon and
    ///   a number, with a padlock when you have none and the slot is disabled.
    /// </summary>
    internal static class RanchMenuDescriber
    {
        private static readonly FieldInfo OverCapacityField =
            AccessTools.Field(typeof(UIRanchMenuController), "overCapacityContent");
        private static readonly FieldInfo AssignLockField =
            AccessTools.Field(typeof(RanchAssignMenuItem), "lockObject");

        internal static bool TryDescribe(Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            var item = selectable.GetComponentInParent<RanchSelectItem>();
            if (item != null)
            {
                description = DescribeAnimal(item);
                return true;
            }

            var assign = selectable.GetComponentInParent<RanchAssignMenuItem>();
            if (assign != null)
            {
                description = DescribeAssign(assign);
                return true;
            }

            return false;
        }

        private static string DescribeAnimal(RanchSelectItem item)
        {
            var animal = item.AnimalInfo;
            var position = Position(item.transform, typeof(RanchSelectItem));
            if (animal == null)
                return Join(Strings.Get("ranch.empty_slot"), position);

            try
            {
                var name = Text(item, "animalName");
                if (name.Length == 0) name = AnimalStatus.Name(animal);

                var sentences = new List<string>(6)
                {
                    Strings.Format("animal.name_level", name, animal.Level),
                };

                var warnings = AnimalStatus.Warnings(animal);
                if (warnings.Length > 0) sentences.Add(warnings);
                if (OverCapacity(item)) sentences.Add(Strings.Get("ranch.over_capacity"));
                sentences.Add(AnimalStatus.Details(animal));

                var harvest = Text(item, "harvestItem");
                var meat = Text(item, "sacrificeItem");
                if (harvest.Length > 0 && meat.Length > 0)
                    sentences.Add(Strings.Format("ranch.yields", harvest, meat));

                if (animal.IsFavouriteFoodRevealed)
                    sentences.Add(Strings.Format("ranch.favourite_food", GameNames.Item(animal.FavouriteFood)));

                if (item.Button != null && !item.Button.Confirmable)
                    sentences.Add(Strings.Get("control.unavailable"));
                if (position.Length > 0) sentences.Add(position);

                var spoken = string.Join(". ", sentences.ToArray());
                Plugin.Log.LogInfo(
                    $"[ranch] focus item={item.GetType().Name} type={animal.Type} " +
                    $"satiation={animal.Satiation:0} adoration={animal.Adoration:0} spoken=\"{spoken}\"");
                return spoken;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[ranch] could not describe an animal: {e.Message}");
                return Join(AnimalStatus.Name(animal), position);
            }
        }

        private static string DescribeAssign(RanchAssignMenuItem item)
        {
            var name = GameNames.Item(item.AnimalType);
            var owned = 0;
            try
            {
                owned = Inventory.GetItemQuantity(item.AnimalType);
            }
            catch (Exception)
            {
                // Spoken as none owned.
            }

            var locked = AssignLockField?.GetValue(item) is Image padlock && padlock != null &&
                         padlock.gameObject.activeSelf;
            var state = locked
                ? Strings.Format("ranch.assign_locked", name)
                : owned > 0
                    ? Strings.Format("ranch.assign_owned", name, owned)
                    : Strings.Format("ranch.assign_none", name);

            return Join(state, Position(item.transform, typeof(RanchAssignMenuItem)));
        }

        private static bool OverCapacity(RanchSelectItem item)
        {
            var menu = item.GetComponentInParent<UIRanchMenuController>();
            if (menu == null || OverCapacityField == null) return false;

            return OverCapacityField.GetValue(menu) is RectTransform container && container != null &&
                   item.transform.IsChildOf(container);
        }

        /// <summary>A private text field on the tile, cleaned. Empty when absent or hidden.</summary>
        private static string Text(Component item, string field)
        {
            var info = AccessTools.Field(item.GetType(), field);
            if (!(info?.GetValue(item) is TMP_Text text) || text == null || !text.gameObject.activeInHierarchy)
                return string.Empty;

            return RichText.Clean(text.text);
        }

        /// <summary>Place among the active tiles of the same kind beside it.</summary>
        private static string Position(Transform tile, Type kind)
        {
            var parent = tile.parent;
            if (parent == null) return string.Empty;

            var index = -1;
            var count = 0;
            for (var i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (!child.gameObject.activeInHierarchy || child.GetComponent(kind) == null) continue;
                if (child == tile) index = count;
                count++;
            }

            return index < 0 ? string.Empty : Strings.Format("ranch.position", index + 1, count);
        }

        private static string Join(string first, string second) =>
            second.Length == 0 ? first : Strings.Format("text.sentences", first, second);
    }
}
