// AI-assisted: written with Claude (Opus 5.5): self test that plays a finished build with a virtual keyboard. See Docs/prompt_log.md.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using WhereIsDave.AI;
using WhereIsDave.Core;
using WhereIsDave.Investigation;
using WhereIsDave.UI;

namespace WhereIsDave.Dev
{
    /// <summary>
    /// Checks a finished build: WhereIsDave.exe -autoplay "C:/some/folder" plays one whole day with a virtual
    /// keyboard (the same key bindings a player uses), writes report.txt and pictures there and quits.
    /// Without the argument this script does nothing.
    /// </summary>
    public sealed class AutoPlay : MonoBehaviour
    {
        const float GameSpeed = 2f, ModelWait = 120f, TimeLimit = 900f;
        string folder;
        Keyboard keys;
        readonly HashSet<Key> held = new();
        readonly List<string> report = new();
        int failures, errors;
        Interactor actor;
        DaveBrain cat;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            var arguments = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(arguments, "-autoplay");
            if (Application.isEditor || at < 0 || at + 1 >= arguments.Length) return;
            var player = new GameObject("Auto play").AddComponent<AutoPlay>();
            DontDestroyOnLoad(player.gameObject);
            player.folder = arguments[at + 1];
        }

        IEnumerator Start()
        {
            Directory.CreateDirectory(folder);
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            Application.logMessageReceived += (text, trace, type) =>
            {
                if (type is LogType.Log or LogType.Warning) { if (text.StartsWith("[Dialogue]")) Note(text); return; }
                errors++;
                Note("ERROR " + text + " " + trace);
            };
            keys = InputSystem.AddDevice<Keyboard>("AutoPlay keyboard");
            // Whoever uses this computer meanwhile types and clicks into other windows; the game must not hear it.
            foreach (var device in InputSystem.devices.Where(d => d is Keyboard or Pointer or Gamepad && d != keys).ToArray()) InputSystem.DisableDevice(device);
            keys.MakeCurrent();
            AudioListener.volume = 0;
            Note($"{Application.productName} {Application.version}, {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}");
            StartCoroutine(Watchdog());
            yield return Play();
            Finish();
        }

        IEnumerator Watchdog()
        {
            yield return new WaitForSecondsRealtime(TimeLimit);
            Check(false, "finished in time");
            Finish();
        }

        void Finish()
        {
            Check(errors == 0, "no errors in the log");
            Note(failures == 0 ? "RESULT PASSED" : "RESULT FAILED " + failures);
            Application.Quit(failures == 0 ? 0 : 1);
        }

