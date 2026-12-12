using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Lamb.UI;
using TMPro;

namespace CultAccess.UI
{
    /// <summary>
    /// The text objects the game's own value controls draw their value into.
    ///
    /// <c>MMHorizontalSelector</c> renders the current choice twice — <c>_text</c> and a
    /// <c>_textHelper</c> it slides in for the change animation — and <c>MMSlider</c> renders its
    /// value into <c>_valueText</c>. All three sit under the focusable proxy, so a label read from
    /// the proxy's subtree picked them up as part of the name: "Language, English, English" before
    /// the state reader added "English, 1 of 15", and "Text Scale, 100%" before the slider's
    /// position was added as "0 percent". The value belongs in the state, once, as the game shows it.
    ///
    /// Private serialized fields, so resolved by name once. A failed lookup is logged and costs only
    /// the de-duplication: the label falls back to everything in the subtree, as it did before.
    /// </summary>
    internal static class ControlValueText
    {
        private static FieldInfo _selectorText;
        private static FieldInfo _selectorHelper;
        private static FieldInfo _sliderText;
        private static bool _resolved;

        /// <summary>Value texts owned by this control, to leave out of its label. Never null.</summary>
        internal static ICollection<TMP_Text> Owned(UnityEngine.UI.Selectable selectable)
        {
            Resolve();
            var owned = new List<TMP_Text>(2);
            switch (selectable)
            {
                case MMSelectable_HorizontalSelector selector when selector.HorizontalSelector != null:
                    Add(owned, _selectorText, selector.HorizontalSelector);
                    Add(owned, _selectorHelper, selector.HorizontalSelector);
                    break;
                case MMSelectable_Slider slider when slider.Slider != null:
                    Add(owned, _sliderText, slider.Slider);
                    break;
                case MMSlider bare:
                    Add(owned, _sliderText, bare);
                    break;
            }
            return owned;
        }

        /// <summary>The slider's value exactly as the game displays it, or empty.</summary>
        internal static string SliderDisplay(MMSlider slider)
        {
            Resolve();
            if (slider == null || _sliderText == null) return string.Empty;
            var text = _sliderText.GetValue(slider) as TMP_Text;
            return text == null ? string.Empty : Util.RichText.Clean(text.text);
        }

        private static void Add(List<TMP_Text> owned, FieldInfo field, object owner)
        {
            if (field == null) return;
            if (field.GetValue(owner) is TMP_Text text && text != null) owned.Add(text);
        }

        private static void Resolve()
        {
            if (_resolved) return;
            _resolved = true;
            _selectorText = Lookup(typeof(MMHorizontalSelector), "_text");
            _selectorHelper = Lookup(typeof(MMHorizontalSelector), "_textHelper");
            _sliderText = Lookup(typeof(MMSlider), "_valueText");
        }

        private static FieldInfo Lookup(System.Type type, string name)
        {
            var field = AccessTools.Field(type, name);
            if (field == null)
                Plugin.Log.LogWarning(
                    $"[control value] {type.Name}.{name} not found; that control's value may be read twice.");
            return field;
        }
    }
}
