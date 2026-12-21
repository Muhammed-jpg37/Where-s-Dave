// AI-assisted: written with Claude (Opus 5.5): the day length and its warnings as plain C#. See Docs/prompt_log.md.
using System;
using UnityEngine;

namespace WhereIsDave.Core
{
    /// <summary>
    /// The in-game day as plain C# (no Unity time): call Tick with the elapsed seconds.
    /// Raises each warning once, in order, even if one Tick jumps past several of them.
    /// Wrapped by the DayClock component; tested directly in EditMode.
    /// </summary>
    public sealed class DayTimer
    {
        public event Action MidDayReached;
        public event Action FinalWarning;
        public event Action Sunset;

        public float Length { get; }
        public float MidDayAt { get; }
        public float FinalWarningAt { get; }
        public float Elapsed { get; private set; }
        public float Remaining => Length - Elapsed;
        public float Normalized => Elapsed / Length;
        public bool IsOver => Elapsed >= Length;

        public DayTimer(float length, float midDayAt, float finalWarningSecondsLeft)
        {
            Length = Mathf.Max(0.01f, length);
            MidDayAt = Mathf.Clamp(midDayAt, 0f, Length);
            FinalWarningAt = Mathf.Clamp(Length - finalWarningSecondsLeft, 0f, Length);
        }

        public static DayTimer From(GameSettings s) =>
            new DayTimer(s.dayLengthSeconds, s.midDayWarningAt, s.finalWarningSecondsLeft);

        public void Tick(float seconds)
        {
            if (seconds <= 0f || IsOver) return;
            float before = Elapsed;
            Elapsed = Mathf.Min(Length, Elapsed + seconds);
            if (Crossed(before, MidDayAt)) MidDayReached?.Invoke();
            if (Crossed(before, FinalWarningAt)) FinalWarning?.Invoke();
            if (IsOver) Sunset?.Invoke();
        }

        bool Crossed(float before, float mark) => before < mark && Elapsed >= mark;
    }
}
