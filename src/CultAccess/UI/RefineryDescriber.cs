using System;
using System.Collections.Generic;
using CultAccess.Localization;
using CultAccess.Util;
using HarmonyLib;
using Lamb.UI;
using Lamb.UI.RefineryMenu;
using UnityEngine.UI;

namespace CultAccess.UI
{
    /// <summary>
    /// The Refinery, where raw materials are turned into refined ones.
    ///
    /// Focus already reaches every tile — `RefineryItem` owns an `MMButton` and implements
    /// `ISelectHandler` — and reads the item's name. Everything that decides the choice is
    /// beside it in pictures: what it costs, whether you can afford it, how many it makes, and
    /// whether it is already queued. A row that says "Gold" and nothing else is a list of
    /// names to guess between.
    ///
    /// **Built from the item, not from the card.** `RefineryInfoCard.Configure` derives every
    /// field it shows from `config.Type` and `config.Variant` through `Structures_Refinery`,
    /// so the same numbers are available here without depending on the card existing, being
    /// open, or having finished populating. That is the same call `CultPageDescriber` makes for
    /// the cult statistics and for the same reason: a value read from a label can be stale or
    /// half-animated, and one read from the source cannot.
    ///
    /// The cost is spoken **against what the player is holding** — "2 Bones, you have 5" —
    /// because "cannot afford" on its own tells you to leave without telling you what to go and
    /// get.
    /// </summary>
    internal static class RefineryDescriber
    {
        private static readonly AccessTools.FieldRef<RefineryItem, bool> QueuedRef =
            BoolField<RefineryItem>("_queued");

        private static readonly AccessTools.FieldRef<RefineryItem, bool> FirstQueuedRef =
            BoolField<RefineryItem>("_firstQueuedResource");

        private static readonly AccessTools.FieldRef<RefineryItem, Image> ProgressRingRef =
            ImageField("_progressRing");

        private static readonly AccessTools.FieldRef<UIRefineryMenuController, StructuresData>
            StructureInfoRef = StructureField();

        private static bool _reportedFailure;

        /// <summary>One tile: what it makes, what it costs, and whether you can make it.</summary>
        internal static bool TryDescribe(Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            var item = selectable.GetComponentInParent<RefineryItem>();
            if (item == null) item = selectable.GetComponent<RefineryItem>();
            if (item == null) return false;

            try
            {
                var parts = new List<string>(5) { ItemName(item.Type) };

                var amount = Structures_Refinery.GetAmount(item.Type);
                if (amount > 1) parts.Add(Strings.Format("refinery.makes", amount));

                var queued = QueuedRef != null && QueuedRef(item);
                if (queued)
                {
                    parts.Add(QueuedState(item));
                }
                else
                {
                    var cost = Cost(item);
                    if (cost.Length > 0) parts.Add(cost);
                    if (!item.CanAfford) parts.Add(Strings.Get("refinery.cannot_afford"));
                }

                description = string.Join(", ", parts.ToArray());
                Plugin.Log.LogInfo(
                    $"[refinery] item={item.Type} variant={item.Variant} " +
                    $"canAfford={item.CanAfford} queued={queued} amount={amount} " +
                    $"spoken=\"{description}\"");
                return true;
            }
            catch (Exception e)
            {
                Report(e);
                return false;
            }
        }

        /// <summary>
        /// The queue, on the panel key: how full it is and what is in it. The screen shows this
        /// as a row of icons and a counter, and the counter is the only part that is text.
        /// </summary>
        internal static bool TryDescribePanel(UIMenuBase menu, out string description)
        {
            description = null;
            if (!(menu is UIRefineryMenuController controller)) return false;

            try
            {
                var info = StructureInfoRef == null ? null : StructureInfoRef(controller);
                var queued = info?.QueuedResources;

                if (queued == null || queued.Count == 0)
                {
                    description = Strings.Get("refinery.queue_empty");
                }
                else
                {
                    var names = new List<string>(queued.Count);
                    foreach (var type in queued) names.Add(ItemName(type));

                    description = Strings.Format(
                        "refinery.queue", queued.Count, string.Join(", ", names.ToArray()));
                }

                Plugin.Log.LogInfo($"[refinery] panel spoken=\"{description}\"");
                return true;
            }
            catch (Exception e)
            {
                Report(e);
                return false;
            }
        }

        /// <summary>
        /// Whether this tile is the one currently being worked on, and how far along it is.
        /// Only the first item in the queue refines; the rest are waiting, and the ring that
        /// says which is which is a fill with no text.
        /// </summary>
        private static string QueuedState(RefineryItem item)
        {
            var first = FirstQueuedRef != null && FirstQueuedRef(item);
            if (!first) return Strings.Get("refinery.queued");

            var ring = ProgressRingRef?.Invoke(item);
            if (ring == null) return Strings.Get("refinery.refining");

            var percent = UnityEngine.Mathf.RoundToInt(
                UnityEngine.Mathf.Clamp01(ring.fillAmount) * 100f);
            return Strings.Format("refinery.refining_progress", percent);
        }

        /// <summary>
        /// Each ingredient with the amount needed and the amount held. Both halves matter: the
        /// first says what the recipe wants, the second says how far off you are.
        /// </summary>
        private static string Cost(RefineryItem item)
        {
            var costs = Structures_Refinery.GetCost(item.Type, item.Variant);
            if (costs == null || costs.Count == 0) return string.Empty;

            var parts = new List<string>(costs.Count);
            foreach (var cost in costs)
            {
                if (cost == null) continue;

                var held = Inventory.GetItemQuantity((int)cost.CostItem);
                parts.Add(Strings.Format(
                    "refinery.ingredient", cost.CostValue, ItemName(cost.CostItem), held));
            }

            return parts.Count == 0
                ? string.Empty
                : Strings.Format("refinery.costs", string.Join(", ", parts.ToArray()));
        }

        /// <summary>
        /// The game's own name where it has one usable, humanised from the enum where it does
        /// not. The same guard the item notifications use — a missing localisation key comes
        /// back as the key itself, which reads as gibberish.
        /// </summary>
        private static string ItemName(InventoryItem.ITEM_TYPE type)
        {
            var localized = InventoryItem.LocalizedName(type);
            return RichText.IsUsableLocalization(localized, $"Inventory/{type}")
                ? RichText.Clean(localized)
                : RichText.Humanise(type.ToString());
        }

        private static AccessTools.FieldRef<T, bool> BoolField<T>(string name)
        {
            try
            {
                return AccessTools.FieldRefAccess<T, bool>(name);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[refinery] field {name} not found: {e.Message}");
                return null;
            }
        }

        private static AccessTools.FieldRef<RefineryItem, Image> ImageField(string name)
        {
            try
            {
                return AccessTools.FieldRefAccess<RefineryItem, Image>(name);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[refinery] field {name} not found: {e.Message}");
                return null;
            }
        }

        private static AccessTools.FieldRef<UIRefineryMenuController, StructuresData>
            StructureField()
        {
            try
            {
                return AccessTools.FieldRefAccess<UIRefineryMenuController, StructuresData>(
                    "_structureInfo");
            }
            catch (Exception e)
            {
                // Costs the queue summary and nothing else; the tiles still read.
                Plugin.Log.LogWarning($"[refinery] structure info not found: {e.Message}");
                return null;
            }
        }

        private static void Report(Exception e)
        {
            if (_reportedFailure) return;

            _reportedFailure = true;
            Plugin.Log.LogWarning($"Could not read the refinery: {e.Message}");
        }
    }
}
