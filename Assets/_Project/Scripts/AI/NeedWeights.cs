// AI-assisted: written with Claude (Opus 5.5): the four needs and the weights of a stop. See Docs/prompt_log.md.
using System;
using UnityEngine;

namespace WhereIsDave.AI
{
    /// <summary>What Dave does at a stop (drives the visible signal: eating, "z" particles, playing).</summary>
    public enum DaveActivity
    {
        Eat,
        Sleep,
        Play,
    }

    /// <summary>
    /// One value per Dave need (GDD 5.1: hunger, sleep, curiosity, sociability).
    /// Used both for Dave's current needs (0..1) and for how much a stop satisfies each need (weights).
    /// </summary>
    [Serializable]
    public struct NeedWeights
    {
        [Range(0f, 1f)] public float hunger;
        [Range(0f, 1f)] public float sleep;
        [Range(0f, 1f)] public float curiosity;
        [Range(0f, 1f)] public float sociability;

        public NeedWeights(float hunger, float sleep, float curiosity, float sociability)
        {
            this.hunger = hunger;
            this.sleep = sleep;
            this.curiosity = curiosity;
            this.sociability = sociability;
        }

        /// <summary>Sum of need × weight (the first term of the GDD score formula).</summary>
        public float Dot(NeedWeights other) =>
            hunger * other.hunger + sleep * other.sleep + curiosity * other.curiosity + sociability * other.sociability;
    }
}
