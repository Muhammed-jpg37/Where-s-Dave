// AI-assisted: written with Claude (Opus 5.5): named points in the level. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    /// <summary>Named points in a level that are not Dave stops.</summary>
    public enum LevelAnchorType
    {
        PlayerStart,
        KaelenDoor,
        GardenGate,
    }

    /// <summary>Marks a named point in the level (player start, Kaelen's door for the win, garden gate).</summary>
    public class LevelAnchor : MonoBehaviour
    {
        [SerializeField] LevelAnchorType type;

        public LevelAnchorType Type => type;

        public void SetType(LevelAnchorType anchorType) => type = anchorType;

        /// <summary>Finds the first anchor of a type in the loaded scenes (setup code only, not per frame).</summary>
        public static LevelAnchor Find(LevelAnchorType anchorType)
        {
            foreach (var a in FindObjectsByType<LevelAnchor>(FindObjectsInactive.Exclude))
                if (a.type == anchorType) return a;
            return null;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.5f, Vector3.one);
            Gizmos.DrawLine(transform.position + Vector3.up * 0.5f, transform.position + Vector3.up * 0.5f + transform.forward);
        }
    }
}
