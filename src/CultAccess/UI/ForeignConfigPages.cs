using System;
using System.Collections.Generic;
using System.Globalization;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using CultAccess.Localization;
using CultAccess.Util;
using UnityEngine;

namespace CultAccess.UI
{
    /// <summary>
    /// Every other BepInEx plugin's settings, rendered into this mod's own spoken menu.
    ///
    /// Why this exists: the usual way to configure a BepInEx mod is the Configuration Manager
    /// window, and that window is IMGUI — drawn straight to the screen with no focusable
    /// controls anywhere in it, so a screen reader cannot read it at whatever key it is bound
    /// to. A blind player running other mods has therefore had no way to change their settings
    /// short of editing `.cfg` files by hand. This mod already owns a settings menu that speaks,
    /// and BepInEx exposes every plugin's entries through the same `ConfigFile` API, so the
    /// menu can simply show them.
    ///
    /// **The categories are the mods' own.** Cult of QoL alone declares 175 settings, which is
    /// unusable as one list, but every BepInEx entry already carries a `ConfigDefinition.Section`
    /// and the authors group them sensibly — "Game Speed", "Mass Actions", "Notifications". So
    /// the tree is plugin, then that author's own section, then the setting, and no taxonomy has
    /// to be invented. A plugin that only uses one section is flattened, because a submenu with
    /// exactly one child is a keypress that buys nothing.
    ///
    /// Written fresh on each open rather than cached: another plugin can add entries at runtime,
    /// and a stale menu would offer settings that no longer exist while hiding ones that do.
    /// </summary>
    internal static class ForeignConfigPages
    {
        /// <summary>
        /// Settings past this many in one section get their own alphabetical sub-pages. Thirty
        /// rows is already a long way to arrow with only speech to go on, and the biggest
        /// section observed is well past that.
        /// </summary>
        private const int SplitSectionsLargerThan = 30;

        internal static bool AnyAvailable()
        {
            foreach (var plugin in OtherPlugins())
            {
                if (HasSettings(plugin)) return true;
            }

            return false;
        }

        internal static ConfigPage Root()
        {
            var page = new ConfigPage(Strings.Get("config.other_mods"));

            // First, because it is the one thing in here the player may not know they need to
            // look at — the startup line only says how many there are.
            var conflicts = Diagnostics.LoadedPlugins.Collisions;
            if (conflicts.Count > 0)
            {
                var page2 = new ConfigPage(Strings.Get("config.other_mods.conflicts"));
                foreach (var conflict in conflicts)
                    page2.Add(ConfigItems.Display(conflict, string.Empty, () => string.Empty));

                page.Add(ConfigItems.Submenu(
                    Strings.Get("config.other_mods.conflicts"),
                    Strings.Format("config.other_mods.conflicts_detail", conflicts.Count),
                    page2));
            }

            foreach (var plugin in OtherPlugins())
            {
                if (!HasSettings(plugin)) continue;

                var metadata = plugin.Metadata;
                var label = $"{RichText.Clean(metadata.Name)} {metadata.Version}";
                page.Add(ConfigItems.Submenu(
                    label,
                    Strings.Format("config.other_mods.plugin_detail", metadata.GUID),
                    PluginPage(plugin, label)));
            }

            if (page.Items.Count == 0)
                page.Add(ConfigItems.Display(
                    Strings.Get("config.other_mods.none"), string.Empty, () => string.Empty));

            return page;
        }

        /// <summary>
        /// Plugins other than this one, in the order BepInEx loaded them. Sorted by name so the
        /// list is stable across launches — load order is not something a player can predict or
        /// would expect a settings list to follow.
        /// </summary>
        private static IEnumerable<PluginInfo> OtherPlugins()
        {
            var infos = Chainloader.PluginInfos;
            if (infos == null) yield break;

            var ordered = new List<PluginInfo>();
            foreach (var pair in infos)
            {
                var info = pair.Value;
                if (info?.Metadata == null) continue;
                if (string.Equals(info.Metadata.GUID, Plugin.Guid, StringComparison.OrdinalIgnoreCase))
                    continue;
                ordered.Add(info);
            }

            ordered.Sort((a, b) => string.Compare(
                a.Metadata.Name, b.Metadata.Name, StringComparison.CurrentCultureIgnoreCase));

            foreach (var info in ordered) yield return info;
        }

        private static bool HasSettings(PluginInfo plugin)
        {
            var config = ConfigOf(plugin);
            if (config == null) return false;

            foreach (var unused in config) return true;
            return false;
        }

