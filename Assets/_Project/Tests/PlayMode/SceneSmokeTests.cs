// AI-assisted: written with Claude (Opus 5.5): test that every scene loads. See Docs/prompt_log.md.
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.Core;

namespace WhereIsDave.Tests
{
    /// <summary>Phase 0 smoke test: each game scene loads in Play Mode with a camera and a light, without errors.</summary>
    public class SceneSmokeTests
    {
        [UnityTest]
        public IEnumerator Scene_Loads_WithCameraAndLight(
            [Values(ProjectInfo.SceneTestRange, ProjectInfo.SceneNeighborhood, ProjectInfo.SceneMainMenu)] string sceneName)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            yield return null;

            Assert.AreEqual(sceneName, SceneManager.GetActiveScene().name);
            Assert.IsNotNull(Camera.main, "Scene needs a MainCamera-tagged camera");
            Assert.IsNotNull(Object.FindAnyObjectByType<Light>(), "Scene needs a light");
        }
    }
}
