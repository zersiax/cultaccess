using System;
using System.Collections.Generic;
using CultAccess.Localization;
using CultAccess.Util;
using I2.Loc;

namespace CultAccess.Status
{
    /// <summary>
    /// A ranch animal's state in words, for every place the game shows it as a picture
    /// (Woolhaven). Read from the game's code (1.5.26.1060), not yet heard in game.
    ///
    /// Above each animal the game draws a warning icon with a progress ring for three states,
    /// each tested on <see cref="StructuresData.Ranchable_Animal"/>:
    /// - starving, <c>RanchableStarvingWarning</c>: <c>Satiation</c> at 25 or below;
    /// - injured, <c>RanchableInjuredWarning</c>: <c>Injured</c> above zero, a recovery timer;
    /// - feral, <c>RanchableFeralWarning</c>: <c>Ailment</c> is Feral.
    /// None is drawn for a dead animal. Stinky is the fourth <c>Ailment</c>; it has its own
    /// command group on the animal's wheel, so it is a state the player acts on.
    /// The ranch menus draw hunger and adoration as bars (<c>Satiation / 100</c> and
    /// <c>Adoration / 100</c>).
    /// </summary>
    internal static class AnimalStatus
    {
        private const float StarvingAt = 25f;

        /// <summary>The name the game shows: the given name, else the kind of animal.</summary>
        internal static string Name(StructuresData.Ranchable_Animal animal)
        {
            if (animal == null) return string.Empty;

            try
            {
                var name = RichText.Clean(animal.GetName());
                if (name.Length > 0) return name;
            }
            catch (Exception)
            {
                // Falls through to the kind of animal.
            }

            return GameNames.Item(animal.Type);
        }

        /// <summary>The warning icons over the animal, in words. Empty when there are none.</summary>
        internal static string Warnings(StructuresData.Ranchable_Animal animal)
        {
            if (animal == null) return string.Empty;
            if (animal.State == Interaction_Ranchable.State.Dead) return Strings.Get("animal.dead");

            var warnings = new List<string>(4);
            if (animal.Satiation <= StarvingAt) warnings.Add(Strings.Get("animal.starving"));
            if (animal.Injured > 0f) warnings.Add(Strings.Get("animal.injured"));
            if (animal.Ailment == Interaction_Ranchable.Ailment.Feral) warnings.Add(Strings.Get("animal.feral"));
            if (animal.Ailment == Interaction_Ranchable.Ailment.Stinky) warnings.Add(Strings.Get("animal.stinky"));
            return string.Join(", ", warnings.ToArray());
        }

        /// <summary>Name and level, then any warnings: what a glance at the animal shows.</summary>
        internal static string Summary(StructuresData.Ranchable_Animal animal)
        {
            if (animal == null) return string.Empty;

            var named = Strings.Format("animal.name_level", Name(animal), animal.Level);
            var warnings = Warnings(animal);
            return warnings.Length == 0 ? named : Strings.Format("text.sentences", named, warnings);
        }

        /// <summary>The bars and the age, as the ranch menus show them.</summary>
        internal static string Details(StructuresData.Ranchable_Animal animal)
        {
            if (animal == null) return string.Empty;

            var bars = Strings.Format(
                "animal.bars", Percent(animal.Satiation), Percent(animal.Adoration));
            var age = Age(animal.Age);
            return age.Length == 0 ? bars : Strings.Format("animal.bars_age", bars, age);
        }

        /// <summary>The game's own "Age" wording, as the ranch menu writes it.</summary>
        private static string Age(int age)
        {
            try
            {
                var format = ScriptLocalization.UI_FollowerInfo.Age;
                if (!string.IsNullOrEmpty(format)) return RichText.Clean(string.Format(format, age));
            }
            catch (Exception)
            {
                // A malformed translation falls back to the mod's wording.
            }

            return Strings.Format("animal.age", age);
        }

        private static int Percent(float outOfHundred)
        {
            var value = (int)Math.Round(outOfHundred);
            return value < 0 ? 0 : value > 100 ? 100 : value;
        }
    }
}
