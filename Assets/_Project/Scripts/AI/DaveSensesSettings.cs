// AI-assisted: Codex. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.AI
{
    [CreateAssetMenu(menuName="Where's Dave/Dave senses")]
    public sealed class DaveSensesSettings : ScriptableObject
    {
        public float farSight=12, peripheralSight=5, nearSight=1.5f;
        public float frontAngle=100, peripheralAngle=220;
        public float runHearing=10, walkHearing=3, landingHearing=5;
        public float fade=.2f, suspicion=.3f, alert=.6f, spooked=1f;
        public float bowlRange=6, bowlLifetime=20, bowlHunger=.5f;
        public float guessRadius=3, inviteRadius=2, deliveryRadius=2.5f;
    }
}
