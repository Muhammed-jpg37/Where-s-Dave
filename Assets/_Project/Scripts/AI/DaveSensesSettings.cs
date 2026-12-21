// AI-assisted: written with Codex: settings asset of the senses, bowls and hiding; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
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
        [Header("How fast he notices the player (awareness per second)")]
        [Min(0)] public float runInSight=1.1f;
        [Min(0)] public float walkInSight=.22f, standNear=.09f, runNoise=.78f, walkNoise=.14f;
        [Tooltip("One-time awareness when the player lands from a jump nearby.")]
        [Min(0)] public float landingNoise=.26f;
        [Tooltip("His sight range is scaled by this in the last minute.")]
        [Range(0,1)] public float eveningSight=.75f;
        [Tooltip("Walking speed scale while alert.")]
        [Range(0,1)] public float alertWalk=.72f;
        [Header("Hiding")]
        [Tooltip("After hiding he notices nothing for this long (s).")]
        [Min(0)] public float calmAfterHide=2;
        [Min(0)] public float peekTurnSpeed=120, hideRange=16;
        [Tooltip("Choosing a hiding place: cost per metre to run, and bonus when the player cannot see it.")]
        [Min(0)] public float hideDistanceCost=.65f, hiddenBonus=12;
        [Header("Reach")]
        public float guessRadius=3, inviteRadius=2, deliveryRadius=2.5f;
    }
}
