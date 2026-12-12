using System;
using CultAccess.Diagnostics;
using CultAccess.Speech;
using CultAccess.Util;
using CultAccess.Localization;
using HarmonyLib;
using Lamb.UI.KitchenMenu;
using UnityEngine.UI;

namespace CultAccess.UI
{
    /// <summary>
    /// Makes the cooking bar and tailor timing wheel observable. The game's Auto Cook
    /// and Auto Craft settings remain player-controlled; when they are off, a short
    /// non-verbal cue marks the same success region the visual tracker enters.
    /// </summary>
    [HarmonyPatch]
    internal static class MinigameAnnouncer
    {
        private sealed class ResultState
        {
            public string ItemName;
        }

        /// <summary>
        /// Included in the first focus utterance so a player learns the timing mode before
        /// activating Cook/Craft and still has the option to leave for Accessibility settings.
        /// </summary>
        internal static bool TryDescribeMenuContext(
            Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            if (selectable.GetComponentInParent<UICookingFireMenuController>() != null)
            {
                description = SettingsManager.Settings.Accessibility.AutoCook
                    ? Strings.Get("cooking.menu_auto")
                    : Strings.Format("cooking.menu_manual", InteractKey());
                return true;
            }

            if (selectable.GetComponentInParent<UITailorMenuController>() != null)
            {
                description = SettingsManager.Settings.Accessibility.AutoCraft
                    ? Strings.Get("crafting.menu_auto")
                    : Strings.Format("crafting.menu_manual", InteractKey());
                return true;
            }

            return false;
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(UICookingMinigameOverlayController),
            nameof(UICookingMinigameOverlayController.Initialise))]
        private static void AfterCookingInitialised(
            UICookingMinigameOverlayController __instance, StructuresData StructureInfo)
        {
            if (!Plugin.SpeechEnabled.Value || StructureInfo?.QueuedMeals == null ||
                StructureInfo.QueuedMeals.Count == 0)
                return;

            var count = StructureInfo.QueuedMeals.Count;
            var current = GameNames.Item(StructureInfo.QueuedMeals[0].MealType);
            var meals = Strings.Plural("cooking.count_one", "cooking.count_many", count);
            var spoken = SettingsManager.Settings.Accessibility.AutoCook
                ? Strings.Format("cooking.started_auto", meals, current)
                : Strings.Format("cooking.started_manual", meals, current, InteractKey());
            Plugin.Log.LogInfo(
                $"[cooking] started count={count} auto={SettingsManager.Settings.Accessibility.AutoCook} " +
                $"item=\"{current}\"");
            Speaker.Say(spoken, SpeechPriority.Now);
        }

        [HarmonyPostfix]
        [HarmonyPatch(
            typeof(UITailorMinigameOverlayController),
            nameof(UITailorMinigameOverlayController.Initialise))]
        private static void AfterTailoringInitialised(
            UITailorMinigameOverlayController __instance, StructuresData StructureInfo)
        {
            if (!Plugin.SpeechEnabled.Value || StructureInfo?.QueuedClothings == null ||
                StructureInfo.QueuedClothings.Count == 0)
                return;

            var count = StructureInfo.QueuedClothings.Count;
            var current = ClothingName(StructureInfo.QueuedClothings[0].ClothingType);
            var items = Strings.Plural("crafting.count_one", "crafting.count_many", count);
            var spoken = SettingsManager.Settings.Accessibility.AutoCraft
                ? Strings.Format("crafting.started_auto", items, current)
                : Strings.Format("crafting.started_manual", items, current, InteractKey());
            Plugin.Log.LogInfo(
                $"[crafting] started count={count} auto={SettingsManager.Settings.Accessibility.AutoCraft} " +
                $"item=\"{current}\"");
            Speaker.Say(spoken, SpeechPriority.Now);
        }