        private static ConfigFile ConfigOf(PluginInfo plugin)
        {
            try
            {
                // A plugin whose constructor threw is listed but has no instance, and asking it
                // for a config must not take this menu down with it.
                return plugin.Instance?.Config;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static ConfigPage PluginPage(PluginInfo plugin, string title)
        {
            var page = new ConfigPage(title);
            var config = ConfigOf(plugin);
            if (config == null) return page;

            var sections = new Dictionary<string, List<KeyValuePair<ConfigDefinition, ConfigEntryBase>>>();
            var order = new List<string>();

            foreach (var pair in config)
            {
                var section = pair.Key.Section ?? string.Empty;
                if (!sections.TryGetValue(section, out var entries))
                {
                    entries = new List<KeyValuePair<ConfigDefinition, ConfigEntryBase>>();
                    sections[section] = entries;
                    order.Add(section);
                }

                entries.Add(new KeyValuePair<ConfigDefinition, ConfigEntryBase>(pair.Key, pair.Value));
            }

            order.Sort(StringComparer.CurrentCultureIgnoreCase);

            // One section is not a category, it is the whole list with an extra keypress in
            // front of it.
            if (order.Count == 1)
            {
                AddEntries(page, sections[order[0]]);
                return page;
            }

            foreach (var section in order)
            {
                var entries = sections[section];
                var label = SectionLabel(section);
                var sub = new ConfigPage(label);
                AddEntries(sub, entries);
                page.Add(ConfigItems.Submenu(
                    label,
                    Strings.Format("config.other_mods.section_detail", entries.Count),
                    sub));
            }

            return page;
        }

        /// <summary>
        /// Section names are decoration as often as they are text: Cult of QoL boxes every one
        /// of its thirty in en-dashes, as "── Game Speed ──", which a screen reader reads out
        /// as dashes on every single row.
        /// </summary>
        private static string SectionLabel(string section)
        {
            var clean = RichText.Clean(section).Trim();
            clean = clean.Trim('─', '-', '=', '*', '~', '_', ' ');
            return clean.Length == 0 ? Strings.Get("config.other_mods.unnamed_section") : clean;
        }

        private static void AddEntries(
            ConfigPage page, List<KeyValuePair<ConfigDefinition, ConfigEntryBase>> entries)
        {
            entries.Sort((a, b) => string.Compare(
                a.Key.Key, b.Key.Key, StringComparison.CurrentCultureIgnoreCase));

            if (entries.Count <= SplitSectionsLargerThan)
            {
                foreach (var entry in entries) page.Add(Row(entry.Key, entry.Value));
                return;
            }

            // Too many to arrow through. Split into runs and name each by the range it covers,
            // so the player can jump roughly where they mean to rather than scrolling blind.
            for (var start = 0; start < entries.Count; start += SplitSectionsLargerThan)
            {
                var count = Math.Min(SplitSectionsLargerThan, entries.Count - start);
                var sub = new ConfigPage(string.Empty);
                for (var i = start; i < start + count; i++)
                    sub.Add(Row(entries[i].Key, entries[i].Value));

                var label = Strings.Format(
                    "config.other_mods.range",
                    entries[start].Key.Key,
                    entries[start + count - 1].Key.Key);
                sub.Title = label;
                page.Add(ConfigItems.Submenu(
                    label, Strings.Format("config.other_mods.section_detail", count), sub));
            }
        }

        /// <summary>
        /// One setting, as the closest row this menu can offer. Anything with no editor becomes
        /// a read-only reading rather than disappearing — see <see cref="ConfigItemKind.Display"/>.
        /// </summary>
        private static ConfigItem Row(ConfigDefinition definition, ConfigEntryBase entry)
        {
            var label = RichText.Clean(definition.Key);
            var description = RichText.Clean(entry.Description?.Description ?? string.Empty);
            var type = entry.SettingType;

            if (type == typeof(bool))
            {
                return ConfigItems.RawToggle(
                    label, description,
                    () => Read(entry, false),
                    value => Write(entry, value));
            }

            if (type != null && type.IsEnum)
            {
                var names = Enum.GetNames(type);
                var values = Enum.GetValues(type);
                return ConfigItems.RawChoice(
                    label, description,
                    () => IndexOf(values, entry),
                    index =>
                    {
                        if (index >= 0 && index < names.Length)
                            Write(entry, Enum.Parse(type, names[index]));
                    },
                    Humanise(names));
            }

            if (type == typeof(int) || type == typeof(float))
            {
                if (TryRange(entry, out var minimum, out var maximum))
                {
                    var whole = type == typeof(int);
                    var span = maximum - minimum;
                    var step = whole ? 1f : Step(span);
                    return ConfigItems.RawSlider(
                        label, description,
                        () => Convert.ToSingle(entry.BoxedValue, CultureInfo.InvariantCulture),
                        value => Write(entry, whole
                            ? (object)Mathf.RoundToInt(value)
                            : value),
                        minimum, maximum, step,
                        value => whole
                            ? Mathf.RoundToInt(value).ToString(CultureInfo.CurrentCulture)
                            : value.ToString("0.##", CultureInfo.CurrentCulture));
                }
            }

            if (type == typeof(KeyCode) || type == typeof(KeyboardShortcut))
            {
                return ConfigItems.KeyBind(
                    label, description,
                    () => (int)ReadKey(entry),
                    value => WriteKey(entry, (KeyCode)value));
            }

            // Strings, colours, vectors, and any numeric setting whose author did not declare
            // a range: read it, do not pretend to edit it.
            return ConfigItems.Display(label, description, () => ValueText(entry));
        }

        /// <summary>
        /// The key a setting is bound to, whether it is stored as a bare <c>KeyCode</c> or as
        /// BepInEx's <c>KeyboardShortcut</c>.
        /// </summary>
        internal static KeyCode ReadKey(ConfigEntryBase entry)
        {
            try
            {
                var value = entry.BoxedValue;
                if (value is KeyCode direct) return direct;
                if (value is KeyboardShortcut shortcut) return shortcut.MainKey;
            }
            catch (Exception)
            {
            }

            return KeyCode.None;
        }

        /// <summary>
        /// Write a key back in whichever shape the setting already uses.
        ///
        /// A <c>KeyboardShortcut</c> is rebuilt from the key alone, dropping any modifiers it
        /// carried. That is deliberate and it is the honest behaviour for this menu: it
        /// captures one keypress, so claiming to preserve a Ctrl or Shift it never saw would
        /// be inventing state. Unbinding writes an empty shortcut rather than None, because
        /// that is what the type means by "nothing".
        /// </summary>
        internal static void WriteKey(ConfigEntryBase entry, KeyCode key)
        {
            try
            {
                if (entry.SettingType == typeof(KeyboardShortcut))
                {
                    entry.BoxedValue = key == KeyCode.None
                        ? new KeyboardShortcut()
                        : new KeyboardShortcut(key);
                    return;
                }

                entry.BoxedValue = key;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning(
                    $"[foreign config] could not rebind {entry.Definition.Section}/" +
                    $"{entry.Definition.Key}: {e.Message}");
            }
        }

        private static string[] Humanise(string[] names)
        {
            var result = new string[names.Length];
            for (var i = 0; i < names.Length; i++) result[i] = RichText.Humanise(names[i]);
            return result;
        }

        private static int IndexOf(Array values, ConfigEntryBase entry)
        {
            try
            {
                var current = entry.BoxedValue;
                for (var i = 0; i < values.Length; i++)
                {
                    if (Equals(values.GetValue(i), current)) return i;
                }
            }
            catch (Exception)
            {
            }

            return 0;
        }

        private static bool TryRange(ConfigEntryBase entry, out float minimum, out float maximum)
        {
            minimum = 0f;
            maximum = 1f;

            try
            {
                // AcceptableValueRange<T> is generic, so it is read through its base class's
                // own properties rather than by closing the generic over every numeric type.
                var range = entry.Description?.AcceptableValues;
                if (range == null) return false;

                var type = range.GetType();
                var minProperty = type.GetProperty("MinValue");
                var maxProperty = type.GetProperty("MaxValue");
                if (minProperty == null || maxProperty == null) return false;

                minimum = Convert.ToSingle(minProperty.GetValue(range, null), CultureInfo.InvariantCulture);
                maximum = Convert.ToSingle(maxProperty.GetValue(range, null), CultureInfo.InvariantCulture);
                return maximum > minimum;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Roughly a hundred steps across the range, rounded to something a player can hear the
        /// difference in rather than an arbitrary fraction.
        /// </summary>
        private static float Step(float span)
        {
            if (span <= 2f) return 0.05f;
            if (span <= 20f) return 0.5f;
            if (span <= 200f) return 5f;
            return Mathf.Max(1f, Mathf.Round(span / 100f));
        }

        private static T Read<T>(ConfigEntryBase entry, T fallback)
        {
            try
            {
                return entry.BoxedValue is T value ? value : fallback;
            }
            catch (Exception)
            {
                return fallback;
            }
        }

        private static void Write(ConfigEntryBase entry, object value)
        {
            try
            {
                // Through BoxedValue so the owning plugin's own SettingChanged handlers fire and
                // the value reaches its config file, exactly as if its own window had set it.
                entry.BoxedValue = value;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning(
                    $"[foreign config] could not set {entry.Definition.Section}/" +
                    $"{entry.Definition.Key}: {e.Message}");
            }
        }

        private static string ValueText(ConfigEntryBase entry)
        {
            try
            {
                var value = entry.BoxedValue;
                if (value == null) return Strings.Get("config.other_mods.unset");

                var text = RichText.Clean(value.ToString());
                return text.Length == 0 ? Strings.Get("config.other_mods.unset") : text;
            }
            catch (Exception)
            {
                return Strings.Get("config.other_mods.unreadable");
            }
        }
    }
}
