using System;
using UnityEngine;

namespace YanK
{
    /// <summary>
    /// Added to the Scene View camera while MSAA is on. An image effect, even an empty one, makes Unity draw the scene
    /// into its own multisampled texture and resolve it before the selection outline is drawn. Setting antiAliasing on
    /// the Scene View's texture instead makes that outline thick.
    /// This is not in an editor assembly, because Unity refuses to add components from those to a GameObject.
    /// The assembly's define constraints keep it out of players and out of Unity 7, which has no Built-in Render Pipeline.
    /// </summary>
    [ExecuteAlways, RequireComponent(typeof(Camera)), AddComponentMenu("")]
    internal sealed class SceneViewAntialiasingCamera : MonoBehaviour
    {
        /// <summary>Writes the scene's depth into the given texture.</summary>
        internal static Action<RenderTexture> WriteDepth;

        private Camera m_Camera;

        private void OnEnable()
        {
            m_Camera = GetComponent<Camera>();
        }

        // The Scene View resets this every time it draws.
        private void OnPreCull()
        {
            m_Camera.depthTextureMode |= DepthTextureMode.Depth;
        }

        [ImageEffectUsesCommandBuffer]
        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            // The camera's own target, because other image effects can run after this one.
            if (m_Camera.targetTexture != null)
                WriteDepth?.Invoke(m_Camera.targetTexture);
            Graphics.Blit(source, destination);
        }
    }
}
