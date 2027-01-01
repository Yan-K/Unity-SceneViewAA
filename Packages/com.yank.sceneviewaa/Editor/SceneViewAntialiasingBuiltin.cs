#if !UNITY_7000_0_OR_NEWER
using UnityEditor;
using UnityEngine;

namespace YanK
{
    /// <summary>
    /// Anti-aliasing for the Scene View in the Built-in Render Pipeline. Only the scene itself is smoothed.
    /// Unity draws the selection outline, gizmos and handles afterwards.
    /// FXAA and SMAA filter the finished image. MSAA is Unity's own, see <see cref="SceneViewAntialiasingCamera"/>.
    /// </summary>
    [InitializeOnLoad]
    internal static class SceneViewAntialiasingBuiltin
    {
        // Pass order in SceneViewAntialiasing.shader.
        private const int PassCopy = 0, PassCopyGamma = 1, PassFxaa = 2, PassEdges = 3, PassWeights = 4, PassBlend = 5, PassDepth = 6;

        private static readonly int BlendId = Shader.PropertyToID("_BlendTex");

        private static Material s_Material;

        static SceneViewAntialiasingBuiltin()
        {
            SceneViewAntialiasingCamera.WriteDepth = WriteDepth;
            SceneView.beforeSceneGui += UpdateMsaa;
            // Only called in the Built-in Render Pipeline.
            Camera.onPostRender += AfterCamera;
            AssemblyReloadEvents.beforeAssemblyReload += () => Object.DestroyImmediate(s_Material);
        }

        private static void UpdateMsaa(SceneView view)
        {
            if (Event.current.type != EventType.Repaint)
                return;

            bool enable = SceneViewAntialiasingSettings.Mode == SceneViewAntialiasingMode.Msaa && SceneViewAntialiasingSettings.IsBuiltinPipeline;
            var component = view.camera.GetComponent<SceneViewAntialiasingCamera>();
            if (enable && component == null)
                view.camera.gameObject.AddComponent<SceneViewAntialiasingCamera>();
            else if (!enable && component != null)
                Object.DestroyImmediate(component);
        }

        private static void WriteDepth(RenderTexture target)
        {
            if (!LoadMaterial())
                return;

            Graphics.SetRenderTarget(target);
            s_Material.SetPass(PassDepth);
            Graphics.DrawProceduralNow(MeshTopology.Triangles, 3);
        }

        private static void AfterCamera(Camera camera)
        {
            if (camera.cameraType != CameraType.SceneView)
                return;

            var target = camera.targetTexture;
            bool fxaa = SceneViewAntialiasingSettings.Mode == SceneViewAntialiasingMode.Fxaa;
            bool smaa = SceneViewAntialiasingSettings.Mode == SceneViewAntialiasingMode.Smaa;
            if (target == null || !(fxaa || smaa) || !LoadMaterial())
                return;

            if (fxaa)
                RenderFxaa(target);
            else
                RenderSmaa(target);

            Graphics.SetRenderTarget(target);
        }

        private static bool LoadMaterial()
        {
            if (s_Material != null)
                return true;

            // Null while the shader is still importing. The next frame tries again.
            var shader = Shader.Find("Hidden/YanK/SceneViewAntialiasing");
            if (shader == null)
                return false;

            s_Material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
            return true;
        }

        private static void RenderFxaa(RenderTexture target)
        {
            var color = GetTemporary(target, RenderTextureReadWrite.Linear);
            Graphics.Blit(target, color, s_Material, PassCopyGamma);
            Graphics.Blit(color, target, s_Material, PassFxaa);
            RenderTexture.ReleaseTemporary(color);
        }

        private static void RenderSmaa(RenderTexture target)
        {
            var color = GetTemporary(target, RenderTextureReadWrite.Default);
            var edges = GetTemporary(target, RenderTextureReadWrite.Linear);
            var weights = GetTemporary(target, RenderTextureReadWrite.Linear);

            Graphics.Blit(target, color, s_Material, PassCopy);
            // The edge pass skips pixels that are not on an edge, so they must start empty.
            Graphics.SetRenderTarget(edges);
            GL.Clear(false, true, Color.clear);
            Graphics.Blit(color, edges, s_Material, PassEdges);
            Graphics.Blit(edges, weights, s_Material, PassWeights);
            s_Material.SetTexture(BlendId, weights);
            Graphics.Blit(color, target, s_Material, PassBlend);

            RenderTexture.ReleaseTemporary(color);
            RenderTexture.ReleaseTemporary(edges);
            RenderTexture.ReleaseTemporary(weights);
        }

        private static RenderTexture GetTemporary(RenderTexture target, RenderTextureReadWrite readWrite)
        {
            var texture = RenderTexture.GetTemporary(target.width, target.height, 0, RenderTextureFormat.ARGB32, readWrite);
            texture.filterMode = FilterMode.Bilinear;
            return texture;
        }
    }
}
#endif
