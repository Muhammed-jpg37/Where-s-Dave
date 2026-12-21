// AI-assisted: written with Claude (Opus 5.5): test that no faces overlap. See Docs/prompt_log.md.
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using WhereIsDave.EditorTools;

namespace WhereIsDave.Tests
{
    /// <summary>No greybox boxes may share an overlapping, same-facing face: that shows up as z-fighting (debug.md Bug 3).</summary>
    public class ZFightingTests
    {
        [TestCase("Assets/_Project/Scenes/Neighborhood.unity")]
        [TestCase("Assets/_Project/Scenes/TestRange.unity")]
        public void Scene_HasNoCoplanarOverlappingFaces(string path)
        {
            var scene = SceneManager.GetSceneByPath(path);
            bool openedByTest = !scene.isLoaded;
            if (openedByTest) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                var issues = CoplanarFaceChecker.Check(scene);
                Assert.That(issues, Is.Empty, string.Join("\n", issues));
            }
            finally
            {
                if (openedByTest) EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
