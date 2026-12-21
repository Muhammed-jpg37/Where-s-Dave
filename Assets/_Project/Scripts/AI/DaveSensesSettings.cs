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
        public float bowlRange=6, bowlLifetime=45, bowlHunger=.3f;
        [Tooltip("Bowls at the start of a day, and how many each new clue or statement adds.")]
        [Min(0)] public int bowlsPerDay=3, bowlsPerFind=1;
        [Tooltip("A correct guess keeps Dave at that stop this much longer (s).")]
        [Min(0)] public float guessHold=20;
        [Tooltip("Dave's hungry / full sign shows up to this distance (m).")]
        [Min(0)] public float hungerSignRange=14;
        public float guessRadius=3, inviteRadius=2, deliveryRadius=2.5f;
    }
}
