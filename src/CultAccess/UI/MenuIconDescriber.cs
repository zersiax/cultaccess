using System.Collections;
using System.Reflection;
using CultAccess.Localization;
using CultAccess.Util;
using HarmonyLib;
using I2.Loc;
using Lamb.UI;
using Lamb.UI.MainMenu;
using Lamb.UI.PauseMenu;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using src.UI.Menus.Achievements_Menu;

namespace CultAccess.UI
{
    /// <summary>
    /// Menu entries the game draws as pictures: achievement tiles, and the comic, Discord and
    /// bug-report buttons. Each had no text at all, so the generic reader fell back to the
    /// object's name. The achievement list read every tile as "[MMSelectable FIRST_DEATH]",
    /// which is the achievement's internal ID, and the three buttons read as a bare "button"
    /// (a public player's 0.2.2 log, December 2026).
    /// </summary>
    internal static class MenuIconDescriber
    {
        private static readonly FieldInfo MainMenuComic =
            Resolve(typeof(UIMainMenuController), "_comicButton");
        private static readonly FieldInfo MainMenuDiscord =
            Resolve(typeof(UIMainMenuController), "_discordButton");
        private static readonly FieldInfo PauseMenuDiscord =
            Resolve(typeof(UIPauseMenuController), "_discordButton");
        private static readonly FieldInfo PauseMenuBugReport =
            Resolve(typeof(UIPauseMenuController), "_bugReportButton");

        private static readonly FieldInfo AdList = Resolve(typeof(MenuAdController), "ads");
        private static readonly FieldInfo AdIndex = Resolve(typeof(MenuAdController), "index");
        private static readonly FieldInfo AdButtonText = Resolve(typeof(MenuAdController), "buttonText");
        private static readonly FieldInfo AdMessageTerm =
            AccessTools.Field(typeof(MenuAdController.Ad), "messageTerm");

        /// <summary>
        /// The main menu's store banner (English only). It rotates through ads every ten seconds
        /// by cross-fading two message slots, and both slots stay in the hierarchy, so the
        /// generic reader read the outgoing ad and the incoming one together: "New Store Items!,
        /// DLC Coming Soon!, Store, button" (public player's log). Only the current ad is read,
        /// from the controller's own list, and pressing it opens a web page.
        /// </summary>
        internal static bool TryDescribeStoreAd(Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            var ad = selectable.GetComponent<MenuAdController>();
            if (ad == null) return false;

            var button = string.Empty;
            if (AdButtonText?.GetValue(ad) is TMP_Text text && text != null)
                button = RichText.Clean(text.text);
            if (button.Length == 0) button = Strings.Get("menu.store");

            var message = RichText.TrimTrailingPunctuation(CurrentAdMessage(ad));
            description = message.Length == 0
                ? Strings.Format("menu.store_ad_plain", button)
                : Strings.Format("menu.store_ad", button, message);
            return true;
        }

        private static readonly FieldInfo DlcActivatedIcon = Resolve(typeof(DLCSlot), "activatedIcon");

        /// <summary>
        /// A pack in the main menu's DLC list. One you own shows a picture-only "activated" icon
        /// and is greyed out, so it never takes focus; one you don't is a button that opens its
        /// Steam store page in the Steam overlay (<c>DLCSlot</c>). It read as "Pilgrim Edition,
        /// button", which says neither.
        /// </summary>
        internal static bool TryDescribeDlcSlot(Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            var slot = selectable.GetComponent<DLCSlot>();
            if (slot == null) return false;

            var name = SelectableDescriber.ExtractLabel(selectable);
            if (name.Length == 0) name = RichText.Humanise(selectable.gameObject.name);

            var owned = DlcActivatedIcon?.GetValue(slot) is GameObject icon && icon != null && icon.activeSelf;
            description = Strings.Format(owned ? "menu.dlc_owned" : "menu.dlc_not_owned", name);
            return true;
        }

