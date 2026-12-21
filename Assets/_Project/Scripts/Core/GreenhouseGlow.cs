// AI-assisted: written with Codex: evening glow of the greenhouse. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    [RequireComponent(typeof(GameManager))]
    public sealed class GreenhouseGlow : MonoBehaviour
    {
        [SerializeField] Light greenhouse;
        [SerializeField] Renderer[] panes;
        Material glass;
        GameManager game;
        AtmosphereSettings settings;

        void Start()
        {
            game = GetComponent<GameManager>();
            settings = Resources.Load<AtmosphereSettings>("SO_Atmosphere");
            if (!greenhouse || !settings) { enabled = false; return; }
            greenhouse.color = settings.greenhouseColor;
            greenhouse.range = settings.greenhouseRange;
            if (panes == null || panes.Length == 0 || !panes[0]) return;
            glass = new Material(panes[0].sharedMaterial);
            foreach (var pane in panes)
                if (pane) pane.sharedMaterial = glass;
        }

        void OnDestroy()
        {
            if (glass) Destroy(glass);
        }

        void LateUpdate()
        {
            float t = Mathf.InverseLerp(settings.greenhouseGlowStart, 1f, game.Clock.Normalized);
            float glow = Mathf.SmoothStep(0f, 1f, t);
            greenhouse.intensity = Mathf.Lerp(settings.greenhouseMorningIntensity, settings.greenhouseEveningIntensity, glow);
            if (glass) glass.SetColor("_EmissionColor", settings.greenhouseColor * (settings.greenhouseEveningEmission * glow));
        }
    }
}
