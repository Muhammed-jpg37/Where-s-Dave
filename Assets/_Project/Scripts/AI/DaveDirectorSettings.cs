// AI-assisted: written with Codex: settings asset of the director; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.AI
{
    [CreateAssetMenu(menuName="Where's Dave/Dave director")]
    public class DaveDirectorSettings : ScriptableObject
    {
        public float nearRange=8, sightRange=13;
        public float rise=.23f, fade=.11f;
        public Vector2 cooldown=new(25,40);
        public int maxEscapesPerStop=2;
        public float helpAfter=50, helpInterval=45, lastMinute=60;

        [Tooltip("Dave starts the day at a random stop at least this far from the player (m).")]
        [Min(0)] public float startMinDistance = 45;

        [Tooltip("A paw print found less than this long ago counts as being on his heels (s).")]
        [Min(0)] public float freshTrackSeconds = 12;
        [Tooltip("He only escapes through a passage this close (m).")]
        [Min(0)] public float shortcutRange = 16;
        [Tooltip("Extra score of the greenhouse in the last minute.")]
        [Min(0)] public float eveningGreenhouseBonus = .35f;
        [Tooltip("Kaelen may offer a hint from this moment of the day (s).")]
        [Min(0)] public float hintAfterSeconds = 240;

        [Header("Shyness")]
        [Tooltip("A full Dave leaves his stop when the player watches him from this close (m) for this long (s).")]
        [Min(0)] public float watchRange = 13;
        [Min(0)] public float watchPatience = 3.5f;
        [Tooltip("Speed while he slips away to another stop (m/s).")]
        [Min(.1f)] public float slipSpeed = 4.6f;

        [Header("Run-local learning")]
        public bool enableLearning = true;
        [Min(1)] public int chaseSuccessThreshold = 2;
        [Min(0)] public int chaseBonusEscapes = 1;
        [Range(.1f, 1f)] public float chaseCooldownMultiplier = .8f;
        [Min(1)] public int bowlSuccessThreshold = 2;
        [Range(0f, 1f)] public float learnedBowlHunger = .4f;
        [Min(.1f)] public float campRadius = 3f;
        [Min(0)] public float campDwellSeconds = 10f;
        [Min(0)] public float campAvoidSeconds = 60f;
    }
}