        private static string CurrentAdMessage(MenuAdController controller)
        {
            try
            {
                if (!(AdList?.GetValue(controller) is IList ads) || ads.Count == 0) return string.Empty;
                if (!(AdIndex?.GetValue(controller) is int index)) return string.Empty;
                if (index < 0 || index >= ads.Count) return string.Empty;

                // A built-in ad holds a localisation term, a downloaded one holds its text.
                var term = AdMessageTerm?.GetValue(ads[index]) as string;
                if (string.IsNullOrEmpty(term)) return string.Empty;

                var translated = Translate(term);
                return translated.Length > 0 ? translated : RichText.Clean(term);
            }
            catch (System.Exception)
            {
                return string.Empty;
            }
        }

        internal static bool TryDescribe(Selectable selectable, out string description)
        {
            description = null;
            if (selectable == null) return false;

            var achievement = selectable.GetComponent<AchievementItem>();
            if (achievement == null) return false;

            description = DescribeAchievement(achievement);
            return true;
        }

        /// <summary>
        /// The name of a picture-only button, or empty. A label only: the generic reader still
        /// adds the role and availability, so these read like every other button.
        /// </summary>
        internal static string IconButtonLabel(Selectable selectable)
        {
            if (selectable == null) return string.Empty;

            var key = IconButtonKey(selectable);
            return key == null ? string.Empty : Strings.Get(key);
        }

        /// <summary>
        /// The same rule as the game's own info card: a hidden achievement keeps its name and
        /// description secret until it is unlocked, and says only that it is hidden.
        /// </summary>
        private static string DescribeAchievement(AchievementItem item)
        {
            string name;
            string detail;
            if (!item.IsHidden || item.Unlocked)
            {
                name = Translate($"Achievements/{item.AchievementID}");
                detail = Translate($"Achievements/{item.AchievementID}/Description");
            }
            else
            {
                name = Translate("UI/AchievementsMenu/Hidden");
                detail = Translate("UI/AchievementsMenu/Hidden/Description");
            }

            if (name.Length == 0) name = RichText.HumaniseKey(item.AchievementID);

            Position(item, out var position, out var count);
            var summary = Strings.Format(
                item.Unlocked ? "achievement.unlocked" : "achievement.locked", name, position, count);

            return detail.Length == 0
                ? summary
                : Strings.Format("achievement.with_description", summary, detail);
        }

        /// <summary>
        /// Place among the tiles of its own group. The menu shows four groups (base game,
        /// relics, sins, DLC), each in its own container, so position is counted there.
        /// </summary>
        private static void Position(AchievementItem item, out int position, out int count)
        {
            position = 0;
            count = 0;

            var parent = item.transform.parent;
            if (parent == null) return;

            for (var i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (!child.gameObject.activeInHierarchy) continue;
                if (child.GetComponent<AchievementItem>() == null) continue;

                count++;
                if (child == item.transform) position = count;
            }
        }

        private static string IconButtonKey(Selectable selectable)
        {
            var mainMenu = selectable.GetComponentInParent<UIMainMenuController>();
            if (mainMenu != null)
            {
                if (Is(MainMenuComic, mainMenu, selectable)) return "menu.button.comic";
                if (Is(MainMenuDiscord, mainMenu, selectable)) return "menu.button.discord";
                return null;
            }

            var pauseMenu = selectable.GetComponentInParent<UIPauseMenuController>();
            if (pauseMenu != null)
            {
                if (Is(PauseMenuDiscord, pauseMenu, selectable)) return "menu.button.discord";
                if (Is(PauseMenuBugReport, pauseMenu, selectable)) return "menu.button.report_bug";
            }

            return null;
        }

        private static bool Is(FieldInfo field, object owner, Selectable selectable)
        {
            if (field == null) return false;
            return ReferenceEquals(field.GetValue(owner) as MMButton, selectable);
        }

        private static string Translate(string term)
        {
            try
            {
                var translated = LocalizationManager.GetTranslation(term);
                return RichText.IsUsableLocalization(translated, term)
                    ? RichText.Clean(translated)
                    : string.Empty;
            }
            catch (System.Exception)
            {
                return string.Empty;
            }
        }

        private static FieldInfo Resolve(System.Type type, string name)
        {
            var field = AccessTools.Field(type, name);
            if (field == null)
                Plugin.Log.LogWarning($"[menu icons] {type.Name}.{name} not found; that button reads unlabelled.");
            return field;
        }
    }
}
