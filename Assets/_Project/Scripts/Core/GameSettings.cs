// AI-assisted: written with Claude (Opus 5.5): settings asset of the day and the rules; later changed with Codex. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    /// <summary>
    /// Rules of one in-game day (GDD 3 and 4): day length, Kaelen's warnings, wrong-guess allowance
    /// and the sun's path and colour. Asset: SO_GameSettings.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_GameSettings", menuName = "Where's Dave/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        [Header("Day (GDD: 480 s)")]
        [Tooltip("Length of one in-game day in real seconds; the run is lost when it runs out.")]
        [Min(1f)] public float dayLengthSeconds = 480f;
        [Tooltip("The day on the clock: search starts at the first hour, the sun sets at the second.")]
        [Range(0, 24)] public float dayStartHour = 9f;
        [Range(0, 24)] public float sunsetHour = 19f;
        [Tooltip("Kaelen's first warning, seconds after the day starts (GDD: minute 4).")]
        [Min(0f)] public float midDayWarningAt = 240f;
        [Tooltip("Kaelen's last warning when this many seconds are left (GDD: last 60 s).")]
        [Min(0f)] public float finalWarningSecondsLeft = 60f;

        [Header("Guesses")]
        [Tooltip("The run is lost on this many wrong 'he is here' guesses (GDD: 3).")]
        [Min(1)] public int maxWrongGuesses = 3;

        [Header("Sun (directional light) from morning to sunset")]
        [Tooltip("Sun height above the horizon at the start and end of the day (degrees).")]
        public float sunElevationStart = 50f;
        public float sunElevationMidday = 65f;
        public float sunElevationEnd = 6f;
        [Tooltip("Light yaw at the start and end (degrees). 290 = sun in the east; 470 (= 110 + 360) = sun in the west, passing south.")]
        public float sunYawStart = 290f;
        public float sunYawEnd = 470f;
        [Tooltip("GDD colours: morning blue #8EC5FC to evening orange #F6A56B.")]
        public Color morningColor = new Color(0.557f, 0.773f, 0.988f);
        public Color eveningColor = new Color(0.965f, 0.647f, 0.420f);
        [Tooltip("How much of the GDD colour tints the white sunlight (0 = white, 1 = full colour).")]
        [Range(0f, 1f)] public float sunColorTint = 0.6f;
        public float sunIntensityStart = 1.1f;
        public float sunIntensityMidday = 1.25f;
        public float sunIntensityEnd = 0.75f;
        [Tooltip("Sky (ambient) light strength at the start and end; dimming it lets the orange sun show at evening.")]
        [Min(0f)] public float ambientIntensityStart = 1f;
        [Min(0f)] public float ambientIntensityEnd = 0.55f;
        public Color ambientSkyMorning = new(.52f, .65f, .80f);
        public Color ambientSkyEvening = new(.42f, .31f, .26f);
        public Color ambientEquatorMorning = new(.38f, .44f, .45f);
        public Color ambientEquatorEvening = new(.32f, .22f, .19f);
        public Color ambientGroundMorning = new(.22f, .25f, .20f);
        public Color ambientGroundEvening = new(.18f, .12f, .10f);
        [Range(.001f, .05f)] public float ambientProgressStep = .005f;
    }
}
