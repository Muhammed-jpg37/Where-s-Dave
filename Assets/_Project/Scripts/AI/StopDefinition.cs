// AI-assisted: written with Claude (Opus 5.5), reviewed by the team. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.AI
{
    /// <summary>
    /// Design data for one of Dave's five stops (GDD 5.1 table). Assets: SO_Stop_*.
    /// The position lives in the scene on a <see cref="StopMarker"/> that points to this asset.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Stop_", menuName = "Where's Dave/Stop")]
    public class StopDefinition : ScriptableObject
    {
        [Tooltip("Stable key used in code, saves and dialogue templates, e.g. \"grocery\".")]
        public string stopId;
        [Tooltip("Name shown in the notebook and used in dialogue (\"I saw Dave at [place]\").")]
        public string displayName;
        [Tooltip("Number on the GDD map sketch and the notebook map (1-5).")]
        [Range(1, 5)] public int mapNumber = 1;
        [Tooltip("How much this stop satisfies each need (GDD 5.1).")]
        public NeedWeights needWeights;
        [Tooltip("What Dave does here.")]
        public DaveActivity activity;
        [Tooltip("Neighbor ids who know about this stop (become SO_Neighbor references in Phase 8).")]
        public string[] knownByNeighborIds = new string[0];
    }
}
