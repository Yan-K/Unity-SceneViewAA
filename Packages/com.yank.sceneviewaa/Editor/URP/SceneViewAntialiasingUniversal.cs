using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using YanK.Rendering;

namespace YanK
{
    /// <summary>
    /// Anti-aliasing for the Scene View in URP. Puts a <see cref="SceneViewAntialiasingFeature"/> into the renderer while
    /// it draws a Scene View and takes it out again, so that no asset changes and other cameras are not affected.
    /// </summary>
    [InitializeOnLoad]
    internal static class SceneViewAntialiasingUniversal
    {
        // The features of the renderer itself, not those of its asset. URP fills the list each time it creates a renderer.
        private static readonly PropertyInfo s_RendererFeatures =
            typeof(ScriptableRenderer).GetProperty("rendererFeatures", BindingFlags.Instance | BindingFlags.NonPublic);

        private static SceneViewAntialiasingFeature s_Feature;
        private static List<ScriptableRendererFeature> s_AddedTo;

        static SceneViewAntialiasingUniversal()
        {
            SceneViewAntialiasingFeature.GetMode = GetMode;
            SceneViewAntialiasingToolbar.IsUniversalPipeline = () => UniversalRenderPipeline.asset != null;
            SceneViewAntialiasingToolbar.UniversalNote = GetNote;

            RenderPipelineManager.beginCameraRendering += BeforeCamera;
            RenderPipelineManager.endCameraRendering += AfterCamera;
            AssemblyReloadEvents.beforeAssemblyReload += () =>
            {
                RemoveFeature();
                Object.DestroyImmediate(s_Feature);
            };
        }

        private static AntialiasingMode GetMode()
        {
            switch (SceneViewAntialiasingSettings.Mode)
            {
                case SceneViewAntialiasingMode.Fxaa: return AntialiasingMode.FastApproximateAntialiasing;
                case SceneViewAntialiasingMode.Smaa: return AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                default: return AntialiasingMode.None;
            }
        }

        private static void BeforeCamera(ScriptableRenderContext context, Camera camera)
        {
            if (camera.cameraType != CameraType.SceneView)
                return;

            // Still there when an exception kept URP from finishing the last Scene View.
            RemoveFeature();

            var asset = UniversalRenderPipeline.asset;
            if (asset == null || GetMode() == AntialiasingMode.None)
                return;

            // URP draws every Scene View with the default renderer.
            var renderer = asset.scriptableRenderer;
            if (renderer == null || !(s_RendererFeatures?.GetValue(renderer) is List<ScriptableRendererFeature> features))
                return;

            if (s_Feature == null)
            {
                s_Feature = ScriptableObject.CreateInstance<SceneViewAntialiasingFeature>();
                s_Feature.name = "Scene View Anti-aliasing";
                s_Feature.hideFlags = HideFlags.HideAndDontSave;
            }

            features.Add(s_Feature);
            s_AddedTo = features;
        }

        private static void AfterCamera(ScriptableRenderContext context, Camera camera)
        {
            if (camera.cameraType == CameraType.SceneView)
                RemoveFeature();
        }

        private static void RemoveFeature()
        {
            s_AddedTo?.Remove(s_Feature);
            s_AddedTo = null;
        }

        private static string GetNote(SceneView view)
        {
            if (view != null && !view.sceneViewState.imageEffectsEnabled)
                return " (turn on Post Processing in the Scene View)";
            if (view != null && view.cameraMode.drawMode == DrawCameraMode.Wireframe)
                return " (no effect in Wireframe)";

            var data = GetRendererData();
            if (data == null)
                return "";

            using (var serialized = new SerializedObject(data))
            {
                // Universal Renderer Data has the first name, 2D Renderer Data the second.
                var postProcessing = serialized.FindProperty("postProcessData") ?? serialized.FindProperty("m_PostProcessData");
                if (postProcessing != null && postProcessing.objectReferenceValue == null)
                    return " (Post-processing is off in the Renderer)";

                // Only in newer versions of URP.
                var tileOnly = serialized.FindProperty("m_TileOnlyMode");
                return tileOnly != null && tileOnly.boolValue ? " (no effect in Tile-Only Mode)" : "";
            }
        }

        private static Object GetRendererData()
        {
            using (var serialized = new SerializedObject(UniversalRenderPipeline.asset))
            {
                var list = serialized.FindProperty("m_RendererDataList");
                var index = serialized.FindProperty("m_DefaultRendererIndex");
                return list != null && index != null && index.intValue >= 0 && index.intValue < list.arraySize
                    ? list.GetArrayElementAtIndex(index.intValue).objectReferenceValue
                    : null;
            }
        }
    }
}
