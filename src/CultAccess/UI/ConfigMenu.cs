using CultAccess.Audio;
using CultAccess.Input;
using CultAccess.Localization;
using CultAccess.Speech;
using UnityEngine;

namespace CultAccess.UI
{
    /// <summary>
    /// The mod's own settings menu: spoken, keyboard-driven, and drawing nothing on screen.
    ///
    /// There is no Unity canvas here, deliberately. The audience cannot see one, building one
    /// would mean adopting the game's UI framework and its focus rules, and the announcement
    /// path this mod already has is a better interface than any widget tree read through a
    /// screen reader. What this needed instead was a page model, a cursor, and wording — all
    /// of which are pure and tested offline.
    ///
    /// The game keeps running while the menu is open. Nothing here pauses, freezes or slows
    /// it: doing so would hand the player a pause that a sighted player does not get in a
    /// dungeon, which is a change to the game rather than access to it. The consequence is
    /// that the menu is something you open when you are safe, and the opening announcement
    /// says so.
    ///
    /// It answers to the arrow keys, W A S D, the D-pad and the left stick, with Enter or A to
    /// open and Backspace or B to go back. Until December 2026 it took only the arrows, Enter
    /// and Backspace, the keys the game leaves unbound, so that walking stayed on W A S D;
    /// Florian asked for W A S D and the pad, the way the game's own menus work. Those all
    /// move or act in the game too, so while the menu is open the game is given no input at
    /// all (<see cref="Patches.ControllerLayerInput"/>) and the Lamb stands still.
    /// </summary>
    internal static class ConfigMenu
    {
        /// <summary>
        /// How long after focus lands on a learn-sounds row before its cue plays. Long enough
        /// that the spoken name is not talked over by the sound it is naming, short enough
        /// that the two are still obviously about each other.
        /// </summary>
        private const float FocusPreviewDelay = 0.6f;

        private static readonly ConfigMenuNavigator Navigator = new ConfigMenuNavigator();

        private static float _focusPreviewAt = float.PositiveInfinity;
        private static ConfigItem _pendingPreviewItem;

        /// <summary>
        /// The row waiting for a key, or null. While this is set the menu swallows every key
        /// rather than navigating: the whole point is to capture keys the menu itself uses,
        /// so arrows and Enter have to be bindable like anything else.
        /// </summary>
        private static ConfigItem _capturing;

        private static readonly StickStepper StickVertical = new StickStepper();
        private static readonly StickStepper StickHorizontal = new StickStepper();

        /// <summary>
        /// A pad button that closed the menu and is still down. Its release would otherwise
        /// reach the game, and the game acts on some releases: B's is the dodge roll.
        /// </summary>
        private static PadElement _swallowPad = PadElement.None;

        /// <summary>While open, the mod's world hotkeys belong to the menu.</summary>
        internal static bool IsOpen => Navigator.IsOpen;

        /// <summary>
        /// True while the game must not see any input: the menu is open, or a pad button that
        /// closed it has not been let go yet.
        /// </summary>
        internal static bool BlocksGameInput => Navigator.IsOpen || _swallowPad != PadElement.None;

        /// <summary>The pad elements the menu itself reads while it is open.</summary>
        internal static bool UsesPadElement(PadElement element)
        {
            switch (element)
            {
                case PadElement.DPadUp:
                case PadElement.DPadDown:
                case PadElement.DPadLeft:
                case PadElement.DPadRight:
                case PadElement.A:
                case PadElement.B:
                    return true;
                default:
                    return false;
            }
        }

        internal static void Toggle()
        {
            if (Navigator.IsOpen)
            {
                Close();
                return;
            }

            Open();
        }

        internal static void Open()
        {
            StickVertical.Reset();
            StickHorizontal.Reset();

            var root = ConfigMenuTree.Root();
            Navigator.Open(root);

            Speaker.Say(ConfigMenuText.PageEntry(root));
            Speaker.Say(ConfigMenuText.Controls(CloseKeyName()), SpeechPriority.Queued);
            ScheduleFocusPreview();
        }

