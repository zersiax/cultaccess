using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace CultAccess.Speech
{
    /// <summary>
    /// Speaks through Prism (github.com/ethindp/prism), which reaches NVDA, JAWS, ZoomText,
    /// ZDSR, SenseReader, PC-Talker and others itself, and falls back to OneCore or SAPI
    /// voices when no screen reader is running. One bundled prism.dll, no adapter DLLs: it
    /// talks to NVDA over NVDA's own RPC interface, so nvdaControllerClient is not needed.
    /// </summary>
    internal sealed class PrismProvider : ISpeechProvider
    {
        private const string Dll = "prism.dll";

        // PrismBackendFeature bit, from prism.h.
        private const ulong SupportsBrailleFeature = 1UL << 4;

        private readonly object _gate = new object();
        private readonly HashSet<int> _reportedErrors = new HashSet<int>();
        private IntPtr _context;
        private IntPtr _backend;
        private bool _braille;

        public string Name { get; private set; } = "Prism";

        // The C API: every function is cdecl, text is null-terminated UTF-8, bool is one byte,
        // and PrismError is a C enum, so int.
        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr prism_init(IntPtr config);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern void prism_shutdown(IntPtr context);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr prism_version_string();

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr prism_registry_create_best(IntPtr context);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern void prism_backend_free(IntPtr backend);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr prism_backend_name(IntPtr backend);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern ulong prism_backend_get_features(IntPtr backend);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern int prism_backend_speak(
            IntPtr backend, byte[] text, [MarshalAs(UnmanagedType.I1)] bool interrupt);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern int prism_backend_braille(IntPtr backend, byte[] text);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern int prism_backend_stop(IntPtr backend);

        [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr prism_error_string(int error);

        public bool TryInitialize(string nativeDir)
        {
            if (!NativeLoader.TryPreload(nativeDir, Dll)) return false;

            try
            {
                // A null configuration binds the context to Prism's built-in backends and
                // starts no availability-polling thread.
                _context = prism_init(IntPtr.Zero);
                if (_context == IntPtr.Zero)
                {
                    Plugin.Log.LogWarning("Prism did not start (prism_init returned nothing).");
                    return false;
                }

                // Screen readers rank above speech engines, so this is the running screen
                // reader if there is one and a Windows voice otherwise. It comes initialised.
                _backend = prism_registry_create_best(_context);
                if (_backend == IntPtr.Zero)
                {
                    Plugin.Log.LogWarning("Prism found no screen reader and no Windows voice.");
                    Dispose();
                    return false;
                }

                var backendName = Utf8(prism_backend_name(_backend)) ?? "unknown";
                _braille = (prism_backend_get_features(_backend) & SupportsBrailleFeature) != 0;
                Name = $"{backendName} through Prism";
                Plugin.Log.LogInfo(
                    $"Prism {Utf8(prism_version_string())}: backend {backendName}, braille={_braille}");
                return true;
            }
            catch (Exception e)
            {
                Plugin.Log.LogWarning($"Prism initialisation failed: {e.Message}");
                Dispose();
                return false;
            }
        }

        public void Speak(string text, bool interrupt)
        {
            lock (_gate)
            {
                if (_backend == IntPtr.Zero) return;
                Check("speak", prism_backend_speak(_backend, ToUtf8(text), interrupt));
            }
        }

        public bool SupportsBraille => _braille;

        public void Braille(string text)
        {
            lock (_gate)
            {
                if (_backend == IntPtr.Zero || !_braille) return;
                Check("braille", prism_backend_braille(_backend, ToUtf8(text)));
            }
        }

        public void Silence()
        {
            lock (_gate)
            {
                if (_backend == IntPtr.Zero) return;
                Check("stop", prism_backend_stop(_backend));
            }
        }

        public void Dispose()
        {
            lock (_gate)
            {
                // Prism lives outside the game's engine, so unlike the FMOD sounds it is still
                // ours to release when the plugin is destroyed on quit.
                if (_backend != IntPtr.Zero)
                {
                    try { prism_backend_free(_backend); } catch { /* shutting down anyway */ }
                    _backend = IntPtr.Zero;
                }
                if (_context != IntPtr.Zero)
                {
                    try { prism_shutdown(_context); } catch { /* shutting down anyway */ }
                    _context = IntPtr.Zero;
                }
            }
        }

        /// <summary>
        /// Logs a failed call once per error code. A screen reader that has gone away would
        /// otherwise fail every line, and the log would be nothing else.
        /// </summary>
        private void Check(string call, int error)
        {
            if (error == 0 || !_reportedErrors.Add(error)) return;
            string meaning;
            try { meaning = Utf8(prism_error_string(error)); }
            catch { meaning = null; }
            Plugin.Log.LogWarning(
                $"Prism {call} failed: {meaning ?? "error " + error} (further failures with this error are not logged)");
        }

        private static byte[] ToUtf8(string text)
        {
            text = text ?? string.Empty;
            var count = Encoding.UTF8.GetByteCount(text);
            var bytes = new byte[count + 1];
            Encoding.UTF8.GetBytes(text, 0, text.Length, bytes, 0);
            return bytes;
        }

        private static string Utf8(IntPtr pointer)
        {
            if (pointer == IntPtr.Zero) return null;
            var length = 0;
            while (Marshal.ReadByte(pointer, length) != 0) length++;
            var bytes = new byte[length];
            Marshal.Copy(pointer, bytes, 0, length);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
