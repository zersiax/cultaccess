using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CultAccess.Diagnostics
{
    /// <summary>
    /// Clock times for quitting, because the log has none. Reported 2026-12-13: the game took
    /// minutes to close, showing the Devolver logo, and the log ended inside this mod's
    /// shutdown, which logs nothing after its first step. Whether that time is spent in this
    /// mod, in another plugin or in the game's own teardown could not be told apart.
    ///
    /// So the moment the game starts quitting, each step of this mod's shutdown, and any
    /// scene that loads, are logged with the wall clock and the time since the quit began.
    /// Comparing the last line with the log file's modified time says where the rest went.
    /// </summary>
    internal static class ShutdownTiming
    {
        private static readonly Stopwatch SinceQuit = new Stopwatch();
        private static long _lastMark;
        private static bool _subscribed;

        internal static void Initialize()
        {
            if (_subscribed) return;

            Application.quitting += OnQuitting;
            SceneManager.sceneLoaded += OnSceneLoaded;
            _subscribed = true;
        }

        /// <summary>One step of the mod's own shutdown.</summary>
        internal static void Mark(string step)
        {
            var now = SinceQuit.ElapsedMilliseconds;
            Plugin.Log.LogInfo(
                $"[shutdown] step={step} at={Clock()} sinceQuit={(SinceQuit.IsRunning ? now + "ms" : "not-quitting")} " +
                $"sinceLastStep={now - _lastMark}ms");
            _lastMark = now;
        }

        private static void OnQuitting()
        {
            SinceQuit.Restart();
            _lastMark = 0;
            Plugin.Log.LogInfo($"[shutdown] quit began at={Clock()} frame={Time.frameCount}");
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Plugin.Log.LogInfo(
                $"[clock] scene loaded name=\"{scene.name}\" mode={mode} at={Clock()}" +
                (SinceQuit.IsRunning ? $" sinceQuit={SinceQuit.ElapsedMilliseconds}ms" : string.Empty));
        }

        private static string Clock() => DateTime.Now.ToString("HH:mm:ss.fff");
    }
}
