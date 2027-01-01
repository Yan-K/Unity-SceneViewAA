#if UNITY_EDITOR
using System;
using System.Runtime.CompilerServices;
#endif
using UnityEngine;
using UnityEngine.Rendering.Universal;

#if UNITY_EDITOR
[assembly: InternalsVisibleTo("YanK.SceneViewAntialiasing.URP.Editor")]
#endif

namespace YanK.Rendering
{
    /// <summary>
    /// URP hard-codes the Scene View camera's anti-aliasing to None. This feature sets it to the mode chosen on the toolbar.
    /// The editor adds it to the renderer in memory, so there is no need to add it to a Universal Renderer Data asset.
    /// Assets that already have it keep working. It does nothing in players.
    /// Needs the Scene View's Post Processing toggle on, since URP runs AA in its post stack.
    /// </summary>
    [DisallowMultipleRendererFeature("Scene View Anti-aliasing")]
    public sealed class SceneViewAntialiasingFeature : ScriptableRendererFeature
    {
#if UNITY_EDITOR
        /// <summary>The mode chosen on the toolbar. None when URP has nothing to do.</summary>
        internal static Func<AntialiasingMode> GetMode;
#endif

        public override void Create() { }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
#if UNITY_EDITOR
            ref var cameraData = ref renderingData.cameraData;
            if (cameraData.cameraType != CameraType.SceneView || GetMode == null)
                return;

            // Camera data is read when the renderer records the frame, which happens after this call.
            cameraData.antialiasing = GetMode();
            cameraData.antialiasingQuality = AntialiasingQuality.Medium;
#endif
        }
    }
}
