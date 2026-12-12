using CultAccess.Diagnostics;
using CultAccess.Localization;
using CultAccess.Speech;
using CultAccess.Util;
using HarmonyLib;
using Lamb.UI;
using Lamb.UI.SettingsMenu;
using UnityEngine.UI;
using src.UINavigator;

namespace CultAccess.UI
{
    /// <summary>
    /// Describes the settings tab that owns the focused control. Tab order and labels
    /// are read from the instantiated prefab, while key names come from live Rewired
    /// maps, so this stays correct across localization and remapping.
    /// </summary>
    internal static class SettingsDescriber
    {
        internal static bool TryDescribeContext(Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            var settings = selectable.GetComponentInParent<UISettingsMenuController>();
            if (settings == null) return false;

            var navigator = settings.GetComponentInChildren<SettingsTabNavigatorBase>(true);
            if (navigator == null || navigator._tabs == null || navigator._tabs.Length == 0)
            {
                description = Strings.Get("settings.title");
                return true;
            }

            var currentIndex = navigator.CurrentMenuIndex;
            if (currentIndex < 0 || currentIndex >= navigator._tabs.Length)
                currentIndex = FindOwningTab(navigator, selectable);

            var current = currentIndex >= 0 && currentIndex < navigator._tabs.Length
                ? navigator._tabs[currentIndex]
                : null;

            var availableCount = 0;
            var availablePosition = 0;
            for (var i = 0; i < navigator._tabs.Length; i++)
            {
                var tab = navigator._tabs[i];
                if (!IsAvailable(tab)) continue;

                availableCount++;
                if (i == currentIndex) availablePosition = availableCount;
            }

            var tabName = TabName(current);
            var tabPart = availableCount > 0 && availablePosition > 0
                ? Strings.Format("settings.tab_position", tabName, availablePosition, availableCount)
                : Strings.Format("settings.tab", tabName);

            const int pageLeftAction = 43;
            const int pageRightAction = 44;
            var previous = BindingDump.KeyboardBindingsForAction(pageLeftAction);
            var next = BindingDump.KeyboardBindingsForAction(pageRightAction);
            if (previous.Length == 0) previous = Strings.Get("control.key_page_left");
            if (next.Length == 0) next = Strings.Get("control.key_page_right");

            description = Strings.Format("settings.context", tabPart, previous, next);
            return true;
        }

        /// <summary>
        /// A button in the tab row, read as a tab: its name, whether it is the one showing,
        /// and its place in the row.
        ///
        /// Up from a tab's top control lands on whichever tab button sits above it, which is
        /// not necessarily the tab showing. From the Game tab's first slider it is
        /// Accessibility, so the player heard "Accessibility, button", pressed Confirm, and
        /// went from tab 1 straight to tab 3. Measured in the first 0.3.0 session, December
        /// 2026, where that round trip happened three times.
        /// </summary>
        internal static bool TryDescribeTabButton(Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            var navigator = NavigatorFor(selectable);
            if (navigator == null || navigator._tabs == null) return false;

            var count = 0;
            var position = 0;
            var index = -1;
            for (var i = 0; i < navigator._tabs.Length; i++)
            {
                var tab = navigator._tabs[i];
                if (!IsAvailable(tab)) continue;

                count++;
                if (tab.Button == selectable)
                {
                    position = count;
                    index = i;
                }
            }

            if (index < 0) return false;

            var key = index == navigator.CurrentMenuIndex ? "menu.tab_selected" : "menu.tab";
            description = Strings.Format(key, TabName(navigator._tabs[index]), position, count);
            return true;
        }

        /// <summary>The settings tab navigator owning this control, or null outside settings.</summary>
        internal static SettingsTabNavigatorBase NavigatorFor(Selectable selectable)
        {
            if (selectable == null) return null;

            var settings = selectable.GetComponentInParent<UISettingsMenuController>();
            return settings == null
                ? null
                : settings.GetComponentInChildren<SettingsTabNavigatorBase>(true);
        }

