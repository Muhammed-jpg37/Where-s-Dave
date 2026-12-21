// AI-assisted: written with Claude (Opus 5.5): moves and colors the sun during the day; later changed with Codex. See Docs/prompt_log.md.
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
        float lastAmbientProgress = -1f;

        public struct SunState { public Quaternion rotation; public Color color; public float intensity; public float ambientIntensity; }

        public void Configure(GameSettings gameSettings, DayClock dayClock, Light light)
        {
            settings = gameSettings; clock = dayClock; sun = light;
        }

        /// <summary>Sun at day progress t (0 = morning, 1 = sunset).</summary>
        public static SunState Evaluate(GameSettings s, float t)
        {
            t = Mathf.Clamp01(t);
            float first = Mathf.Clamp01(t * 2f);
            float second = Mathf.Clamp01(t * 2f - 1f);
            Color gdd = Color.Lerp(Color.Lerp(s.morningColor, Color.white, first), s.eveningColor, second);
            return new SunState
            {
                rotation = Quaternion.Euler(Mathf.Lerp(Mathf.Lerp(s.sunElevationStart, s.sunElevationMidday, first), s.sunElevationEnd, second), Mathf.Lerp(s.sunYawStart, s.sunYawEnd, t), 0f),
                color = Color.Lerp(Color.white, gdd, s.sunColorTint),
                intensity = Mathf.Lerp(Mathf.Lerp(s.sunIntensityStart, s.sunIntensityMidday, first), s.sunIntensityEnd, second),
                ambientIntensity = Mathf.Lerp(s.ambientIntensityStart, s.ambientIntensityEnd, t),
            };
        }

        void Start()
        {
            if (settings == null || clock == null || sun == null)
                Debug.LogError("[DaySunLight] Settings, DayClock or Light missing; the sun will not move.", this);
            else
            {
                RenderSettings.sun = sun;
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            }
        }

        void LateUpdate()
        {
            if (settings == null || clock == null || sun == null) return;
            var state = Evaluate(settings, clock.Normalized);
            sun.transform.rotation = state.rotation;
            sun.color = state.color;
            sun.intensity = state.intensity;
            float t = clock.Normalized;
            if (lastAmbientProgress < 0f || Mathf.Abs(t - lastAmbientProgress) >= settings.ambientProgressStep || (lastAmbientProgress < 1f && t >= 1f))
            {
                lastAmbientProgress = t;
                RenderSettings.ambientIntensity = state.ambientIntensity;
                RenderSettings.ambientSkyColor = Color.Lerp(settings.ambientSkyMorning, settings.ambientSkyEvening, t);
                RenderSettings.ambientEquatorColor = Color.Lerp(settings.ambientEquatorMorning, settings.ambientEquatorEvening, t);
                RenderSettings.ambientGroundColor = Color.Lerp(settings.ambientGroundMorning, settings.ambientGroundEvening, t);
            }
        }
    }
}