        internal static void Close()
        {
            if (!Navigator.IsOpen) return;

            // A capture left running would swallow the next keypress outside the menu.
            _capturing = null;
            CancelFocusPreview();
            CuePreview.Cancel();
            Navigator.Close();
            Speaker.Say(Strings.Get("config.closed"));
        }

        /// <summary>Re-read the focused row, for the where-am-I key.</summary>
        internal static bool AnnounceCurrent()
        {
            if (!Navigator.IsOpen) return false;

            Speaker.Say(ConfigMenuText.Focus(Navigator.Page));
            return true;
        }

        /// <summary>Explain the focused row, for the help key.</summary>
        internal static bool AnnounceHelp()
        {
            if (!Navigator.IsOpen) return false;

            Speaker.Say(ConfigMenuText.Controls(CloseKeyName()));
            Speaker.Say(ConfigMenuText.Detail(Navigator.Current), SpeechPriority.Queued);
            return true;
        }

        /// <summary>
        /// Handle the menu's own keys. Driven from the plugin's update before any world
        /// hotkey is considered, so a key cannot act in two places on the same frame.
        /// </summary>
        internal static void Tick()
        {
            CuePreview.Tick();

            if (_swallowPad != PadElement.None && !ControllerLayer.PadHeldOrReleasing(_swallowPad))
                _swallowPad = PadElement.None;

            if (!Navigator.IsOpen) return;

            RunDueFocusPreview();

            if (_capturing != null)
            {
                TickCapture();
                return;
            }

            // Read every frame, before any branch below can skip them, so a push is seen
            // the frame it happens. Up the stick reads positive, and up the list is back.
            var stickMove = -StickVertical.Step(ControllerLayer.StickAxis(horizontal: false));
            var stickAdjust = StickHorizontal.Step(ControllerLayer.StickAxis(horizontal: true));

            if (Pressed(KeyCode.UpArrow, KeyCode.W, PadElement.DPadUp) || stickMove < 0)
                MoveFocus(-1);
            else if (Pressed(KeyCode.DownArrow, KeyCode.S, PadElement.DPadDown) || stickMove > 0)
                MoveFocus(1);
            else if (Keys.Down(KeyCode.Home)) MoveFocusTo(0);
            else if (Keys.Down(KeyCode.End)) MoveFocusTo(Navigator.Page.Items.Count - 1);
            else if (Pressed(KeyCode.LeftArrow, KeyCode.A, PadElement.DPadLeft) || stickAdjust < 0)
                AdjustFocus(-1);
            else if (Pressed(KeyCode.RightArrow, KeyCode.D, PadElement.DPadRight) || stickAdjust > 0)
                AdjustFocus(1);
            else if (Pressed(KeyCode.Return, KeyCode.KeypadEnter, PadElement.A))
                ActivateFocus();
            else if (Keys.Down(KeyCode.Backspace))
                GoBack();
            else if (ControllerLayer.PadDown(PadElement.B))
            {
                GoBack();
                if (!Navigator.IsOpen) _swallowPad = PadElement.B;
            }
        }

        private static bool Pressed(KeyCode key, KeyCode alternative, PadElement pad) =>
            Keys.Down(key) || Keys.Down(alternative) || ControllerLayer.PadDown(pad);

        internal static void Shutdown()
        {
            _capturing = null;
            CancelFocusPreview();

            // Before anything releases the sounds themselves. A preview can be holding a
            // sustained channel open, and stopping it after its sound has been freed is the
            // one ordering mistake here that is audible rather than merely wrong.
            CuePreview.Cancel();

            Navigator.Close();
            ConfigMenuTree.Invalidate();
        }

        private static void MoveFocus(int delta)
        {
            if (!Navigator.Move(delta)) return;

            CuePreview.Cancel();
            Speaker.Say(ConfigMenuText.Focus(Navigator.Page));
            ScheduleFocusPreview();
        }

        private static void MoveFocusTo(int index)
        {
            if (!Navigator.MoveTo(index)) return;

            CuePreview.Cancel();
            Speaker.Say(ConfigMenuText.Focus(Navigator.Page));
            ScheduleFocusPreview();
        }

