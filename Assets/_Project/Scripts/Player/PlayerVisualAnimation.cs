// AI-assisted: written with Codex: idle, walk and run animation of the player. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Player
{
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerVisualAnimation : MonoBehaviour
    {
        static readonly int Speed = Animator.StringToHash("Speed");
        [SerializeField] Animator animator;
        PlayerController player;

        void Awake() => player = GetComponent<PlayerController>();

        void LateUpdate()
        {
            if (animator && player.Settings)
                animator.SetFloat(Speed, Mathf.Clamp01(player.HorizontalSpeed / player.Settings.runSpeed));
        }
    }
}
