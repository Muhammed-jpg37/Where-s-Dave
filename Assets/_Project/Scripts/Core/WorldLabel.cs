// AI-assisted: written with Claude (Opus 5.5): signs in the world that walls can hide. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    /// <summary>Gives a 3D TextMesh a material that walls can hide, using the font's own texture.</summary>
    [RequireComponent(typeof(TextMesh))]
    public sealed class WorldLabel : MonoBehaviour
    {
        [SerializeField] Shader shader;
        Material material;
        Font font;

        public void Configure(Shader worldText) => shader = worldText;

        void Awake()
        {
            var text = GetComponent<TextMesh>();
            font = text.font ? text.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (!shader || !font) return;
            material = new Material(shader) { mainTexture = font.material.mainTexture };
            GetComponent<Renderer>().sharedMaterial = material;
            Font.textureRebuilt += Refresh;
        }

        void Refresh(Font rebuilt)
        {
            if (rebuilt == font && material) material.mainTexture = font.material.mainTexture;
        }

        void OnDestroy()
        {
            Font.textureRebuilt -= Refresh;
            if (material) Destroy(material);
        }
    }
}
