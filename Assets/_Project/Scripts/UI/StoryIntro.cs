// AI-assisted: written with Claude (Opus 5.5): Kaelen's opening talk. See Docs/prompt_log.md.
using UnityEngine;
using UnityEngine.InputSystem;
using WhereIsDave.Core;
using WhereIsDave.Player;

namespace WhereIsDave.UI
{
    /// <summary>Kaelen's request before the first day. The day does not run while it is open.</summary>
    public sealed class StoryIntro : MonoBehaviour
    {
        /// <summary>False in automated tests.</summary>
        public static bool Enabled { get; set; } = true;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => Enabled = true;

        public int Page { get; private set; }
        GameManager game;
        PlayerInputReader input;
        int pages;

        public void Open(GameManager manager, PlayerInputReader reader)
        {
            game = manager;
            input = reader;
            pages = StoryLines.Current.intro.Length + 1;
            Hold();
        }

        void Hold()
        {
            input.InDialogue = true;
            Time.timeScale = 0f;
            game.Clock.Stop();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Update()
        {
            if (game.State != GameState.Playing) return;
            Hold(); // also after the pause menu gave the time back
            var keys = Keyboard.current;
            if (keys != null && (keys.enterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame)) Next();
        }

        public void Next()
        {
            if (++Page >= pages) Close();
        }

        public void Close()
        {
            enabled = false;
            input.InDialogue = false;
            Time.timeScale = 1f;
            game.Clock.Resume();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Destroy(this);
        }

        void OnGUI()
        {
            if (!game || game.State != GameState.Playing || Page >= pages) return;
            GUI.depth = -10;
            using var screen = FieldUI.Scaled(out float w, out float h);
            var story = StoryLines.Current;
            bool controls = Page == pages - 1;
            float width = Mathf.Min(760, w - 32), height = controls ? 292 : 222;
            var box = new Rect((w - width) / 2, h - height - 40, width, height);
            FieldUI.Fill(new(0, 0, w, h), new Color(.06f, .13f, .11f, .25f));
            FieldUI.Fill(box, FieldUI.Paper);
            FieldUI.Fill(new(box.x, box.y, width, 46), FieldUI.Green);
            GUI.Label(new(box.x + 20, box.y + 7, width - 40, 34), controls ? "How to bring Dave home" : "Kaelen", FieldUI.Label(22, Color.white, true));
            GUI.Label(new(box.x + 20, box.y + 60, width - 40, height - 120), controls ? story.howTo : story.intro[Page], FieldUI.Label(controls ? 18 : 20, FieldUI.Ink));
            if (FieldUI.Button(new(box.xMax - 180, box.yMax - 54, 160, 40), controls ? "Start the day" : "Next", true, 17)) Next();
            else if (!controls && FieldUI.Button(new(box.x + 20, box.yMax - 54, 110, 40), "Skip", false, 17)) Close();
        }
    }
}
