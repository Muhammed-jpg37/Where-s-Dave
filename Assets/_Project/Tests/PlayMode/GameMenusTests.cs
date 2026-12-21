// AI-assisted: written with Codex: test for the menu, pause and return flow. See Docs/prompt_log.md.
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.Core;
using WhereIsDave.Investigation;
using WhereIsDave.UI;

namespace WhereIsDave.Tests
{
    public sealed class GameMenusTests
    {
        [UnityTest]
        public IEnumerator TitleStartsParkAndPauseCanReturnToFreshSearch()
        {
            yield return SceneManager.LoadSceneAsync(ProjectInfo.SceneMainMenu);
            yield return null;
            Assert.IsNull(GameManager.Current);
            var title=Object.FindAnyObjectByType<GameMenus>();
            Assert.IsNotNull(title);
            title.StartSearch();
            yield return WaitForScene(ParkLayout.SceneName);
            yield return null;
            var game=GameManager.Current;
            Assert.IsNotNull(game);
            Assert.AreEqual(GameState.Playing,game.State);
            var actor=Object.FindAnyObjectByType<Interactor>();
            Assert.IsTrue(actor.Items[0].Inspect(actor));
            game.Pause();
            var remaining=game.Clock.Remaining;
            yield return null;
            Assert.AreEqual(GameState.Paused,game.State);
            Assert.AreEqual(remaining,game.Clock.Remaining);
            var pauseMenu=Object.FindAnyObjectByType<GameMenus>();
            pauseMenu.OpenSettings();
            game.Resume();
            Assert.AreEqual(GameState.Playing,game.State);
            game.Pause();
            pauseMenu.ReturnToMenu();
            yield return WaitForScene(ProjectInfo.SceneMainMenu);
            yield return null;
            Assert.AreEqual(1f,Time.timeScale);
            Object.FindAnyObjectByType<GameMenus>().StartSearch();
            yield return WaitForScene(ParkLayout.SceneName);
            yield return null;
            Assert.IsEmpty(Object.FindAnyObjectByType<Interactor>().Book.Clues);
        }

        static IEnumerator WaitForScene(string name)
        {
            float deadline=Time.realtimeSinceStartup+10;
            while(SceneManager.GetActiveScene().name!=name && Time.realtimeSinceStartup<deadline)yield return null;
            Assert.AreEqual(name,SceneManager.GetActiveScene().name);
        }
    }
}
