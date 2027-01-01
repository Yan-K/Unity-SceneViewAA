using System;
using UnityEditor;
using UnityEngine.Rendering;

namespace YanK
{
    internal enum SceneViewAntialiasingMode
    {
        Off,
        Fxaa,
        Smaa,
        Msaa,
    }

    /// <summary>
    /// The mode chosen on the toolbar. Every Scene View and every project on this computer shares it.
    /// </summary>
    internal static class SceneViewAntialiasingSettings
    {
        private const string PrefKey = "YanK.SceneViewAntialiasing.Mode";

        private static SceneViewAntialiasingMode s_Mode;

        internal static event Action ModeChanged;

        internal static SceneViewAntialiasingMode Mode
        {
            get => s_Mode;
            set
            {
                if (s_Mode == value)
                    return;

                s_Mode = value;
                EditorPrefs.SetString(PrefKey, value.ToString());
                SceneView.RepaintAll();
                ModeChanged?.Invoke();
            }
        }

        // Unity 7 has no Built-in Render Pipeline: without a Render Pipeline Asset, cameras draw nothing.
        internal static bool IsBuiltinPipeline =>
#if UNITY_7000_0_OR_NEWER
            false;
#else
            GraphicsSettings.currentRenderPipeline == null;
#endif

        static SceneViewAntialiasingSettings()
        {
            Enum.TryParse(EditorPrefs.GetString(PrefKey), out s_Mode);
        }
    }
}
