using System;
using System.Collections.Generic;
using System.Reflection;
using CultAccess.Diagnostics;
using CultAccess.Localization;
using CultAccess.Speech;
using CultAccess.Status;
using CultAccess.Util;
using HarmonyLib;
using Lamb.UI;
using Lamb.UI.FollowerInteractionWheel;
using UnityEngine;

namespace CultAccess.UI
{
    /// <summary>
    /// Makes the follower-command radial usable without seeing its icon ring. Woolhaven's
    /// ranch animals open the same wheel through a second <c>Show</c> overload that takes the
    /// animal's data instead of a <see cref="Follower"/>; both are read here.
    ///
    /// This wheel does not participate in <c>UINavigatorNew</c>: it derives its selection
    /// directly from the live UI axis, clears that selection when the direction is released,
    /// and only accepts while a direction remains held. Consequently the ordinary focus
    /// announcer cannot observe it, and an unqualified "press E" hint is insufficient.
    /// </summary>
    internal static class FollowerWheelAnnouncer
    {
        private const float DeselectionReminderDelay = 0.12f;

        private static UIFollowerInteractionWheelOverlayController _activeWheel;
        private static UIFollowerWheelInteractionItem _currentItem;
        private static Follower _follower;
        private static StructuresData.Ranchable_Animal _animal;
        private static bool _cancellable;
        private static bool _hadSelection;
        private static float _deselectionReminderAt = float.PositiveInfinity;

        /// <summary>
        /// World-scanner, navigation, and combat hotkeys must not operate behind this modal.
        /// The game deliberately marks the player inactive for the duration of the wheel.
        /// </summary>
        public static bool BlocksWorldHotkeys
        {
            get
            {
                if (_activeWheel != null && _activeWheel.gameObject.activeInHierarchy)
                    return true;

                if (_activeWheel == null) ClearState();
                return false;
            }
        }

        internal static void OnOpened(
            UIFollowerInteractionWheelOverlayController wheel,
            Follower follower,
            List<CommandItem> commands,
            bool cancellable)
        {
            if (wheel == null) return;

            Open(wheel, cancellable);
            _follower = follower;

            Plugin.Log.LogInfo(
                $"[follower wheel] event=open follower='{Safe(FollowerName(follower))}' " +
                $"choices={commands?.Count ?? 0} cancellable={cancellable}");

            // Log-only, and separate from the line above because it answers a different
            // question: which group the game chose for this follower's state, and therefore
            // whether a command that is not here is missing or merely elsewhere.
            FollowerWheelDiagnostics.LogWheelOpened(follower, commands);

            if (!Plugin.SpeechEnabled.Value) return;

            var owner = FollowerName(follower);
            var heading = string.IsNullOrEmpty(owner)
                ? Strings.Get("wheel.follower_heading_unnamed")
                : Strings.Format("wheel.follower_heading", owner);
            SpeakOpening(heading, commands);
        }

        /// <summary>
        /// The animal wheel. Its heading carries the animal's warnings, because the icons
        /// that show them over the animal are pictures, and they decide which commands the
        /// game offers: a feral, injured or stinky animal gets a different set.
        /// </summary>
        internal static void OnAnimalOpened(
            UIFollowerInteractionWheelOverlayController wheel,
            StructuresData.Ranchable_Animal animal,
            List<CommandItem> commands,
            bool cancellable)
        {
            if (wheel == null) return;

            Open(wheel, cancellable);
            _animal = animal;

            Plugin.Log.LogInfo(
                $"[follower wheel] event=open animal='{Safe(AnimalStatus.Name(animal))}' " +
                $"type={animal?.Type} ailment={animal?.Ailment} satiation={animal?.Satiation:0} " +
                $"injured={animal?.Injured:0.#} choices={commands?.Count ?? 0} cancellable={cancellable}");

            if (!Plugin.SpeechEnabled.Value) return;

            SpeakOpening(Strings.Format("wheel.animal_heading", AnimalStatus.Summary(animal)), commands);
        }

        private static void Open(UIFollowerInteractionWheelOverlayController wheel, bool cancellable)
        {
            ClearState();
            _activeWheel = wheel;
            _cancellable = cancellable;
        }

