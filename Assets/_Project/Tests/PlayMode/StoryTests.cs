// AI-assisted: written with Claude (Opus 5.5): tests for the opening, tips and kittens. See Docs/prompt_log.md.
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.Core;
using WhereIsDave.Investigation;
using WhereIsDave.Player;
using WhereIsDave.UI;

namespace WhereIsDave.Tests
{
    public sealed class StoryTests
    {
        [TearDown] public void Restore() { StoryIntro.Enabled = false; Time.timeScale = 1f; }

        [UnityTest]
        public IEnumerator DayWaitsForKaelensRequest()
        {
            StoryIntro.Enabled = true;
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            yield return null;
            var game = GameManager.Current;
            var intro = Object.FindAnyObjectByType<StoryIntro>();
            Assert.IsNotNull(intro);
            float before = game.Clock.Remaining;
            game.Pause();
            yield return null;
            game.Resume();
            for (int i = 0; i < 5; i++) yield return null;
            Assert.AreEqual(before, game.Clock.Remaining, .2f, "Pausing during the talk must not start the day.");
            Assert.AreEqual(0f, Time.timeScale);
            for (int i = 0; i <= StoryLines.Current.intro.Length; i++) intro.Next();
            yield return null;
            yield return null;
            yield return null;
            Assert.IsFalse(intro);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(Object.FindAnyObjectByType<PlayerInputReader>().InDialogue);
            Assert.Less(game.Clock.Remaining, before);
        }

        [UnityTest]
        public IEnumerator KittensSleepInTheGreenhouseAndTipsFollowTheFirstClue()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            yield return null;
            var actor = Object.FindAnyObjectByType<Interactor>();
            var tips = Object.FindAnyObjectByType<TutorialTips>();
            Assert.AreEqual(0, tips.Step);
            Assert.IsTrue(actor.Items[0].Inspect(actor));
            yield return null;
            yield return null;
            Assert.AreEqual(2, tips.Step);

            var nest = Object.FindAnyObjectByType<KittenNest>();
            Assert.AreEqual(3, nest.transform.childCount);
            var body = actor.GetComponent<CharacterController>();
            body.enabled = false;
            actor.transform.position = nest.transform.position + new Vector3(-.8f, .1f, -.8f);
            body.enabled = true;
            Physics.SyncTransforms();
            yield return null;
            Assert.IsTrue(actor.TryInspect());
            Assert.AreEqual(StoryLines.Current.kittens, actor.GetComponent<RecoveryLoop>().Notice);
        }

        [UnityTest]
        public IEnumerator DayClockRunsFromMorningToSunset()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            Assert.AreEqual("09:00", DayTime.Label(0));
            Assert.AreEqual("14:00", DayTime.Label(240));
            Assert.AreEqual("19:00", DayTime.Label(480));
            Assert.AreEqual("19:00", DayTime.Sunset);
        }
    }
}