        void LateUpdate()
        {
            // Never take the mouse away from whoever uses this computer meanwhile.
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Note(string line)
        {
            report.Add($"{Time.realtimeSinceStartup,6:0.0} s  {line}");
            File.WriteAllLines(Path.Combine(folder, "report.txt"), report);
        }

        void Check(bool good, string what)
        {
            if (!good) failures++;
            Note((good ? "ok    " : "FAIL  ") + what);
        }

        void Send() => InputSystem.QueueStateEvent(keys, new KeyboardState(held.ToArray()));
        void Hold(Key key, bool down) { if (down ? held.Add(key) : held.Remove(key)) Send(); }

        IEnumerator Press(Key key)
        {
            Hold(key, true);
            yield return new WaitForSecondsRealtime(.12f);
            Hold(key, false);
            yield return new WaitForSecondsRealtime(.2f);
        }

        IEnumerator Picture(string file)
        {
            yield return new WaitForSecondsRealtime(.3f);
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, file + ".png"));
            yield return new WaitForSecondsRealtime(.4f);
        }

        IEnumerator Play()
        {
            yield return new WaitForSecondsRealtime(2);
            Check(SceneManager.GetActiveScene().name == ProjectInfo.SceneMainMenu, "starts in the main menu");
            Check(ParkAudio.Current && ParkAudio.Current.HasClip(AudioCue.Morning), "music is in the build");
            Check(SceneManager.sceneCountInBuildSettings == 2, "two scenes in the build");
            yield return Picture("1_menu");
            FindAnyObjectByType<GameMenus>().StartSearch();
            while (SceneManager.GetActiveScene().name != ParkLayout.SceneName) yield return null;
            yield return new WaitForSecondsRealtime(1.5f);
            yield return Picture("2_intro");
            Check(FindAnyObjectByType<StoryIntro>(), "Kaelen asks for help");
            for (int i = 0; i < 12 && FindAnyObjectByType<StoryIntro>(); i++) yield return Press(Key.Space);
            Check(!FindAnyObjectByType<StoryIntro>(), "Space closes the opening talk");

            var game = GameManager.Current;
            actor = FindAnyObjectByType<Interactor>();
            cat = FindAnyObjectByType<DaveBrain>();
            yield return Press(Key.Escape);
            Check(game.State == GameState.Paused, "Esc pauses");
            yield return Picture("3_pause");
            yield return Press(Key.Escape);
            Check(game.State == GameState.Playing, "Esc continues");
            float ground = actor.transform.position.y, top = ground;
            Hold(Key.Space, true);
            for (float t = 0; t < .5f; t += Time.deltaTime) { top = Mathf.Max(top, actor.transform.position.y); yield return null; }
            Hold(Key.Space, false);
            Check(top > ground + .5f, "Space jumps");

            yield return Go(ParkLayout.Clues[0], 1.2f);
            yield return Press(Key.E);
            Check(actor.Book.Clues.Count == 1, "E takes the first clue");
            yield return Press(Key.Tab);
            yield return Press(Key.Q);
            yield return Press(Key.Q);
            Check(actor.GetComponent<Player.PlayerInputReader>().InNotebook, "Tab opens the notebook");
            yield return Picture("4_map");
            yield return Press(Key.Tab);
            Check(!actor.GetComponent<Player.PlayerInputReader>().InNotebook, "Tab closes it");

            // The dialogue model needs a while to load; the clock runs on, as for a player.
            for (float t = 0; t < ModelWait && !LocalDialogue.Ready; t += .5f) yield return new WaitForSecondsRealtime(.5f);
            Check(LocalDialogue.Ready, "the dialogue model started by itself");
            var talk = actor.GetComponent<WitnessTalk>();
            yield return Go(ParkLayout.Kaelen + new Vector3(-.6f, 0, -1.3f), .5f);
            yield return Press(Key.E);
            Check(actor.GetComponent<Player.PlayerInputReader>().InDialogue, "E talks to Kaelen");
            yield return Answer(talk);
            talk.Ask(false, "What do you like to cook on Sundays?");
            yield return Answer(talk);
            Check(talk.Status.StartsWith("Model"), "a free question gets a model answer");
            yield return Picture("5_talk");
            talk.Ask(false, "Shut up, you useless fool.");
            yield return Answer(talk);
            Check(talk.LastTone == Tone.Rude && talk.Moods[Neighbor.Kaelen].UpsetFor(actor.Elapsed) > 0, "rude words upset the neighbor");
            talk.Ask(false, "I am sorry, please forgive me.");
            yield return Answer(talk);
            Check(talk.Moods[Neighbor.Kaelen].UpsetFor(actor.Elapsed) <= 0, "an apology helps");
            talk.Close();

            Time.timeScale = GameSpeed;
            yield return Search(game);
            Time.timeScale = 1;
            Check(game.State == GameState.Won, $"brought Dave home at {DayTime.Label(actor.Elapsed)}");
            yield return new WaitForSecondsRealtime(1);
            yield return Picture("7_ending");
            game.RestartDay();
            yield return new WaitForSecondsRealtime(2);
            Check(GameManager.Current.State == GameState.Playing && FindAnyObjectByType<Interactor>().Book.Day == 2, "another day starts");
        }

        IEnumerator Answer(WitnessTalk talk)
        {
            for (float t = 0; t < 20 && talk.Answer is (null or "..."); t += .1f) yield return new WaitForSecondsRealtime(.1f);
            Note("      " + talk.Status + " | " + talk.Answer);
        }

        IEnumerator Go(Vector3 goal, float near)
        {
            for (float t = 0; t < 40 && Flat(goal - actor.transform.position).magnitude > near; t += Time.deltaTime) { Walk(goal, false); yield return null; }
            Stop();
            Check(Flat(goal - actor.transform.position).magnitude <= near + .3f, "walked to " + goal);
        }

        /// <summary>Looks for Dave stop by stop, waits until he is hungry, feeds him and walks him home.</summary>
        IEnumerator Search(GameManager game)
        {
            var loop = actor.GetComponent<RecoveryLoop>();
            var tour = StopMarker.Active.OrderBy(s => s.Definition.mapNumber).Select(s => s.Position).ToList();
            int leg = 0, bowls = 0;
            float seen = -99, nextPress = 0;
            bool found = false, following = false;
            Vector3 last = default;
            while (game.State == GameState.Playing)
            {
                Vector3 me = actor.transform.position, dave = cat.transform.position;
                float gap = Vector3.Distance(me, dave);
                bool clear = !cat.InShortcut && gap < 25 && loop.Senses.Clear(me + Vector3.up * 1.5f, dave + Vector3.up * .3f);
                if (clear) { seen = Time.time; last = dave; if (!found) { found = true; Note($"saw Dave at {DayTime.Label(actor.Elapsed)}"); } }
                Key press = Key.None;
                if (cat.State == DaveState.Follow)
                {
                    if (!following) { following = true; Note($"Dave follows from {DayTime.Label(actor.Elapsed)}"); yield return Picture("6_following"); }
                    if (gap > 5) Stop(); else Walk(ParkLayout.Home, false);
                }
                else if (cat.AtBowl)
                {
                    if (loop.CanInvite) { Stop(); press = Key.E; } else Walk(dave, false);
                }
                else if (Time.time - seen < 6)
                {
                    if (gap > 4.5f) Walk(last, gap > 13); else Stop();
                    if (gap <= 5.5f && clear && !loop.HasBowl && loop.DaveHungry && cat.State != DaveState.Hide) press = Key.F;
                }
                else
                {
                    Walk(tour[leg % tour.Count], true);
                    if (Flat(tour[leg % tour.Count] - me).magnitude < 1.5f) leg++;
                }
                if (press != Key.None && Time.time > nextPress)
                {
                    nextPress = Time.time + 1;
                    if (press == Key.F) bowls++;
                    yield return Press(press);
                }
                yield return null;
            }
            Stop();
            Note($"bowls {bowls}, clues {actor.Book.Clues.Count}, notes {actor.Book.Statements.Count}, wrong guesses {game.WrongGuesses}");
        }

        readonly List<Vector3> way = new();
        Vector3 wayGoal, anchor;
        float nextWay, stillSince, sidestepUntil;
        int side = 1;

        /// <summary>Presses the WASD keys that point along the walkable way to the goal.</summary>
        void Walk(Vector3 goal, bool run)
        {
            Vector3 me = actor.transform.position;
            if (Time.time >= nextWay || (goal - wayGoal).sqrMagnitude > 1)
            {
                nextWay = Time.time + .5f;
                wayGoal = goal;
                way.Clear();
                var filter = new NavMeshQueryFilter { agentTypeID = cat.Agent.agentTypeID, areaMask = NavMesh.AllAreas & ~(1 << NavMesh.GetAreaFromName("CatPath")) };
                var path = new NavMeshPath();
                if (NavMesh.SamplePosition(me, out var a, 2, filter) && NavMesh.SamplePosition(goal, out var b, 3, filter)
                    && NavMesh.CalculatePath(a.position, b.position, filter, path)) way.AddRange(path.corners.Skip(1));
                if (way.Count == 0) way.Add(goal);
            }
            while (way.Count > 1 && Flat(way[0] - me).magnitude < .5f) way.RemoveAt(0);
            Vector3 direction = Flat(way[0] - me).normalized;
            if ((me - anchor).sqrMagnitude > .25f) { anchor = me; stillSince = Time.time; }
            else if (Time.time - stillSince > 2) { stillSince = Time.time; sidestepUntil = Time.time + .8f; side = -side; }
            if (Time.time < sidestepUntil) direction = Quaternion.Euler(0, 80 * side, 0) * direction;
            Vector3 local = Quaternion.Inverse(Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0)) * direction;
            const float diagonal = .38f; // sine of 22.5 degrees: picks the nearest of eight directions
            Hold(Key.W, local.z > diagonal);
            Hold(Key.S, local.z < -diagonal);
            Hold(Key.D, local.x > diagonal);
            Hold(Key.A, local.x < -diagonal);
            Hold(Key.LeftShift, run);
        }

        void Stop()
        {
            foreach (var key in new[] { Key.W, Key.A, Key.S, Key.D, Key.LeftShift }) Hold(key, false);
            stillSince = Time.time;
        }

        static Vector3 Flat(Vector3 v) => new(v.x, 0, v.z);
    }
}
