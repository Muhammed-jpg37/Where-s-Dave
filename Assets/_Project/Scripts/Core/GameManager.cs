// AI-assisted: written with Claude (Opus 5.5): playing, paused, won and lost, and the restart; later changed with Codex. See Docs/prompt_log.md.
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using WhereIsDave.Player;
using WhereIsDave.Investigation;

namespace WhereIsDave.Core
{
    public enum GameState { Playing, Paused, Won, Lost }
    public enum LoseReason { None, Sunset, WrongGuesses }

    /// <summary>
    /// Owns the run: Playing / Paused / Won / Lost (GDD 3). Starts the DayClock, loses on sunset or
    /// on too many wrong guesses, pauses on Esc (timeScale 0, cursor free). Other systems report to
    /// it (RegisterWrongGuess, Win); the UI only listens to its events.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [SerializeField] GameSettings settings;
        [SerializeField] DayClock clock;
        [SerializeField] PlayerInputReader input;

        static (string scene, Notebook book)? nextDay;
        Notebook carriedBook;
        bool restarting;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetRestartState()=>nextDay=null;

        public Notebook TakeRestartNotebook()
        {
            var book=carriedBook;
            carriedBook=null;
            return book;
        }

        public static GameManager Current { get; private set; }

        public event Action<GameState, GameState> StateChanged;   // old, new
        public event Action<LoseReason> GameLost;
        public event Action GameWon;
        public event Action<int, int> WrongGuessesChanged;        // used, max
        public event Action MidDayWarning;                        // Kaelen, minute 4
        public event Action FinalWarning;                         // Kaelen, last 60 s

        public GameState State { get; private set; } = GameState.Playing;
        public LoseReason LoseReason { get; private set; } = LoseReason.None;
        public int WrongGuesses { get; private set; }
        public int MaxWrongGuesses => settings != null ? settings.maxWrongGuesses : 0;
        public GameSettings Settings => settings;
        public DayClock Clock => clock;
        public bool IsRunOver => State == GameState.Won || State == GameState.Lost;

        public void Configure(GameSettings gameSettings, DayClock dayClock, PlayerInputReader inputReader)
        {
            Unsubscribe();
            settings = gameSettings; clock = dayClock; input = inputReader;
            if (isActiveAndEnabled) Subscribe();
        }

        void Awake()
        {
            Current = this;
            if(nextDay is { } carry)
            {
                if(carry.scene==gameObject.scene.path)carriedBook=carry.book;
                nextDay=null;
            }
            Time.timeScale = 1f;
            if (settings == null) Debug.LogError("[GameManager] No GameSettings assigned.", this);
            if (clock == null) Debug.LogError("[GameManager] No DayClock assigned.", this);
            if (input == null) Debug.LogWarning("[GameManager] No PlayerInputReader assigned; Esc will not pause.", this);
        }

        void OnEnable() => Subscribe();
        void OnDisable() => Unsubscribe();

        void OnDestroy()
        {
            if (Current == this) { Current = null; Time.timeScale = 1f; }
        }

        void Start() => StartRun();

        /// <summary>Starts a fresh day (also used by tests after Configure).</summary>
        public void StartRun()
        {
            WrongGuesses = 0;
            LoseReason = LoseReason.None;
            Time.timeScale = 1f;
            if (clock != null) { clock.Configure(settings); clock.StartDay(); }
            SetState(GameState.Playing);
            WrongGuessesChanged?.Invoke(WrongGuesses, MaxWrongGuesses);
        }

        public void TogglePause()
        {
            if (State == GameState.Playing) Pause();
            else if (State == GameState.Paused) Resume();
        }

        public void Pause()
        {
            if (State != GameState.Playing) return;
            Time.timeScale = 0f;
            clock?.Stop();
            SetState(GameState.Paused);
        }

        public void Resume()
        {
            if (State != GameState.Paused) return;
            Time.timeScale = 1f;
            clock?.Resume();
            SetState(GameState.Playing);
        }

        /// <summary>A "he is here" guess at a stop where Dave is not (Phase 10). The last allowed one loses the run.</summary>
        public void RegisterWrongGuess()
        {
            if (IsRunOver) return;
            WrongGuesses++;
            WrongGuessesChanged?.Invoke(WrongGuesses, MaxWrongGuesses);
            if (WrongGuesses >= MaxWrongGuesses) Lose(LoseReason.WrongGuesses);
        }

        /// <summary>Dave delivered to Kaelen's house (Phase 10).</summary>
        public void Win()
        {
            if (IsRunOver) return;
            EndRun(GameState.Won);
            GameWon?.Invoke();
        }

        public void Lose(LoseReason reason)
        {
            if (IsRunOver) return;
            LoseReason = reason;
            EndRun(GameState.Lost);
            GameLost?.Invoke(reason);
        }

        /// <summary>Reloads this level and carries the notebook's learned knowledge into the next day.</summary>
        public void RestartDay()
        {
            Time.timeScale = 1f;
            if(restarting)return;
            restarting=true;
            foreach(var root in gameObject.scene.GetRootGameObjects())
            {
                var actor=root.GetComponentInChildren<Interactor>();
                if(!actor)continue;
                nextDay=(gameObject.scene.path,actor.Book.ForNextDay());
                break;
            }
            SceneManager.LoadScene(gameObject.scene.name);
        }

        void EndRun(GameState end)
        {
            clock?.Stop();
            Time.timeScale = 0f;
            SetState(end);
        }

        void SetState(GameState next)
        {
            bool locked = next == GameState.Playing;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
            if (next == State) return;
            var old = State;
            State = next;
            StateChanged?.Invoke(old, next);
        }

        void OnSunset() => Lose(LoseReason.Sunset);
        void OnMidDay() => MidDayWarning?.Invoke();
        void OnFinalWarning() => FinalWarning?.Invoke();

        void Subscribe()
        {
            if (input != null) input.PausePressed += TogglePause;
            if (clock != null)
            {
                clock.Sunset += OnSunset;
                clock.MidDayReached += OnMidDay;
                clock.FinalWarning += OnFinalWarning;
            }
        }

        void Unsubscribe()
        {
            if (input != null) input.PausePressed -= TogglePause;
            if (clock != null)
            {
                clock.Sunset -= OnSunset;
                clock.MidDayReached -= OnMidDay;
                clock.FinalWarning -= OnFinalWarning;
            }
        }
    }
}
