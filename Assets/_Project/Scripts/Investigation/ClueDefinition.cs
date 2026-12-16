// AI-assisted: Codex. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Investigation
{
    [CreateAssetMenu(menuName="Where's Dave/Clue")]
    public sealed class ClueDefinition : ScriptableObject
    {
        public string id, title, location, observation;
        public Vector2 mapPosition;
        public GameObject model;
        public bool bell;
    }
}
