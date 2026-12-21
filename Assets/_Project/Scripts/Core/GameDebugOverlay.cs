// AI-assisted: written with Claude (Opus 5.5): developer overlay with time and game state. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    /// <summary>
    /// Developer HUD until the real UI exists (Phase 9 / 12): time left, state, wrong guesses,
    /// Kaelen's warnings, and buttons to test the run (resume, +60 s, wrong guess, restart).
    /// Only in the editor and development builds.
    /// </summary>
    public class GameDebugOverlay : MonoBehaviour
    {
        [SerializeField] GameManager game;
        [Tooltip("Debug button: how far '+ time' moves the day.")]
        [SerializeField] float skipSeconds = 60f;
        [Tooltip("How long a warning message stays on screen (real seconds).")]
        [SerializeField] float messageSeconds = 4f;

        /// <summary>F1 shows or hides the developer overlays (editor and development builds).</summary>
        public static bool Visible { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Hide() => Visible = false;
        void Update()
        {
            if (Debug.isDebugBuild && UnityEngine.InputSystem.Keyboard.current?.f1Key.wasPressedThisFrame == true) Visible = !Visible;
        }

        string _message;
        float _messageUntil;

        public void Configure(GameManager manager) => game = manager;

        void OnEnable()
        {
            if (game == null) return;
            game.MidDayWarning += OnMidDay;
            game.FinalWarning += OnFinal;
        }

        void OnDisable()
        {
            if (game == null) return;
            game.MidDayWarning -= OnMidDay;
            game.FinalWarning -= OnFinal;
        }

        void OnMidDay() => Show("Kaelen: \"Half the day is gone already...\" (4 min)");
        void OnFinal() => Show("Kaelen: \"The sun is setting! Hurry!\" (last minute)");

        void Show(string text) { _message = text; _messageUntil = Time.realtimeSinceStartup + messageSeconds; }

        void OnGUI()
        {
            if (!Visible || game == null || game.Clock == null) return;

            float remaining = Mathf.Max(0f, game.Clock.Remaining);
            int min = Mathf.FloorToInt(remaining / 60f), sec = Mathf.FloorToInt(remaining % 60f);
            float height = game.State == GameState.Paused ? 170f : game.IsRunOver ? 95f : 55f;
            GUILayout.BeginArea(new Rect(Screen.width - 250f, 10f, 240f, height), GUI.skin.box);
            GUILayout.Label($"Sun sets in {min:00}:{sec:00}");
            GUILayout.Label($"State: {game.State}   Wrong guesses: {game.WrongGuesses}/{game.MaxWrongGuesses}");

            if (game.State == GameState.Paused)
            {
                GUILayout.Label("PAUSED (Esc to resume)");
                if (GUILayout.Button("Resume")) game.Resume();
                if (GUILayout.Button($"+{skipSeconds:0} s (debug)")) game.Clock.Advance(skipSeconds);
                if (GUILayout.Button("Wrong guess (debug)")) game.RegisterWrongGuess();
                if (GUILayout.Button("Win (debug)")) game.Win();
            }
            else if (game.State == GameState.Lost)
            {
                GUILayout.Label(game.LoseReason == LoseReason.Sunset ? "The sun has set." : "Too many wrong guesses.");
                if (GUILayout.Button("Try again")) game.RestartDay();
            }
            else if (game.State == GameState.Won)
            {
                GUILayout.Label("Dave is home!");
                if (GUILayout.Button("Play again")) game.RestartDay();
            }
            GUILayout.EndArea();

            if (!string.IsNullOrEmpty(_message) && Time.realtimeSinceStartup < _messageUntil)
                GUI.Box(new Rect(Screen.width * 0.5f - 220f, 20f, 440f, 28f), _message);
        }
    }
}
