// AI-assisted: written with Claude (Opus 5.5), reviewed by the team. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    /// <summary>
    /// Moves the directional light from morning to sunset with the day (GDD 8: the light colour is
    /// also the time indicator). Values come from GameSettings.
    /// </summary>
    public class DaySunLight : MonoBehaviour
    {
        [SerializeField] GameSettings settings;
        [SerializeField] DayClock clock;
        [SerializeField] Light sun;

        public struct SunState { public Quaternion rotation; public Color color; public float intensity; public float ambientIntensity; }

        public void Configure(GameSettings gameSettings, DayClock dayClock, Light light)
        {
            settings = gameSettings; clock = dayClock; sun = light;
        }

        /// <summary>Sun at day progress t (0 = morning, 1 = sunset).</summary>
        public static SunState Evaluate(GameSettings s, float t)
        {
            t = Mathf.Clamp01(t);
            Color gdd = Color.Lerp(s.morningColor, s.eveningColor, t);
            return new SunState
            {
                rotation = Quaternion.Euler(Mathf.Lerp(s.sunElevationStart, s.sunElevationEnd, t), Mathf.Lerp(s.sunYawStart, s.sunYawEnd, t), 0f),
                color = Color.Lerp(Color.white, gdd, s.sunColorTint),
                intensity = Mathf.Lerp(s.sunIntensityStart, s.sunIntensityEnd, t),
                ambientIntensity = Mathf.Lerp(s.ambientIntensityStart, s.ambientIntensityEnd, t),
            };
        }

        void Start()
        {
            if (settings == null || clock == null || sun == null)
                Debug.LogError("[DaySunLight] Settings, DayClock or Light missing; the sun will not move.", this);
        }

        void LateUpdate()
        {
            if (settings == null || clock == null || sun == null) return;
            var state = Evaluate(settings, clock.Normalized);
            sun.transform.rotation = state.rotation;
            sun.color = state.color;
            sun.intensity = state.intensity;
            RenderSettings.ambientIntensity = state.ambientIntensity;
        }
    }
}
