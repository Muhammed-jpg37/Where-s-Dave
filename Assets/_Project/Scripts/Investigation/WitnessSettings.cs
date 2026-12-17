// AI-assisted: Codex. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Investigation
{
    [CreateAssetMenu(menuName="Where's Dave/Witness settings")]
    public class WitnessSettings : ScriptableObject
    {
        [Min(1)] public float radius=10;
        [Range(1,180)] public float fieldOfView=120;
        [Min(1)] public int timeoutMs=4500;
        [Min(0)] public int budget=32;
        [Min(1)] public int outputTokens=72;
        public bool offline;
    }
}
