using System.Reflection;
using CultAccess.Localization;
using CultAccess.Util;
using HarmonyLib;
using I2.Loc;
using Lamb.UI;
using Lamb.UI.MainMenu;
using Lamb.UI.PauseMenu;
using UnityEngine.UI;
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
