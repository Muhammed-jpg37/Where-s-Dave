// AI-assisted: written with Codex. See Docs/prompt_log.md.
using UnityEngine;
using UnityEngine.AI;

namespace WhereIsDave.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class DaveVisualAnimation : MonoBehaviour
    {
        static readonly int Moving = Animator.StringToHash("Moving");
        [SerializeField] Animator animator;
        NavMeshAgent agent;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        void LateUpdate()
        {
            if (animator)
                animator.SetBool(Moving, agent.isOnNavMesh && agent.velocity.sqrMagnitude > 0.01f);
        }
    }
}