        private static void AdjustFocus(int direction)
        {
            var item = Navigator.Current;
            if (item == null) return;

            if (!Navigator.Adjust(direction))
            {
                // Already at the end of the range, or a row with nothing to adjust. Saying
                // the value again is the honest answer: silence would read as a dead key.
                Speaker.Say(ConfigMenuText.Changed(item));
                return;
            }

            Speaker.Say(ConfigMenuText.Changed(item));
        }

        private static void ActivateFocus()
        {
            var item = Navigator.Current;
            var result = Navigator.Activate();

            switch (result)
            {
                case ConfigActivation.EnteredSubmenu:
                    CuePreview.Cancel();
                    Speaker.Say(ConfigMenuText.PageEntry(Navigator.Page));
                    ScheduleFocusPreview();
                    break;

                case ConfigActivation.Changed:
                    Speaker.Say(ConfigMenuText.Changed(item));
                    break;

                case ConfigActivation.Capturing:
                    _capturing = item;
                    CancelFocusPreview();
                    Speaker.Say(Strings.Get("config.key_capture"), SpeechPriority.Now);
                    break;

                case ConfigActivation.Invoked:
                    // The action is its own feedback: a preview plays the sound, and saying
                    // its name over the top would defeat the purpose of playing it.
                    CancelFocusPreview();
                    break;

                default:
                    Speaker.Say(Strings.Get("config.nothing_to_do"));
                    break;
            }
        }

        /// <summary>
        /// One keypress ends the capture, whatever it is.
        ///
        /// Escape cancels and Delete clears the binding — both are announced, because a menu
        /// that goes quiet after a keypress is indistinguishable from one that has crashed.
        /// Everything else becomes the new binding, including the arrows and Enter: a player
        /// who wants Enter on another mod's function is entitled to it, and refusing the keys
        /// this menu happens to use would be this mod deciding for them.
        /// </summary>
        private static void TickCapture()
        {
            var item = _capturing;
            if (item?.SetKey == null)
            {
                _capturing = null;
                return;
            }

            // B cancels too: a pad player who opened a key row by accident would otherwise be
            // stuck until they reached for the keyboard.
            if (Keys.Down(KeyCode.Escape) || ControllerLayer.PadDown(PadElement.B))
            {
                _capturing = null;
                Speaker.Say(Strings.Get("config.key_cancelled"), SpeechPriority.Now);
                return;
            }

            if (Keys.Down(KeyCode.Delete))
            {
                _capturing = null;
                item.SetKey(0);
                Speaker.Say(ConfigMenuText.Changed(item), SpeechPriority.Now);
                return;
            }

            var pressed = Keys.FirstDown();
            if (pressed == KeyCode.None) return;

            _capturing = null;
            item.SetKey((int)pressed);
            Plugin.Log.LogInfo($"[config menu] rebound \"{item.Label}\" to {pressed}");
            Speaker.Say(ConfigMenuText.Changed(item), SpeechPriority.Now);
        }

        private static void GoBack()
        {
            CuePreview.Cancel();

            if (!Navigator.Back())
            {
                Close();
                return;
            }

            Speaker.Say(ConfigMenuText.PageEntry(Navigator.Page));
            ScheduleFocusPreview();
        }

        /// <summary>
        /// Arm the focused row's own preview, if it has one. Delayed rather than immediate so
        /// the cue does not play underneath the sentence naming it.
        /// </summary>
        private static void ScheduleFocusPreview()
        {
            var item = Navigator.Current;
            if (item?.OnFocus == null)
            {
                CancelFocusPreview();
                return;
            }

            _pendingPreviewItem = item;
            _focusPreviewAt = Time.unscaledTime + FocusPreviewDelay;
        }

        private static void RunDueFocusPreview()
        {
            if (_pendingPreviewItem == null || Time.unscaledTime < _focusPreviewAt) return;

            var item = _pendingPreviewItem;
            CancelFocusPreview();
            item.OnFocus();
        }

        private static void CancelFocusPreview()
        {
            _pendingPreviewItem = null;
            _focusPreviewAt = float.PositiveInfinity;
        }

        private static string CloseKeyName() =>
            Plugin.KeyConfigMenu == null ? "F2" : Plugin.KeyConfigMenu.Value.ToString();
    }
}