        private static void SpeakOpening(string heading, List<CommandItem> commands)
        {
            var choices = DescribeChoices(commands);
            var controls = Strings.Format("wheel.controls", ConfirmKey());
            var cancel = _cancellable
                ? Strings.Format("wheel.back", BackKey())
                : Strings.Get("wheel.required");

            Speaker.SayParts(SpeechPriority.Now, heading, choices, controls, cancel);
        }

        internal static void OnSelected(UIFollowerWheelInteractionItem item)
        {
            if (!Owns(item) || item == _currentItem) return;

            _currentItem = item;
            _hadSelection = true;
            _deselectionReminderAt = float.PositiveInfinity;

            var title = RichText.Clean(item.GetTitle());
            var description = RichText.Clean(item.GetDescription());
            var availability = IsAvailable(item) ? null : Strings.Get("control.unavailable");

            Plugin.Log.LogInfo(
                $"[follower wheel] event=selected command={item.FollowerCommand} " +
                $"title='{Safe(title)}' available={availability == null}");

            if (Plugin.SpeechEnabled.Value)
                Speaker.SayParts(SpeechPriority.Now, title, availability, description);
        }

        internal static void OnDeselected(UIFollowerWheelInteractionItem item)
        {
            if (!Owns(item) || item != _currentItem) return;

            _currentItem = null;
            _deselectionReminderAt = Time.unscaledTime + DeselectionReminderDelay;
        }

        /// <summary>
        /// A direction change deselects one item and selects another in the same frame.
        /// Delay the warning slightly so only releasing the direction, not changing it,
        /// produces the reminder.
        /// </summary>
        public static void Tick()
        {
            if (!BlocksWorldHotkeys || !_hadSelection || _currentItem != null ||
                Time.unscaledTime < _deselectionReminderAt)
                return;

            _hadSelection = false;
            _deselectionReminderAt = float.PositiveInfinity;
            if (Plugin.SpeechEnabled.Value)
                Speaker.Say(
                    Strings.Format("wheel.released", ConfirmKey()),
                    SpeechPriority.Queued);
        }

        public static void AnnounceCurrent()
        {
            if (!BlocksWorldHotkeys) return;

            if (_currentItem == null)
            {
                Speaker.Say(Strings.Format("wheel.no_selection", ConfirmKey()));
                return;
            }

            var availability = IsAvailable(_currentItem) ? null : Strings.Get("control.unavailable");
            Speaker.SayParts(
                SpeechPriority.Now,
                RichText.Clean(_currentItem.GetTitle()),
                availability,
                RichText.Clean(_currentItem.GetDescription()),
                _cancellable
                    ? Strings.Format("wheel.back", BackKey())
                    : Strings.Get("wheel.required"));
        }

        public static void AnnounceHelp()
        {
            if (!BlocksWorldHotkeys) return;

            var cancel = _cancellable
                ? Strings.Format("wheel.back", BackKey())
                : Strings.Get("wheel.help_required");
            Speaker.Say(Strings.Format(
                _animal != null ? "wheel.help_animal" : "wheel.help_follower",
                ConfirmKey(),
                RichText.Humanise(Plugin.KeyWhereAmI.Value.ToString()),
                cancel));
        }

        internal static void OnClosed(UIFollowerInteractionWheelOverlayController wheel)
        {
            if (wheel != _activeWheel) return;
            Plugin.Log.LogInfo("[follower wheel] event=closed");
            ClearState();
        }

        private static bool Owns(UIFollowerWheelInteractionItem item)
        {
            if (!BlocksWorldHotkeys || item == null) return false;
            return item.GetComponentInParent<UIFollowerInteractionWheelOverlayController>() ==
                   _activeWheel;
        }

        private static bool IsAvailable(UIFollowerWheelInteractionItem item)
        {
            var command = item?.CommandItem;
            if (command == null) return true;

            try
            {
                return _animal != null && command is AnimalInteractionModel.AnimalCommandItem animalCommand
                    ? animalCommand.IsAvailable(_animal)
                    : command.IsAvailable(_follower);
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"[follower wheel] could not read availability: {e.Message}");
                return true;
            }
        }

