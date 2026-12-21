// AI-assisted: written with Claude (Opus 5.5): tests for scenes and input actions. See Docs/prompt_log.md.
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;
using WhereIsDave.Core;

namespace WhereIsDave.Tests
{
    /// <summary>Phase 0 smoke tests: the skeleton (scenes, input asset, runtime assembly) is in place.</summary>
    public class ProjectSkeletonTests
    {
        const string InputAssetPath = "Assets/_Project/Input/IA_Player.inputactions";

        [Test]
        public void RuntimeAssembly_IsReferenced()
        {
            Assert.AreEqual("Where's Dave?", ProjectInfo.GameTitle);
        }

        [Test]
        public void BuildSettings_ContainAllGameScenes_MainMenuFirst()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            Assert.AreEqual("Assets/_Project/Scenes/MainMenu.unity", scenes.FirstOrDefault(), "MainMenu must be build index 0");
            CollectionAssert.Contains(scenes, "Assets/_Project/Scenes/Neighborhood.unity");
            CollectionAssert.Contains(scenes, "Assets/_Project/Scenes/TestRange.unity");
        }

        [Test]
        public void InputAsset_HasAllPlayerActions_AndIsProjectWide()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputAssetPath);
            Assert.IsNotNull(asset, "IA_Player.inputactions missing");
            var map = asset.FindActionMap(ProjectInfo.ActionMapPlayer, throwIfNotFound: false);
            Assert.IsNotNull(map, "Player map missing");
            foreach (var name in ProjectInfo.PlayerActions)
            {
                var action = map.FindAction(name);
                Assert.IsNotNull(action, $"Action {name} missing");
                Assert.Greater(action.bindings.Count, 0, $"Action {name} has no bindings");
            }
            Assert.AreSame(asset, InputSystem.actions, "IA_Player should be the project-wide actions asset");
        }

        [TestCase("Interact", "<Keyboard>/e")]
        [TestCase("Notebook", "<Keyboard>/tab")]
        [TestCase("Bowl", "<Keyboard>/f")]
        [TestCase("Pause", "<Keyboard>/escape")]
        [TestCase("Run", "<Keyboard>/leftShift")]
        [TestCase("Jump", "<Keyboard>/space")]
        public void InputAsset_KeyboardBindings_MatchGdd(string action, string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputAssetPath);
            var a = asset.FindActionMap(ProjectInfo.ActionMapPlayer).FindAction(action);
            Assert.IsTrue(a.bindings.Any(b => b.path == path), $"{action} should be bound to {path}");
        }

        [Test]
        public void ReleaseHoldsOnlyTheMenuAndThePark()
        {
            CollectionAssert.AreEqual(new[] { "MainMenu", "ParkNeighborhoodPrototype" },
                WhereIsDave.EditorTools.ReleaseBuilder.Scenes.Select(System.IO.Path.GetFileNameWithoutExtension));
            foreach (var scene in WhereIsDave.EditorTools.ReleaseBuilder.Scenes) FileAssert.Exists(scene);
        }
    }
}