        // --- Authoritative result hooks ----------------------------------------------

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Interaction_Kitchen), "OnCook")]
        private static void BeforeCookSuccess(
            Interaction_Kitchen __instance, out ResultState __state)
            => __state = CaptureCookingResult(__instance);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Interaction_Kitchen), "OnCook")]
        private static void AfterCookSuccess(
            Interaction_Kitchen __instance, ResultState __state)
            => AnnounceCookingResult(
                __instance, Strings.Format("cooking.cooked", __state?.ItemName ?? Strings.Get("cooking.a_meal")));

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Interaction_Kitchen), "OnUnderCook")]
        private static void BeforeUnderCook(
            Interaction_Kitchen __instance, out ResultState __state)
            => __state = CaptureCookingResult(__instance);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Interaction_Kitchen), "OnUnderCook")]
        private static void AfterUnderCook(
            Interaction_Kitchen __instance, ResultState __state)
            => AnnounceCookingResult(
                __instance,
                Strings.Format(
                    "cooking.undercooked", __state?.ItemName ?? Strings.Get("cooking.a_meal"), BurnedMeal()));

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Interaction_Kitchen), "OnBurn")]
        private static void BeforeBurn(
            Interaction_Kitchen __instance, out ResultState __state)
            => __state = CaptureCookingResult(__instance);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Interaction_Kitchen), "OnBurn")]
        private static void AfterBurn(
            Interaction_Kitchen __instance, ResultState __state)
            => AnnounceCookingResult(
                __instance,
                Strings.Format("cooking.burned", __state?.ItemName ?? Strings.Get("cooking.a_meal"), BurnedMeal()));

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Interaction_Tailor), "OnCook")]
        private static void BeforeCraftSuccess(
            Interaction_Tailor __instance, out ResultState __state)
            => __state = CaptureTailorResult(__instance);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Interaction_Tailor), "OnCook")]
        private static void AfterCraftSuccess(
            Interaction_Tailor __instance, ResultState __state)
            => AnnounceTailorResult(
                __instance,
                Strings.Format("crafting.crafted", __state?.ItemName ?? Strings.Get("crafting.a_clothing")));

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Interaction_Tailor), "OnBurn")]
        private static void BeforeCraftFailure(
            Interaction_Tailor __instance, out ResultState __state)
            => __state = CaptureTailorResult(__instance);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Interaction_Tailor), "OnBurn")]
        private static void AfterCraftFailure(
            Interaction_Tailor __instance, ResultState __state)
            => AnnounceTailorResult(
                __instance,
                Strings.Format("crafting.failed", __state?.ItemName ?? Strings.Get("crafting.a_clothing")));

        private static ResultState CaptureCookingResult(Interaction_Kitchen kitchen)
        {
            try
            {
                var queue = kitchen?.StructureInfo?.QueuedMeals;
                if (queue != null && queue.Count > 0)
                    return new ResultState { ItemName = GameNames.Item(queue[0].MealType) };
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not capture cooking result: {e.Message}");
            }

            return new ResultState { ItemName = Strings.Get("cooking.a_meal") };
        }

        private static ResultState CaptureTailorResult(Interaction_Tailor tailor)
        {
            try
            {
                var queue = tailor?.Brain?.Data?.QueuedClothings;
                if (queue != null && queue.Count > 0)
                    return new ResultState { ItemName = ClothingName(queue[0].ClothingType) };
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not capture crafting result: {e.Message}");
            }

            return new ResultState { ItemName = Strings.Get("crafting.a_clothing") };
        }

        private static void AnnounceCookingResult(
            Interaction_Kitchen kitchen, string result)
        {
            if (!Plugin.SpeechEnabled.Value) return;

            var remaining = CookingRemaining(kitchen);
            Plugin.Log.LogInfo($"[cooking] result=\"{result}\" {remaining.Log}");
            Speaker.Say(Strings.Format("minigame.result", result, remaining.Spoken), SpeechPriority.Queued);
        }

        private static void AnnounceTailorResult(
            Interaction_Tailor tailor, string result)
        {
            if (!Plugin.SpeechEnabled.Value) return;

            var remaining = TailorRemaining(tailor);
            Plugin.Log.LogInfo($"[crafting] result=\"{result}\" {remaining.Log}");
            Speaker.Say(Strings.Format("minigame.result", result, remaining.Spoken), SpeechPriority.Queued);
        }

        private static (string Spoken, string Log) CookingRemaining(
            Interaction_Kitchen kitchen)
        {
            try
            {
                var queue = kitchen?.StructureInfo?.QueuedMeals;
                var count = queue?.Count ?? 0;
                if (count <= 0) return (Strings.Get("cooking.complete"), "remaining=0");

                var next = GameNames.Item(queue[0].MealType);
                return (Strings.Format(
                        "cooking.remaining", Strings.Plural("cooking.count_one", "cooking.count_many", count), next),
                    $"remaining={count} next=\"{next}\"");
            }
            catch
            {
                return (Strings.Get("cooking.finished_one"), "remaining=unknown");
            }
        }

        private static (string Spoken, string Log) TailorRemaining(
            Interaction_Tailor tailor)
        {
            try
            {
                var queue = tailor?.Brain?.Data?.QueuedClothings;
                var count = queue?.Count ?? 0;
                if (count <= 0) return (Strings.Get("crafting.complete"), "remaining=0");

                var next = ClothingName(queue[0].ClothingType);
                return (Strings.Format(
                        "crafting.remaining", Strings.Plural("crafting.count_one", "crafting.count_many", count), next),
                    $"remaining={count} next=\"{next}\"");
            }
            catch
            {
                return (Strings.Get("crafting.finished_one"), "remaining=unknown");
            }
        }

        private static string BurnedMeal() => GameNames.Item(InventoryItem.ITEM_TYPE.MEAL_BURNED);

        private static string ClothingName(FollowerClothingType type)
        {
            var localized = TailorManager.LocalizedName(type);
            return RichText.IsUsableLocalization(localized, $"Clothing/{type}/Name")
                ? RichText.Clean(localized)
                : RichText.Humanise(type.ToString());
        }

        private static string InteractKey()
        {
            const int interactAction = 9;
            var key = BindingDump.KeyboardBindingsForAction(interactAction);
            return key.Length > 0 ? key : Strings.Get("control.key_interact");
        }
    }
}