        private static int FindOwningTab(SettingsTabNavigatorBase navigator, Selectable selectable)
        {
            for (var i = 0; i < navigator._tabs.Length; i++)
            {
                var tab = navigator._tabs[i];
                if (tab?.Menu != null && selectable.transform.IsChildOf(tab.Menu.transform))
                    return i;
            }

            return -1;
        }

        private static bool IsAvailable(SettingsTab tab)
        {
            return tab != null && tab.gameObject.activeInHierarchy &&
                   tab.Button != null && tab.Button.interactable;
        }

        private static string TabName(SettingsTab tab)
        {
            if (tab == null) return Strings.Get("settings.current_tab");

            var label = tab.Button == null ? string.Empty : SelectableDescriber.ExtractLabel(tab.Button);
            if (label.Length > 0) return label;

            if (tab.Menu != null)
                return RichText.Humanise(tab.Menu.GetType().Name);

            return RichText.Humanise(tab.gameObject.name);
        }
    }

    /// <summary>
    /// The previous-tab and next-tab keys in settings. At the first tab the previous-tab key
    /// does nothing at all, and nothing announced that, so a press there was
    /// indistinguishable from a key that does not work. Each press is also logged with the
    /// tab before and after, because the first 0.3.0 report of the tab keys "behaving oddly"
    /// could only be reconstructed from focus changes.
    ///
    /// Hooked on the navigator's own page handlers, the one place the game reads those keys
    /// for every menu, and filtered to settings by the focused control.
    /// </summary>
    [HarmonyPatch]
    internal static class SettingsTabKeys
    {
        private static readonly AccessTools.FieldRef<UINavigatorNew, IMMSelectable> CurrentSelectableRef =
            AccessTools.FieldRefAccess<UINavigatorNew, IMMSelectable>("_currentSelectable");

        private struct Before
        {
            internal SettingsTabNavigatorBase Navigator;
            internal int Index;
            internal bool CanMove;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(UINavigatorNew), "PerformPageNavigationLeft")]
        private static void BeforeLeft(UINavigatorNew __instance, out Before __state) =>
            __state = Capture(__instance, left: true);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UINavigatorNew), "PerformPageNavigationLeft")]
        private static void AfterLeft(Before __state) =>
            Report(__state, "previous", "menu.first_tab");

        [HarmonyPrefix]
        [HarmonyPatch(typeof(UINavigatorNew), "PerformPageNavigationRight")]
        private static void BeforeRight(UINavigatorNew __instance, out Before __state) =>
            __state = Capture(__instance, left: false);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UINavigatorNew), "PerformPageNavigationRight")]
        private static void AfterRight(Before __state) =>
            Report(__state, "next", "menu.last_tab");

        private static Before Capture(UINavigatorNew navigator, bool left)
        {
            var state = new Before { Index = -1 };
            try
            {
                var selectable = CurrentSelectableRef(navigator)?.Selectable;
                state.Navigator = SettingsDescriber.NavigatorFor(selectable);
                if (state.Navigator == null) return state;

                state.Index = state.Navigator.CurrentMenuIndex;
                state.CanMove = left ? state.Navigator.CanNavigateLeft() : state.Navigator.CanNavigateRight();
            }
            catch (System.Exception e)
            {
                Plugin.Log.LogWarning($"[settings tab key] could not read the tab row: {e.Message}");
                state.Navigator = null;
            }

            return state;
        }

        private static void Report(Before before, string direction, string edgeKey)
        {
            if (before.Navigator == null) return;

            var after = before.Navigator.CurrentMenuIndex;
            if (Plugin.LogFocus.Value)
                Plugin.Log.LogInfo(
                    $"[settings tab key] {direction} tab={before.Index} -> {after} canMove={before.CanMove}");

            // Only when the row itself says there is nowhere to go. A press that did nothing
            // for another reason, such as the menu still animating in, is not the first tab.
            if (!before.CanMove && after == before.Index && Plugin.SpeechEnabled.Value)
                Speaker.Say(Strings.Get(edgeKey), SpeechPriority.Now);
        }
    }
}
