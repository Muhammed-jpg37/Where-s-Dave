// AI-assisted: written with Claude (Opus 5.5): reads the input actions; later changed with Codex. See Docs/prompt_log.md.
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using WhereIsDave.Core;

namespace WhereIsDave.Player
{
    /// <summary>
    /// Reads the "Player" map of the project-wide input actions (IA_Player) by name
    /// and turns button presses into C# events. Gameplay scripts listen to these
    /// events instead of touching the Input System directly.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour, IPlayerInputSource
    {
        public event Action InteractPressed;
        public event Action NotebookPressed;
        public event Action BowlPressed;
        public event Action PausePressed;

        InputActionMap _map;
        InputAction _move, _look, _run, _jump, _interact, _notebook, _bowl, _pause;

        public bool InDialogue {get;set;}
        public bool InNotebook {get;set;}
        public Vector2 Move => !InDialogue && !InNotebook && _move != null ? Vector2.ClampMagnitude(_move.ReadValue<Vector2>(), 1f) : Vector2.zero;
        public bool RunHeld => !InDialogue && !InNotebook && _run != null && _run.IsPressed();
        public bool JumpPressed => !InDialogue && !InNotebook && _jump != null && _jump.WasPressedThisFrame();
        public Vector2 Look => !InDialogue && !InNotebook && _look != null ? _look.ReadValue<Vector2>() : Vector2.zero;
        public bool LookIsPointerDelta => _look?.activeControl?.device is Pointer;

        void OnEnable()
        {
            var asset = InputSystem.actions;
            if (asset == null)
            {
                Debug.LogError("[PlayerInputReader] No project-wide input actions. Assign IA_Player in Project Settings > Input System Package.", this);
                return;
            }

            _map = asset.FindActionMap(ProjectInfo.ActionMapPlayer, throwIfNotFound: true);
            _move = _map.FindAction(ProjectInfo.ActionMove, true);
            _look = _map.FindAction(ProjectInfo.ActionLook, true);
            _run = _map.FindAction(ProjectInfo.ActionRun, true);
            _jump = _map.FindAction(ProjectInfo.ActionJump, true);
            _interact = _map.FindAction(ProjectInfo.ActionInteract, true);
            _notebook = _map.FindAction(ProjectInfo.ActionNotebook, true);
            _bowl = _map.FindAction(ProjectInfo.ActionBowl, true);
            _pause = _map.FindAction(ProjectInfo.ActionPause, true);

            _interact.performed += OnInteract;
            _notebook.performed += OnNotebook;
            _bowl.performed += OnBowl;
            _pause.performed += OnPause;
            _map.Enable();
        }

        void OnDisable()
        {
            if (_map == null) return;
            _interact.performed -= OnInteract;
            _notebook.performed -= OnNotebook;
            _bowl.performed -= OnBowl;
            _pause.performed -= OnPause;
            _map = null;
        }

        void OnInteract(InputAction.CallbackContext _) => InteractPressed?.Invoke();
        void OnNotebook(InputAction.CallbackContext _) => NotebookPressed?.Invoke();
        void OnBowl(InputAction.CallbackContext _) => BowlPressed?.Invoke();
        void OnPause(InputAction.CallbackContext _) => PausePressed?.Invoke();
    }
}
