// AI-assisted: written with Claude (Opus 5.5): the tips of the first day. See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.AI;
using WhereIsDave.Core;
using WhereIsDave.Investigation;
using WhereIsDave.Player;

namespace WhereIsDave.UI
{
    /// <summary>One short tip at a time on the first day. Doing something early skips the tips before it.</summary>
    public sealed class TutorialTips : MonoBehaviour
    {
        const float ReadTime = 25f; // the guess and the last tip go away by themselves
        Interactor actor;
        RecoveryLoop loop;
        DaveBrain cat;
        PlayerInputReader input;
        Vector3 last;
        float walked, shown;
        public int Step { get; private set; }

        public void Bind(Interactor player, RecoveryLoop recovery, DaveBrain dave)
        {
            actor = player;
            loop = recovery;
            cat = dave;
            input = player.GetComponent<PlayerInputReader>();
            last = transform.position;
        }

        void Update()
        {
            if (Time.deltaTime <= 0f) return;
            walked += Vector3.Distance(last, transform.position);
            last = transform.position;
            shown += Time.deltaTime;
            int next = Step;
            if (walked > 8f) next = Mathf.Max(next, 1);
            if (actor.Book.Clues.Count > 0) next = Mathf.Max(next, 2);
            if (next == 2 && actor.Book.Profiles.Count > 0) next = 3;
            if (next == 3 && (actor.Book.Guesses.Count > 0 || (Step == 3 && shown > ReadTime))) next = 4;
            if (loop.HasBowl) next = Mathf.Max(next, 5);
            else if (Step == 5 && cat.State != DaveState.Follow) next = 4;
            if (cat.State == DaveState.Follow) next = Mathf.Max(next, 6);
            if (next == 6 && Step == 6 && shown > ReadTime) { enabled = false; return; }
            if (next == Step) return;
            Step = next;
            shown = 0f;
        }

        void OnGUI()
        {
            var game = GameManager.Current;
            var tips = StoryLines.Current.tips;
            if (!game || game.State != GameState.Playing || input.InDialogue || input.InNotebook || Step >= tips.Length) return;
            using var screen = FieldUI.Scaled(out _, out _);
            var box = new Rect(16, FieldUI.HudTop + 122, 268, 104);
            FieldUI.Fill(box, FieldUI.Paper);
            FieldUI.Fill(new(box.x, box.y, 5, box.height), FieldUI.Gold);
            GUI.Label(new(box.x + 16, box.y + 6, box.width - 24, 24), "TIP", FieldUI.Label(13, FieldUI.Green, true));
            GUI.Label(new(box.x + 16, box.y + 25, box.width - 24, box.height - 27), tips[Step], FieldUI.Label(15, FieldUI.Ink));
        }
    }
}
