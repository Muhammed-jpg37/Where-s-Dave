// AI-assisted: written with Claude (Opus 5.5): places a stop in the level. See Docs/prompt_log.md.
using System.Collections.Generic;
using UnityEngine;

namespace WhereIsDave.AI
{
    /// <summary>
    /// Places a <see cref="StopDefinition"/> in the level. Dave walks to this transform's position.
    /// All enabled markers are listed in <see cref="Active"/> so systems do not need scene searches.
    /// </summary>
    public class StopMarker : MonoBehaviour
    {
        static readonly List<StopMarker> s_Active = new List<StopMarker>();

        [SerializeField] StopDefinition definition;

        public static IReadOnlyList<StopMarker> Active => s_Active;
        public StopDefinition Definition => definition;
        public Vector3 Position => transform.position;

        void OnEnable() { if (!s_Active.Contains(this)) s_Active.Add(this); }
        void OnDisable() => s_Active.Remove(this);

        /// <summary>Sets the definition from code (level builder, tests).</summary>
        public void SetDefinition(StopDefinition stop) => definition = stop;

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.55f, 0.1f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, 0.6f);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 2f);
        }
    }
}
