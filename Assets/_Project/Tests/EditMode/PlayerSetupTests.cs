// AI-assisted: written with Claude (Opus 5.5): tests for the player's data and prefab; later changed with Codex. See Docs/prompt_log.md.
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using WhereIsDave.EditorTools;
using WhereIsDave.Player;
using PlayerSettings = WhereIsDave.Player.PlayerSettings; // avoid clash with UnityEditor.PlayerSettings

namespace WhereIsDave.Tests
{
    /// <summary>Phase 1: SO_PlayerSettings holds the GDD values; PF_Player and the TestRange rig are wired.</summary>
    public class PlayerSetupTests
    {
        [Test]
        public void SettingsAsset_HasGddValues()
        {
            var s = AssetDatabase.LoadAssetAtPath<PlayerSettings>(PlayerRigBuilder.SettingsPath);
            Assert.IsNotNull(s, "SO_PlayerSettings missing");
            Assert.AreEqual(3.5f, s.walkSpeed, 1e-4f);
            Assert.AreEqual(6f, s.runSpeed, 1e-4f);
            Assert.AreEqual(2f, s.interactionRange, 1e-4f);
            Assert.AreEqual(3.2f, s.cameraDistance, 1e-4f);
            Assert.AreEqual(54f, s.cameraFieldOfView, 1e-4f);
            Assert.AreEqual(.65f, s.cameraShoulderOffset, 1e-4f);
            Assert.Less(s.cameraScreenPosition.x, 0f);
            Assert.Less(s.minPitch, s.maxPitch);
        }

        [Test]
        public void PlayerPrefab_IsWired()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerRigBuilder.PrefabPath);
            Assert.IsNotNull(prefab, "PF_Player missing");
            Assert.IsNotNull(prefab.GetComponent<CharacterController>());
            Assert.IsNotNull(prefab.GetComponent<PlayerInputReader>());
            var pc = prefab.GetComponent<PlayerController>();
            Assert.IsNotNull(pc);
            Assert.IsNotNull(pc.Settings, "PlayerController has no settings asset");
            Assert.AreEqual("Player", prefab.tag);
        }

        [Test]
        public void TestRange_HasPlayerAndCameraRig()
        {
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/TestRange.unity", OpenSceneMode.Additive);
            try
            {
                GameObject player = null, cam = null, main = null;
                foreach (var go in scene.GetRootGameObjects())
                {
                    if (go.name == "Player") player = go;
                    if (go.name == "PlayerFollowCamera") cam = go;
                    if (go.CompareTag("MainCamera")) main = go;
                }
                Assert.IsNotNull(player, "Player missing in TestRange");
                Assert.IsNotNull(cam, "PlayerFollowCamera missing");
                Assert.IsNotNull(main?.GetComponent<CinemachineBrain>(), "Main Camera needs a CinemachineBrain");
                var vcam = cam.GetComponent<CinemachineCamera>();
                Assert.AreSame(player.transform, vcam.Follow);
                Assert.IsNotNull(cam.GetComponent<CinemachineOrbitalFollow>());
                Assert.IsNotNull(cam.GetComponent<CinemachineRotationComposer>());
                var camController = cam.GetComponent<PlayerCameraController>();
                Assert.IsNotNull(camController);
                var so = new SerializedObject(camController);
                Assert.IsNotNull(so.FindProperty("settings").objectReferenceValue, "PlayerCameraController has no settings asset");
                Assert.IsNotNull(so.FindProperty("input").objectReferenceValue, "PlayerCameraController has no input reader");
                Assert.IsNotNull(player.GetComponent<PlayerController>().Settings, "Player instance has no settings asset");
            }
            finally
            {
                if (EditorSceneManager.GetActiveScene() != scene) EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
