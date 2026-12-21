// AI-assisted: written with Claude (Opus 5.5): settings asset of Dave's movement, needs and activities; later changed with Codex. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.AI
{
    /// <summary>
    /// All tunable values of Dave's movement and state machine (GDD 5.1). Asset: SO_DaveSettings.
    /// Includes utility weights, navigation and trail settings.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_DaveSettings", menuName = "Where's Dave/Dave Settings")]
    public class DaveSettings : ScriptableObject
    {
        [Header("State timings (s)")]
        [Tooltip("Decide state: time spent scoring stops before walking (GDD: 2 s).")]
        [Min(0f)] public float decideDuration = 2f;
        [Tooltip("Activity at a stop lasts a random time between min and max (GDD: 20-40 s).")]
        [Min(0f)] public float activityDurationMin = 20f;
        [Min(0f)] public float activityDurationMax = 40f;

        [Header("Movement (NavMeshAgent)")]
        [Tooltip("Normal walking speed between stops (m/s).")]
        [Min(0.1f)] public float walkSpeed = 2f;
        [Tooltip("Speed when running away to hide (m/s).")]
        [Min(0.1f)] public float fleeSpeed = 5f;
        [Tooltip("Speed while following the player home (m/s). Just under the player's walk, so walking never loses him.")]
        [Min(0.1f)] public float followSpeed = 3.3f;
        [Tooltip("Dave stops this close behind the player, and gives up when the player gets this far ahead (m).")]
        [Min(0.1f)] public float followGap = 1.5f;
        [Min(1f)] public float followLostDistance = 7.5f;
        [Min(1f)] public float angularSpeed = 540f;
        [Min(0.1f)] public float acceleration = 10f;
        [Tooltip("Dave counts as arrived when this close to the stop (m).")]
        [Min(0.05f)] public float arrivalDistance = 0.75f;

        [Header("Player reactions (used from Phase 10)")]
        [Tooltip("Dave stays hidden this long, then decides again (GDD: 15 s).")]
        [Min(0f)] public float hideDuration = 15f;
        [Tooltip("Longest run to a hiding place before he hides where he is (s).")]
        [Min(1f)] public float hideRunLimit = 8f;

        [Header("Fallbacks (used from Phase 11)")]
        [Tooltip("If Dave does not move for this long he is forced to sleep (GDD: 60 s).")]
        [Min(1f)] public float stuckTimeout = 60f;
        [Min(.1f)] public float recoverySleep = 8f;
        public int[] fallbackRoute = {1,2,5,4,3};

        [Header("Utility and investigation")]
        public GameObject pawModel, furModel;
        public Vector2 initialNeeds = new Vector2(.2f,.6f);
        [Tooltip("Kaelen fed him in the morning: hunger starts low and grows faster than the other needs.")]
        public Vector2 initialHunger = new Vector2(0f,.1f);
        public Vector2 hungerGrowthPerSecond = new Vector2(.003f,.005f);
        public Vector2 growthPerSecond = new Vector2(.002f,.004f);
        [Min(0)] public float reliefPerSecond=.01f;
        [Min(0)] public float distancePenalty=.02f;
        [Min(0)] public float noiseMax=.1f;
        public float minimumScore=.2f;
        [Min(.1f)] public float trackSpacing=4f;
        [Min(1)] public float oldTrackSeconds=90;
        [Min(1)] public int maxTracks=48;
        [Min(.1f)] public float streetCost=6, sidewalkCost=3, coverCost=1, catPathCost=.8f;
        [Min(1)] public float signalDistance=10;

        [Header("Poses (degrees, metres)")]
        [Tooltip("Seconds to lie down, stand up or lower the head.")]
        [Min(.05f)] public float poseTime = .7f;
        [Tooltip("Asleep: how far the body sinks, how far the legs stretch out and the head and tail go down.")]
        public float sleepDrop = .12f;
        public float sleepLegs = 82f, sleepNeck = 28f, sleepTail = 115f;
        [Tooltip("Eating: how far the head bows, and how much it nibbles.")]
        public float eatNeck = 58f, eatNibble = 6f;

        [Header("Randomness")]
        [Tooltip("0 = a new random route every run; any other value repeats the same run (tests, debugging).")]
        public int randomSeed = 0;
    }
}
