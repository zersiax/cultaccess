using System;
using UnityEngine;

namespace CultAccess.Input
{
    /// <summary>
    /// Reads raw keyboard state for the mod's own hotkeys.
    ///
    /// Two complications this papers over:
    /// 1. The game drives gameplay input through Rewired, so we stay off that entirely
    ///    and read the keyboard directly — our hotkeys can't collide with rebinding.
    /// 2. A Unity project built with the new Input System package only will throw from
    ///    <see cref="UnityEngine.Input"/>. We detect that once and fall back.
    /// </summary>
    public static class Keys
    {
        private enum Backend { Unknown, Legacy, InputSystem, None }

        private static Backend _backend = Backend.Unknown;

        private static void Detect()
        {
            try
            {
                // Touching anything on the legacy Input class is enough to trip the
                // InvalidOperationException when legacy input is disabled.
                _ = UnityEngine.Input.anyKey;
                _backend = Backend.Legacy;
                Plugin.Log.LogInfo("Hotkey backend: legacy UnityEngine.Input");
                return;
            }
            catch (Exception)
            {
                // fall through
            }

            try
            {
                if (UnityEngine.InputSystem.Keyboard.current != null)
                {
                    _backend = Backend.InputSystem;
                    Plugin.Log.LogInfo("Hotkey backend: Unity Input System");
                    return;
                }
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Input System unavailable: {e.Message}");
            }

            _backend = Backend.None;
            Plugin.Log.LogError("No usable keyboard backend — mod hotkeys are dead.");
        }

        public static bool Down(KeyCode key)
        {
            if (_backend == Backend.Unknown) Detect();

            switch (_backend)
            {
                case Backend.Legacy:
                    return UnityEngine.Input.GetKeyDown(key);
                case Backend.InputSystem:
                    return InputSystemDown(key);
                default:
                    return false;
            }
        }

        public static bool Held(KeyCode key)
        {
            if (_backend == Backend.Unknown) Detect();

            switch (_backend)
            {
                case Backend.Legacy:
                    return UnityEngine.Input.GetKey(key);
                case Backend.InputSystem:
                    return InputSystemHeld(key);
                default:
                    return false;
            }
        }

        /// <summary>True while either shift is down — used as a hotkey modifier.</summary>
        public static bool Shift => Held(KeyCode.LeftShift) || Held(KeyCode.RightShift);

        /// <summary>True while either control is down.</summary>
        public static bool Control => Held(KeyCode.LeftControl) || Held(KeyCode.RightControl);

        /// <summary>
        /// Keys a player may bind, cached once. Every <see cref="KeyCode"/> except the mouse
        /// and joystick ranges, which are not keyboard keys and which a keyboard shortcut
        /// setting cannot express — offering them would let someone bind a control that then
        /// appears never to work.
        /// </summary>
        private static KeyCode[] _bindable;

        private static KeyCode[] Bindable()
        {
            if (_bindable != null) return _bindable;

            var all = (KeyCode[])Enum.GetValues(typeof(KeyCode));
            var kept = new System.Collections.Generic.List<KeyCode>(all.Length);
            foreach (var key in all)
            {
                if (key == KeyCode.None) continue;

                var value = (int)key;

                // Mouse0..Mouse6 and the whole JoystickButton block.
                if (value >= (int)KeyCode.Mouse0 && value <= (int)KeyCode.Mouse6) continue;
                if (value >= (int)KeyCode.JoystickButton0) continue;

                kept.Add(key);
            }

            _bindable = kept.ToArray();
            return _bindable;
        }

        /// <summary>
        /// The first bindable key pressed this frame, or <see cref="KeyCode.None"/>.
        ///
        /// Used only while the settings menu is waiting for a rebind, so the cost of scanning
        /// the whole list is paid for a keypress or two rather than every frame. Reading the
        /// key directly rather than through Rewired is the same choice the rest of this class
        /// makes: a rebind must not itself depend on the bindings being sane.
        /// </summary>
        public static KeyCode FirstDown()
        {
            if (_backend == Backend.Unknown) Detect();
            if (_backend == Backend.None) return KeyCode.None;

            foreach (var key in Bindable())
            {
                if (Down(key)) return key;
            }

            return KeyCode.None;
        }

        private static UnityEngine.InputSystem.Controls.KeyControl Map(KeyCode key)
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null) return null;

            // KeyCode and the Input System's Key enum share names for everything we bind,
            // so translate by name rather than maintaining a 100-entry switch.
            if (!Enum.TryParse<UnityEngine.InputSystem.Key>(key.ToString(), out var mapped)) return null;
            return keyboard[mapped];
        }

        private static bool InputSystemDown(KeyCode key)
        {
            var control = Map(key);
            return control != null && control.wasPressedThisFrame;
        }

        private static bool InputSystemHeld(KeyCode key)
        {
            var control = Map(key);
            return control != null && control.isPressed;
        }
    }
}
