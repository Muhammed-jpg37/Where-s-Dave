// AI-assisted: written with Claude (Opus 5.5): runs the day with game time. See Docs/prompt_log.md.
using System;
using UnityEngine;

namespace WhereIsDave.Core
{
    /// <summary>
    /// Runs the DayTimer with scaled game time while the day is running. Pausing (timeScale 0 or
    /// Stop) freezes it; the notebook does not (GDD 4). GameManager starts it and relays its events.
    /// </summary>
    public class DayClock : MonoBehaviour
    {
        [SerializeField] GameSettings settings;

        public event Action MidDayReached;
        public event Action FinalWarning;
        public event Action Sunset;

        public DayTimer Timer { get; private set; }
        public bool Running { get; private set; }
        public float Normalized => Timer != null ? Timer.Normalized : 0f;
        /// <summary>Kaelen's last warning has passed (the final minute).</summary>
        public bool IsFinalPhase => Timer != null && Timer.Elapsed >= Timer.FinalWarningAt;
        public float Remaining => Timer != null ? Timer.Remaining : (settings != null ? settings.dayLengthSeconds : 0f);

        public void Configure(GameSettings gameSettings) => settings = gameSettings;

        /// <summary>Starts a fresh day from morning.</summary>
        public void StartDay()
        {
            if (settings == null) { Debug.LogError("[DayClock] No GameSettings assigned.", this); return; }
            Timer = DayTimer.From(settings);
            Timer.MidDayReached += () => MidDayReached?.Invoke();
            Timer.FinalWarning += () => FinalWarning?.Invoke();
            Timer.Sunset += () => { Running = false; Sunset?.Invoke(); };
            Running = true;
        }

        public void Stop() => Running = false;
        public void Resume() { if (Timer != null && !Timer.IsOver) Running = true; }

        /// <summary>Moves the day forward (debug overlay "+60 s", tests).</summary>
        public void Advance(float seconds) => Timer?.Tick(seconds);

        void Update()
        {
            if (Running) Timer.Tick(Time.deltaTime);
        }
    }
}
