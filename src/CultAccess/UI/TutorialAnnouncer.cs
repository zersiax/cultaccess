using System;
using System.Collections;
using System.Collections.Generic;
using CultAccess.Diagnostics;
using CultAccess.Speech;
using CultAccess.Util;
using HarmonyLib;
using Rewired;
using TMPro;
using UnityEngine;
using src.UI.InfoCards;
using src.UI.Overlays.TutorialOverlay;

namespace CultAccess.UI
{
    /// <summary>
    /// Reads the page that the tutorial card has actually configured. Tutorial overlays
    /// reuse one menu while swapping their body text, so a conventional menu-open reader
    /// can only ever observe the first page.
    /// </summary>
    [HarmonyPatch]
    internal static class TutorialAnnouncer
    {
        private static readonly AccessTools.FieldRef<TutorialInfoCard, TextMeshProUGUI> HeaderRef =
            AccessTools.FieldRefAccess<TutorialInfoCard, TextMeshProUGUI>("_header");

        private static readonly AccessTools.FieldRef<TutorialInfoCard, TextMeshProUGUI> DescriptionRef =
            AccessTools.FieldRefAccess<TutorialInfoCard, TextMeshProUGUI>("_description");

        private static readonly AccessTools.FieldRef<TutorialInfoCard, TextMeshProUGUI> BodyRef =
            AccessTools.FieldRefAccess<TutorialInfoCard, TextMeshProUGUI>("_tutorialBody");

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UITutorialOverlayController), "OnShowCompleted")]
        private static void AfterTutorialShown(UITutorialOverlayController __instance)
        {
            if (__instance == null || !Plugin.SpeechEnabled.Value) return;

            var card = __instance.GetComponentInChildren<TutorialInfoCard>(true);
            Announce(card);
        }

        /// <summary>
        /// The first combat rooms use a bespoke, textless control prompt instead of the
        /// tutorial-card system above. It freezes scaled game time, then waits for a held
        /// dodge input (or silently times out after three seconds). Announce at Play rather
        /// than trying to scrape the icon: this is the point at which the prompt has taken
        /// control, and action 16 gives us the player's live binding.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIDodgePromptTutorial), nameof(UIDodgePromptTutorial.Play))]
        private static void AfterDodgePromptStarted()
        {
            AnnounceControlPrompt(
                "dodge", 16, "dodge button",
                binding => $"Combat paused. Hold {binding} to dodge");
        }

        /// <summary>
        /// The intro chest spawns another bespoke prompt containing only the inventory
        /// control glyph. Its Start coroutine waits indefinitely for Gameplay action 26, so
        /// reading the inventory after it opens is too late: the inaccessible step is the
        /// instruction that opens it.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIInventoryPromptOverlay), "Awake")]
        private static void AfterInventoryPromptShown()
        {
            AnnounceControlPrompt(
                "inventory", 26, "inventory button",
                binding => $"Press {binding} to open inventory");
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(TutorialInfoCard), nameof(TutorialInfoCard.NextPage))]
        private static void AfterNextPageRequested(
            TutorialInfoCard __instance, ref IEnumerator __result)
        {
            if (__instance == null || __result == null) return;
            __result = AnnounceAfterPageChange(__result, __instance, __instance.Page);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(TutorialInfoCard), nameof(TutorialInfoCard.PreviousPage))]
        private static void AfterPreviousPageRequested(
            TutorialInfoCard __instance, ref IEnumerator __result)
        {
            if (__instance == null || __result == null) return;
            __result = AnnounceAfterPageChange(__result, __instance, __instance.Page);
        }

        private static IEnumerator AnnounceAfterPageChange(
            IEnumerator original, TutorialInfoCard card, int startingPage)
        {
            try
            {
                while (original.MoveNext()) yield return original.Current;
            }
            finally
            {
                (original as IDisposable)?.Dispose();
            }

            if (card != null && card.Page != startingPage) Announce(card);
        }

        private static void Announce(TutorialInfoCard card)
        {
            if (!Plugin.SpeechEnabled.Value || card == null) return;

            var spoken = DescribeCurrent(card);
            if (spoken.Length == 0) return;

            Plugin.Log.LogInfo(
                $"[tutorial] page={card.Page + 1}/{SafeTotal(card)} spoken=\"{spoken}\"");
            Speaker.Say(spoken, SpeechPriority.Now);
        }

        /// <summary>Describe the live page for both automatic reading and F8 re-reading.</summary>
        internal static string DescribeCurrent(TutorialInfoCard card)
        {
            if (card == null) return string.Empty;

            try
            {
                var page = card.Page;
                var total = SafeTotal(card);
                var header = RichText.Clean(HeaderRef(card)?.text);
                var content = page == 0
                    ? RichText.Clean(DescriptionRef(card)?.text)
                    : RichText.Clean(BodyRef(card)?.text);

                var parts = new List<string> { "Tutorial" };
                if (header.Length > 0) parts.Add(header);
                parts.Add($"page {page + 1} of {total}");
                if (content.Length > 0 && content != header) parts.Add(content);

                var controls = Controls(page, total);
                if (controls.Length > 0) parts.Add(controls);
                return string.Join(". ", parts.ToArray());
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Could not describe tutorial page: {e.Message}");
                return string.Empty;
            }
        }

        private static string Controls(int page, int total)
        {
            const int horizontalAction = 35;
            var left = BindingDump.KeyboardBindingsForAction(horizontalAction, Pole.Negative);
            var right = BindingDump.KeyboardBindingsForAction(horizontalAction, Pole.Positive);
            if (left.Length == 0) left = "left";
            if (right.Length == 0) right = "right";

            if (total <= 1) return CloseHint();
            if (page <= 0) return $"{right} reads the next page";
            if (page >= total - 1)
                return $"{left} reads the previous page. All pages read. {CloseHint()}";
            return $"{left} previous page, {right} next page";
        }

        private static string CloseHint()
        {
            const int acceptAction = 38;
            const int cancelAction = 39;
            var accept = BindingDump.KeyboardBindingsForAction(acceptAction);
            var cancel = BindingDump.KeyboardBindingsForAction(cancelAction);
            if (accept.Length == 0) accept = "confirm";
            if (cancel.Length == 0) cancel = "back";
            return $"{accept} or {cancel} closes the tutorial";
        }

        private static int SafeTotal(TutorialInfoCard card)
        {
            try { return Math.Max(1, card.NumPages + 1); }
            catch { return 1; }
        }

        private static void AnnounceControlPrompt(
            string kind, int actionId, string fallback, Func<string, string> describe)
        {
            if (!Plugin.SpeechEnabled.Value) return;

            var binding = BindingDump.KeyboardBindingsForAction(actionId);
            if (binding.Length == 0) binding = fallback;
            var spoken = describe(binding);

            Plugin.Log.LogInfo(
                $"[tutorial prompt] kind={kind} action={actionId} binding=\"{binding}\" " +
                $"timeScale={Time.timeScale:0.###} spoken=\"{spoken}\"");
            Speaker.Say(spoken, SpeechPriority.Now);
        }
    }
}
