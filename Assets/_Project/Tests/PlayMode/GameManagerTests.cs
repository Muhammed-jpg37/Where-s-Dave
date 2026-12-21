// AI-assisted: written with Claude (Opus 5.5): tests for pausing, losing, winning and restarting. See Docs/prompt_log.md.
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.Core;
using WhereIsDave.Player;

namespace WhereIsDave.Tests
{
    /// <summary>
    /// Phase 4 in the Neighborhood: the day runs and is lost at sunset, pause freezes time,
    /// 3 wrong guesses lose, a win ends the run. Uses a 2 s day so the tests run fast.
    /// </summary>
    public class GameManagerTests
    {
        GameSettings _fast;
        GameManager _game;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return SceneManager.LoadSceneAsync(ProjectInfo.SceneNeighborhood, LoadSceneMode.Single);
            yield return null;
            _fast = ScriptableObject.CreateInstance<GameSettings>();
            _fast.dayLengthSeconds = 2f;
            _fast.midDayWarningAt = 0.5f;
            _fast.finalWarningSecondsLeft = 0.5f;
            _game = Object.FindAnyObjectByType<GameManager>();
            Assert.IsNotNull(_game, "GameManager missing in Neighborhood");
            _game.Configure(_fast, _game.Clock, Object.FindAnyObjectByType<PlayerInputReader>());
            _game.StartRun();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            Object.Destroy(_fast);
        }

        [UnityTest]
        public IEnumerator Day_RunsOut_LosesBySunset_AfterWarnings()
        {
            var events = new List<string>();
            _game.MidDayWarning += () => events.Add("mid");
            _game.FinalWarning += () => events.Add("final");
            _game.GameLost += r => events.Add("lost:" + r);
            Assert.AreEqual(GameState.Playing, _game.State);

            float timeout = 5f;
            while (_game.State == GameState.Playing && timeout > 0f) { timeout -= Time.unscaledDeltaTime; yield return null; }

            CollectionAssert.AreEqual(new[] { "mid", "final", "lost:Sunset" }, events);
            Assert.AreEqual(GameState.Lost, _game.State);
            Assert.AreEqual(LoseReason.Sunset, _game.LoseReason);
            Assert.AreEqual(0f, Time.timeScale, "game freezes when the run ends");
        }

        [UnityTest]
        public IEnumerator Pause_FreezesClock_ResumeContinues()
        {
            yield return new WaitForSeconds(0.3f);
            _game.Pause();
            Assert.AreEqual(GameState.Paused, _game.State);
            Assert.AreEqual(0f, Time.timeScale);
            float remaining = _game.Clock.Remaining;
            for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime) yield return null;
            Assert.AreEqual(remaining, _game.Clock.Remaining, 1e-4f, "time must not pass while paused");

            _game.Resume();
            Assert.AreEqual(GameState.Playing, _game.State);
            Assert.AreEqual(1f, Time.timeScale);
            yield return new WaitForSeconds(0.2f);
            Assert.Less(_game.Clock.Remaining, remaining, "time runs again after resume");
        }

        [UnityTest]
        public IEnumerator ThreeWrongGuesses_LoseRun()
        {
            var counts = new List<int>();
            _game.WrongGuessesChanged += (used, max) => counts.Add(used);
            _game.RegisterWrongGuess();
            _game.RegisterWrongGuess();
            Assert.AreEqual(GameState.Playing, _game.State, "2 wrong guesses are allowed");
            _game.RegisterWrongGuess();
            Assert.AreEqual(GameState.Lost, _game.State);
            Assert.AreEqual(LoseReason.WrongGuesses, _game.LoseReason);
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, counts);
            _game.RegisterWrongGuess();
            Assert.AreEqual(3, _game.WrongGuesses, "no guesses count after the run ended");
            yield return null;
        }

        [UnityTest]
        public IEnumerator Win_EndsRun_AndSunsetCannotLoseAfterwards()
        {
            bool won = false, lost = false;
            _game.GameWon += () => won = true;
            _game.GameLost += _ => lost = true;
            _game.Win();
            Assert.IsTrue(won);
            Assert.AreEqual(GameState.Won, _game.State);
            _game.Clock.Advance(10f);
            _game.TogglePause();
            Assert.IsFalse(lost, "a won run cannot be lost");
            Assert.AreEqual(GameState.Won, _game.State, "pause does nothing after the run ended");
            yield return null;
        }

        [UnityTest]
        public IEnumerator Sun_FollowsTheDay()
        {
            var sun = RenderSettings.sun != null ? RenderSettings.sun : Object.FindAnyObjectByType<Light>();
            yield return null;
            float morningPitch = sun.transform.eulerAngles.x;
            Color morningColor = sun.color;
            _game.Clock.Advance(1.9f);
            yield return null;
            Assert.Less(sun.transform.eulerAngles.x, morningPitch - 20f, "sun sinks toward the horizon");
            Assert.Greater(sun.color.r - sun.color.b, morningColor.r - morningColor.b, "light turns orange");
        }
    }
}
