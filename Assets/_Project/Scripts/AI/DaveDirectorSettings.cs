// AI-assisted: Codex. See Docs/prompt_log.md.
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
    }
}
