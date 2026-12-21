// AI-assisted: written with Claude (Opus 5.5): settings asset of player and camera; later changed with Codex. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Player
{
    /// <summary>
    /// All tunable player and player-camera values (GDD 4.x). Asset: SO_PlayerSettings.
    /// Code never hard-codes these numbers; balance changes happen only here.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_PlayerSettings", menuName = "Where's Dave/Player Settings")]
    public class PlayerSettings : ScriptableObject
    {
        [Header("Movement (m/s)")]
        [Min(0f)] public float walkSpeed = 3.5f;
        [Min(0f)] public float runSpeed = 6f;
        [Tooltip("How fast the horizontal speed changes towards the target speed (m/s²).")]
        [Min(0.01f)] public float acceleration = 25f;
        [Tooltip("How fast the body turns towards the move direction (degrees/s).")]
        [Min(0f)] public float turnSpeed = 720f;

        [Header("Jump (added 08.12.2026, not in the midterm GDD; see Docs/gdd.md change log)")]
        [Tooltip("Apex height of a jump above the take-off point (m).")]
        [Min(0f)] public float jumpHeight = 1.0f;
        [Tooltip("Jump still works this long after walking off an edge (s).")]
        [Min(0f)] public float coyoteTime = 0.12f;
        [Tooltip("A jump pressed this long before landing still fires on landing (s).")]
        [Min(0f)] public float jumpBufferTime = 0.12f;

        [Header("Gravity")]
        [Tooltip("Gravity acceleration (m/s², negative = down).")]
        public float gravity = -20f;
        [Tooltip("Small downward speed while grounded so the controller stays snapped to slopes and steps (m/s).")]
        public float groundedStickSpeed = -2f;

        [Header("Interaction")]
        [Tooltip("Range for E (inspect / talk) in metres.")]
        [Min(0f)] public float interactionRange = 2f;

        [Header("Camera")]
        [Tooltip("Orbit radius of the third-person camera (m).")]
        [Min(0.5f)] public float cameraDistance = 3.2f;
        [Tooltip("Height of the camera's look/orbit point above the player's feet (m).")]
        public float cameraTargetHeight = 1.45f;
        [Tooltip("Right shoulder displacement in camera-relative metres.")]
        public float cameraShoulderOffset = .65f;
        [Tooltip("Vertical field of view in degrees.")]
        [Range(30f, 90f)] public float cameraFieldOfView = 54f;
        [Tooltip("Player framing relative to the screen centre (-0.5 to 0.5).")]
        public Vector2 cameraScreenPosition = new(-.20f, .08f);
        [Tooltip("Mouse look: degrees per pixel of mouse movement.")]
        [Min(0f)] public float mouseSensitivity = 0.12f;
        [Tooltip("Gamepad look: degrees per second at full stick.")]
        [Min(0f)] public float gamepadLookSpeed = 150f;
        [Tooltip("Lowest / highest camera pitch in degrees.")]
        public float minPitch = -15f;
        public float maxPitch = 55f;
        [Tooltip("Starting camera pitch in degrees.")]
        public float startPitch = 12f;
        public bool invertY = false;
    }
}
