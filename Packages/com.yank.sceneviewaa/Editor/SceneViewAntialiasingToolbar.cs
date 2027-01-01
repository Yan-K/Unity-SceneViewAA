using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Toolbars;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace YanK
{
    /// <summary>
    /// The "AA" dropdown on the Scene View toolbar. Unity creates one for each Scene View.
    /// Hidden in render pipelines other than the Built-in one and URP, because it does nothing there.
    /// </summary>
    [Overlay(typeof(SceneView), "yank-scene-view-antialiasing", "Anti-aliasing", true,
        defaultDockZone = DockZone.TopToolbar, defaultDockPosition = DockPosition.Bottom)]
    internal sealed class SceneViewAntialiasingToolbar : ToolbarOverlay
    {
        // Saved per project. Tells a toolbar that was hidden here from one that the user hid.
        private const string HiddenKey = "YanK.SceneViewAntialiasing.HiddenForPipeline";

        /// <summary>The URP assembly sets these two. It is not compiled in projects without URP.</summary>
        internal static Func<bool> IsUniversalPipeline = () => false;

        /// <summary>Why FXAA and SMAA have no effect in this Scene View, or nothing.</summary>
        internal static Func<SceneView, string> UniversalNote = _ => "";

        private static readonly List<SceneViewAntialiasingToolbar> s_Toolbars = new List<SceneViewAntialiasingToolbar>();

        public SceneViewAntialiasingToolbar() : base(SceneViewAntialiasingDropdown.Id) { }

        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            RenderPipelineManager.activeRenderPipelineTypeChanged += UpdateVisibility;
        }

        public override void OnCreated()
        {
            s_Toolbars.Add(this);
            // Unity restores the saved visibility after this call.
            EditorApplication.delayCall += UpdateVisibility;
        }

        public override void OnWillBeDestroyed()
        {
            s_Toolbars.Remove(this);
        }

        private static void UpdateVisibility()
        {
            bool wasHidden = EditorUserSettings.GetConfigValue(HiddenKey) == "1";
            if (SceneViewAntialiasingSettings.IsBuiltinPipeline || IsUniversalPipeline())
            {
                if (!wasHidden)
                    return;

                foreach (var toolbar in s_Toolbars)
                    toolbar.displayed = true;
                EditorUserSettings.SetConfigValue(HiddenKey, null);
                return;
            }

            foreach (var toolbar in s_Toolbars)
            {
                if (!toolbar.displayed)
                    continue;

                toolbar.displayed = false;
                EditorUserSettings.SetConfigValue(HiddenKey, "1");
            }
        }
    }

    [EditorToolbarElement(Id, typeof(SceneView))]
    internal sealed class SceneViewAntialiasingDropdown : EditorToolbarDropdown, IAccessContainerWindow
    {
        public const string Id = "YanK/SceneViewAntialiasing";

        public EditorWindow containerWindow { get; set; }

        public SceneViewAntialiasingDropdown()
        {
            tooltip = "Scene View anti-aliasing";
            clicked += ShowMenu;
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                SceneViewAntialiasingSettings.ModeChanged += Refresh;
                Refresh();
            });
            RegisterCallback<DetachFromPanelEvent>(_ => SceneViewAntialiasingSettings.ModeChanged -= Refresh);
        }

        private void Refresh()
        {
            text = "AA: " + Label(SceneViewAntialiasingSettings.Mode);
        }

        private void ShowMenu()
        {
            var menu = new GenericMenu();
            AddItem(menu, SceneViewAntialiasingMode.Off);
            menu.AddSeparator("");
            string note = SceneViewAntialiasingToolbar.IsUniversalPipeline()
                ? SceneViewAntialiasingToolbar.UniversalNote(containerWindow as SceneView)
                : "";
            AddItem(menu, SceneViewAntialiasingMode.Fxaa, note);
            AddItem(menu, SceneViewAntialiasingMode.Smaa, note);
            // Only the Built-in Render Pipeline has MSAA. It can still be the current mode, chosen in another project.
            if (SceneViewAntialiasingSettings.IsBuiltinPipeline)
                AddItem(menu, SceneViewAntialiasingMode.Msaa, MsaaNote());
            else if (SceneViewAntialiasingSettings.Mode == SceneViewAntialiasingMode.Msaa)
                AddItem(menu, SceneViewAntialiasingMode.Msaa, " (only in the Built-in Render Pipeline)");
            menu.DropDown(worldBound);
        }

        // Unity takes the sample count from the current Quality level.
        private string MsaaNote()
        {
#if !UNITY_7000_0_OR_NEWER
            var camera = (containerWindow as SceneView)?.camera;
            if (camera != null && camera.actualRenderingPath == RenderingPath.DeferredShading)
                return " (no effect in Deferred)";
#endif

            return QualitySettings.antiAliasing > 1 ? "" : " (off in Quality settings)";
        }

        private static void AddItem(GenericMenu menu, SceneViewAntialiasingMode mode, string note = "")
        {
            menu.AddItem(new GUIContent(Label(mode) + note), SceneViewAntialiasingSettings.Mode == mode,
                () => SceneViewAntialiasingSettings.Mode = mode);
        }

        private static string Label(SceneViewAntialiasingMode mode)
        {
            switch (mode)
            {
                case SceneViewAntialiasingMode.Fxaa: return "FXAA";
                case SceneViewAntialiasingMode.Smaa: return "SMAA";
                case SceneViewAntialiasingMode.Msaa: return "MSAA";
                default: return "Off";
            }
        }
    }
}
