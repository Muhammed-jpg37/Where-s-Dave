// AI-assisted: written with Claude (Opus 5.5): the mood rules: trust, silence, forgiveness. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Investigation
{
    public enum Tone { Neutral, Friendly, Rude }
    public enum MoodChange { None, Upset, Forgiven, Trusts }

    /// <summary>
    /// How one neighbor feels about the player today. The model only labels the tone of a message;
    /// these rules decide what follows from it. Times are seconds of the game day.
    /// </summary>
    public sealed class NeighborMood
    {
        int kind;
        string lastKind;
        float upsetUntil = -1;
        public bool Trusts { get; private set; }

        public float UpsetFor(float now) => Mathf.Max(0, upsetUntil - now);

        public MoodChange Hear(Tone tone, string said, float now, int kindForTrust, float upsetSeconds)
        {
            if (tone == Tone.Rude)
            {
                kind = 0;
                upsetUntil = now + upsetSeconds;
                return MoodChange.Upset;
            }
            if (tone != Tone.Friendly) return MoodChange.None;
            if (UpsetFor(now) > 0)
            {
                upsetUntil = -1;
                return MoodChange.Forgiven;
            }
            string text = said.Trim().ToLowerInvariant();
            if (Trusts || text == lastKind) return MoodChange.None; // the same words twice do not count
            lastKind = text;
            if (++kind < kindForTrust) return MoodChange.None;
            Trusts = true;
            return MoodChange.Trusts;
        }
    }
}
