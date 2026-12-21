// AI-assisted: written with Claude (Opus 5.5): turns seconds of play into a time of day. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    /// <summary>Turns seconds of play into the time of day, so witnesses, notes and the HUD use one clock.</summary>
    public static class DayTime
    {
        public static string Label(float elapsed)
        {
            var settings = GameManager.Current ? GameManager.Current.Settings : null;
            float start = settings ? settings.dayStartHour : 9f, end = settings ? settings.sunsetHour : 19f;
            float length = settings ? settings.dayLengthSeconds : 480f;
            return Clock(Mathf.Lerp(start, end, elapsed / length));
        }

        public static string Sunset => Clock(GameManager.Current && GameManager.Current.Settings ? GameManager.Current.Settings.sunsetHour : 19f);

        static string Clock(float hours)
        {
            int minutes = Mathf.FloorToInt(hours * 60f + .001f);
            return $"{minutes / 60:00}:{minutes % 60:00}";
        }
    }
}
