// AI-assisted: written with Claude (Opus 5.5): walking, running and jumping. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Player
{
    /// <summary>
    /// Third-person movement with a CharacterController: camera-relative walking
    /// (walkSpeed) and running (runSpeed), smooth acceleration, turning towards the
    /// move direction, and gravity. All numbers come from <see cref="PlayerSettings"/>.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] PlayerSettings settings;
        [Tooltip("Camera used for camera-relative movement. Empty = Camera.main.")]
        [SerializeField] Transform cameraTransform;

        CharacterController _controller;
        IPlayerInputSource _input;
        Vector3 _horizontalVelocity;
        float _verticalVelocity;
        float _timeSinceGrounded = float.MaxValue;
        float _jumpBufferLeft;
        bool _jumpedSinceGrounded;

        public PlayerSettings Settings => settings;
        /// <summary>Current speed on the ground plane (m/s).</summary>
        public float HorizontalSpeed => _horizontalVelocity.magnitude;
        /// <summary>True while moving with the run button held (Dave reacts to this later).</summary>
        public bool IsRunning { get; private set; }
        /// <summary>True while the controller touches the ground.</summary>
        public bool IsGrounded => _controller != null && _controller.isGrounded;
        /// <summary>Raised when a jump starts.</summary>
        public event System.Action Jumped;

        void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _input ??= GetComponent<IPlayerInputSource>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        }

        void Start()
        {
            // Checked in Start (not Awake) so code that calls Configure() right after AddComponent is not reported.
            if (settings == null) Debug.LogError("[PlayerController] No PlayerSettings assigned; the player will not move.", this);
            if (_input == null) Debug.LogError("[PlayerController] No input source (PlayerInputReader) found.", this);
        }

        /// <summary>Sets settings, input and camera from code (used by tests and spawners).</summary>
        public void Configure(PlayerSettings newSettings, IPlayerInputSource input, Transform cameraOverride)
        {
            settings = newSettings;
            _input = input;
            cameraTransform = cameraOverride;
        }

        void Update()
        {
            if (settings == null || _input == null) return;
            float dt = Time.deltaTime;

            Vector2 move = Vector2.ClampMagnitude(_input.Move, 1f);
            bool hasInput = move.sqrMagnitude > 0.0001f;
            IsRunning = hasInput && _input.RunHeld;
            float targetSpeed = move.magnitude * (IsRunning ? settings.runSpeed : settings.walkSpeed);

            Vector3 desiredDir = ToWorldDirection(move);
            _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, desiredDir * targetSpeed, settings.acceleration * dt);

            if (hasInput)
            {
                Quaternion targetRot = Quaternion.LookRotation(desiredDir, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, settings.turnSpeed * dt);
            }

            UpdateJump(dt);
            _verticalVelocity += settings.gravity * dt;

            Vector3 velocity = _horizontalVelocity + Vector3.up * _verticalVelocity;
            _controller.Move(velocity * dt);
        }

        /// <summary>
        /// Grounding, coyote time and jump buffering. Jump speed comes from the wanted apex height:
        /// v = sqrt(2 · h · |g|).
        /// </summary>
        void UpdateJump(float dt)
        {
            if (_controller.isGrounded)
            {
                _timeSinceGrounded = 0f;
                if (_verticalVelocity < 0f)
                {
                    _verticalVelocity = settings.groundedStickSpeed;
                    _jumpedSinceGrounded = false;
                }
            }
            else
            {
                _timeSinceGrounded += dt;
            }

            if (_input.JumpPressed) _jumpBufferLeft = settings.jumpBufferTime;
            else _jumpBufferLeft = Mathf.Max(0f, _jumpBufferLeft - dt);

            bool canJump = !_jumpedSinceGrounded && _timeSinceGrounded <= settings.coyoteTime;
            if (_jumpBufferLeft > 0f && canJump)
            {
                _verticalVelocity = Mathf.Sqrt(2f * settings.jumpHeight * Mathf.Abs(settings.gravity));
                _jumpedSinceGrounded = true;
                _jumpBufferLeft = 0f;
                _timeSinceGrounded = float.MaxValue;
                Jumped?.Invoke();
            }
        }

        /// <summary>Turns stick input into a flat world direction relative to the camera's yaw.</summary>
        Vector3 ToWorldDirection(Vector2 move)
        {
            Vector3 forward = Vector3.forward, right = Vector3.right;
            if (cameraTransform != null)
            {
                forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up);
                if (forward.sqrMagnitude < 0.0001f) forward = Vector3.ProjectOnPlane(cameraTransform.up, Vector3.up);
                forward.Normalize();
                right = Vector3.Cross(Vector3.up, forward);
            }
            Vector3 dir = forward * move.y + right * move.x;
            return dir.sqrMagnitude > 1f ? dir.normalized : dir;
        }
    }
}