        private static string DescribeChoices(List<CommandItem> commands)
        {
            var count = commands?.Count ?? 0;
            var countText = Strings.Plural("wheel.choices_one", "wheel.choices_many", count);
            if (count == 0 || count > 4) return Strings.Format("wheel.choices", countText);

            var labels = new List<string>(count);
            foreach (var command in commands)
            {
                if (command == null) continue;
                var label = RichText.Clean(Title(command));
                if (label.Length > 0) labels.Add(label);
            }

            return labels.Count == 0
                ? Strings.Format("wheel.choices", countText)
                : Strings.Format("wheel.choices_named", countText, string.Join(", ", labels.ToArray()));
        }

        private static string Title(CommandItem command)
        {
            try
            {
                return _animal != null && command is AnimalInteractionModel.AnimalCommandItem animalCommand
                    ? animalCommand.GetTitle(_animal)
                    : command.GetTitle(_follower);
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private const int ConfirmAction = 38;
        private const int BackAction = 39;

        private static string ConfirmKey() => KeyOr(ConfirmAction, "control.key_confirm");

        private static string BackKey() => KeyOr(BackAction, "control.key_back");

        private static string KeyOr(int action, string fallbackKey)
        {
            var key = BindingDump.KeyboardBindingsForAction(action);
            return key.Length > 0 ? key : Strings.Get(fallbackKey);
        }

        private static string FollowerName(Follower follower)
        {
            var name = follower?.Brain?.Info?.Name;
            var clean = RichText.Clean(name);
            return clean.Length == 0 ? null : clean;
        }

        private static void ClearState()
        {
            _activeWheel = null;
            _currentItem = null;
            _follower = null;
            _animal = null;
            _cancellable = false;
            _hadSelection = false;
            _deselectionReminderAt = float.PositiveInfinity;
        }

        private static string Safe(string value) =>
            string.IsNullOrEmpty(value)
                ? string.Empty
                : value.Replace("\r", " ").Replace("\n", " ").Replace("'", string.Empty);
    }

    [HarmonyPatch]
    internal static class FollowerWheelPatches
    {
        [HarmonyPatch]
        private static class ShowPatch
        {
            private static MethodBase TargetMethod() =>
                AccessTools.Method(
                    typeof(UIFollowerInteractionWheelOverlayController),
                    nameof(UIFollowerInteractionWheelOverlayController.Show),
                    new[]
                    {
                        typeof(Follower), typeof(List<CommandItem>), typeof(bool),
                        typeof(bool), typeof(PlayerFarming),
                    });

            private static void Postfix(
                UIFollowerInteractionWheelOverlayController __instance,
                Follower __0,
                List<CommandItem> __1,
                bool __3) =>
                FollowerWheelAnnouncer.OnOpened(__instance, __0, __1, __3);
        }

        [HarmonyPatch]
        private static class ShowAnimalPatch
        {
            private static MethodBase TargetMethod() =>
                AccessTools.Method(
                    typeof(UIFollowerInteractionWheelOverlayController),
                    nameof(UIFollowerInteractionWheelOverlayController.Show),
                    new[]
                    {
                        typeof(StructuresData.Ranchable_Animal), typeof(List<CommandItem>),
                        typeof(bool), typeof(bool), typeof(PlayerFarming),
                    });

            private static void Postfix(
                UIFollowerInteractionWheelOverlayController __instance,
                StructuresData.Ranchable_Animal __0,
                List<CommandItem> __1,
                bool __3) =>
                FollowerWheelAnnouncer.OnAnimalOpened(__instance, __0, __1, __3);
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIFollowerWheelInteractionItem), nameof(UIFollowerWheelInteractionItem.DoSelected))]
        private static void AfterSelected(UIFollowerWheelInteractionItem __instance) =>
            FollowerWheelAnnouncer.OnSelected(__instance);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIRadialWheelItem), nameof(UIRadialWheelItem.DoDeselected))]
        private static void AfterDeselected(UIRadialWheelItem __instance)
        {
            // UIFollowerWheelInteractionItem inherits this implementation without an
            // override, so Harmony must patch the declaring base type. Other radial item
            // subclasses also pass through here and are deliberately ignored.
            if (__instance is UIFollowerWheelInteractionItem item)
                FollowerWheelAnnouncer.OnDeselected(item);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(UIFollowerInteractionWheelOverlayController), "OnDestroy")]
        private static void BeforeDestroy(UIFollowerInteractionWheelOverlayController __instance) =>
            FollowerWheelAnnouncer.OnClosed(__instance);
    }
}
