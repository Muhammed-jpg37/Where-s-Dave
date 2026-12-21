// AI-assisted: written with Codex: what Dave learns from the player's successes. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.AI
{
    /// <summary>Run-local adaptation. Only confirmed successes are recorded.</summary>
    public sealed class DaveAdaptation
    {
        readonly DaveDirectorSettings settings;
        StopMarker campedStop;
        float campedUntil;

        public DaveAdaptation(DaveDirectorSettings settings) => this.settings = settings;

        public int SuccessfulChases { get; private set; }
        public int SuccessfulBowls { get; private set; }
        public bool ChaseLearned => settings.enableLearning && SuccessfulChases >= settings.chaseSuccessThreshold;
        public bool BowlLearned => settings.enableLearning && SuccessfulBowls >= settings.bowlSuccessThreshold;
        public int BonusEscapes => ChaseLearned ? settings.chaseBonusEscapes : 0;
        public float EscapeCooldownMultiplier => ChaseLearned ? settings.chaseCooldownMultiplier : 1f;
        public float BowlHunger(float original) => BowlLearned ? Mathf.Max(original, settings.learnedBowlHunger) : original;

        public void RecordChase()
        {
            if (settings.enableLearning) SuccessfulChases = Mathf.Min(SuccessfulChases + 1, settings.chaseSuccessThreshold);
        }

        public void RecordBowl()
        {
            if (settings.enableLearning) SuccessfulBowls = Mathf.Min(SuccessfulBowls + 1, settings.bowlSuccessThreshold);
        }

        public void RecordCamp(StopMarker stop, float now)
        {
            if (!settings.enableLearning || !stop) return;
            campedStop = stop;
            campedUntil = now + settings.campAvoidSeconds;
        }

        public bool Avoids(StopMarker stop, float now) => settings.enableLearning && stop && campedStop == stop && now < campedUntil;
        public StopMarker ActiveCamp(float now) => Avoids(campedStop, now) ? campedStop : null;
    }
}
