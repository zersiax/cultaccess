using System.Collections.Generic;
using HarmonyLib;

namespace CultAccess.Diagnostics
{
    /// <summary>
    /// Logs the game's own answer each time it asks Steam whether a DLC is owned, once per
    /// distinct answer. The DLCs' content ships in the base install, so there is no file to look
    /// for: ownership is only known to the running game, and a player's log needs to say which
    /// DLC areas they can reach. Woolhaven is the one the game calls the Major DLC (Steam app
    /// 3840050).
    ///
    /// Passive on purpose. Calling these from the mod would call <c>SteamAPI.Init</c> on the
    /// mod's schedule instead of the game's.
    /// </summary>
    [HarmonyPatch]
    internal static class DlcOwnership
    {
        private static readonly Dictionary<string, bool> Logged = new Dictionary<string, bool>();

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.AuthenticateMajorDLC))]
        private static void AfterMajor(bool __result) => Record("Woolhaven (major)", __result);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.AuthenticatePilgrimDLC))]
        private static void AfterPilgrim(bool __result) => Record("Pilgrim", __result);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.AuthenticateSinfulDLC))]
        private static void AfterSinful(bool __result) => Record("Sinful", __result);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.AuthenticateHereticDLC))]
        private static void AfterHeretic(bool __result) => Record("Heretic", __result);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.AuthenticateCultistDLC))]
        private static void AfterCultist(bool __result) => Record("Cultist", __result);

        private static void Record(string dlc, bool owned)
        {
            if (Logged.TryGetValue(dlc, out var previous) && previous == owned) return;

            Logged[dlc] = owned;
            Plugin.Log.LogInfo($"[dlc] {dlc} owned={owned}");
        }
    }
}
