// AI-assisted: written with Claude (Opus 5.5): the third-person camera; later changed with Codex. See Docs/prompt_log.md.
using Unity.Cinemachine;
using UnityEngine;
using WhereIsDave.Core;
using WhereIsDave.UI;

namespace WhereIsDave.Player
{
    /// <summary>
    /// Drives the CinemachineOrbitalFollow of the player camera from look input:
    /// orbit radius, target height, pitch limits and sensitivity from PlayerSettings.
    /// Also locks the cursor while playing. In scenes with a GameManager (Neighborhood) Esc pauses
    /// the game and the GameManager owns the cursor; without one (TestRange) Esc toggles the lock.
    /// </summary>
    [RequireComponent(typeof(CinemachineOrbitalFollow))]
    public class PlayerCameraController : MonoBehaviour
    {
        [SerializeField] PlayerSettings settings;
        [SerializeField] PlayerInputReader input;
        [SerializeField] bool lockCursor = true;

        CinemachineOrbitalFollow _orbital;
        CinemachineRotationComposer _composer;
        CinemachineCamera _camera;

        void Awake()
        {
            _orbital = GetComponent<CinemachineOrbitalFollow>();
            _composer = GetComponent<CinemachineRotationComposer>();
            _camera = GetComponent<CinemachineCamera>();
            if (settings == null) Debug.LogError("[PlayerCameraController] No PlayerSettings assigned; camera keeps Cinemachine defaults.", this);
            if (input == null) Debug.LogError("[PlayerCameraController] No PlayerInputReader assigned; camera cannot be turned.", this);
            ApplySettings();
            _orbital.VerticalAxis.Value = settings != null ? settings.startPitch : _orbital.VerticalAxis.Value;

            // Start behind the player: with WorldSpace binding the horizontal axis is a world yaw.
            if (_camera != null && _camera.Follow != null)
                _orbital.HorizontalAxis.Value = _orbital.HorizontalAxis.ClampValue(Mathf.DeltaAngle(0f, _camera.Follow.eulerAngles.y));
            UpdateShoulderOffset();
        }

        void OnEnable()
        {
            if (input != null) input.PausePressed += ToggleCursor;
            SetCursorLocked(lockCursor);
        }

        void OnDisable()
        {
            if (input != null) input.PausePressed -= ToggleCursor;
            SetCursorLocked(false);
        }

        /// <summary>Copies distance, height and pitch range from the settings asset (call again after a settings change).</summary>
        public void ApplySettings()
        {
            if (settings == null || _orbital == null) return;
            _orbital.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.Sphere;
            _orbital.TrackerSettings.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.WorldSpace;
            _orbital.Radius = settings.cameraDistance;
            UpdateShoulderOffset();
            _orbital.VerticalAxis.Range = new Vector2(settings.minPitch, settings.maxPitch);
            if (_camera != null) _camera.Lens.FieldOfView = settings.cameraFieldOfView;
            if (_composer != null)
            {
                _composer.TargetOffset = new Vector3(0f, settings.cameraTargetHeight, 0f);
                var composition = _composer.Composition;
                composition.ScreenPosition = settings.cameraScreenPosition;
                _composer.Composition = composition;
            }
        }

        void Update()
        {
            if (settings == null || input == null) return;
            if (lockCursor && Cursor.lockState != CursorLockMode.Locked)
            {
                UpdateShoulderOffset();
                return;
            }

            Vector2 look = input.Look;
            Vector2 deltaDeg = input.LookIsPointerDelta
                ? look * settings.mouseSensitivity
                : look * (settings.gamepadLookSpeed * Time.deltaTime);
            deltaDeg*=GamePreferences.LookScale;
            if (!settings.invertY) deltaDeg.y = -deltaDeg.y;

            _orbital.HorizontalAxis.Value = _orbital.HorizontalAxis.ClampValue(_orbital.HorizontalAxis.Value + deltaDeg.x);
            _orbital.VerticalAxis.Value = Mathf.Clamp(_orbital.VerticalAxis.Value + deltaDeg.y, settings.minPitch, settings.maxPitch);
            UpdateShoulderOffset();
        }

        void UpdateShoulderOffset()
        {
            if (settings == null || _orbital == null) return;
            Vector3 offset = Vector3.up * settings.cameraTargetHeight;
            if (_camera != null && _camera.Follow != null)
            {
                // The shoulder stays camera-right as the character turns underneath the orbit.
                Vector3 right = Quaternion.Euler(0f, _orbital.HorizontalAxis.Value, 0f) * Vector3.right;
                offset += right * settings.cameraShoulderOffset;
            }
            _orbital.TargetOffset = offset;
        }

        void ToggleCursor()
        {
            if (GameManager.Current != null) return; // the GameManager pauses and frees the cursor
            SetCursorLocked(Cursor.lockState != CursorLockMode.Locked);
        }

        void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
