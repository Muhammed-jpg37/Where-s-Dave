// AI-assisted: written with Codex: tests for the developer panel. See Docs/prompt_log.md.
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using WhereIsDave.Core;
using WhereIsDave.Dev;
using WhereIsDave.Player;

namespace WhereIsDave.Tests
{
    public class DevPanelTests
    {
        [UnityTest]
        public IEnumerator InspectionTools([Values("DevGym", "Neighborhood")] string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene);
            yield return null;
            yield return null;
            var panel = Object.FindAnyObjectByType<DevPanel>();
            var player = Object.FindAnyObjectByType<PlayerController>();
            Assert.IsNotNull(panel);
            panel.Toggle();
            var ui = panel.GetComponent<UIDocument>().rootVisualElement;
            Assert.IsFalse(player.enabled);
            Assert.AreEqual(GameState.Playing, GameManager.Current.State);
            ui.Q<Toggle>("NavMesh").value = true;
            ui.Q<Toggle>("Dave route").value = true;
            ui.Q<Toggle>("Distance").value = true;
            ui.Q<Toggle>("Free camera").value = true;
            panel.Toggle();
            yield return null;
            Assert.IsFalse(player.enabled);
            Assert.IsFalse(Object.FindAnyObjectByType<PlayerCameraController>().enabled);
            Assert.Greater(panel.GetComponentInChildren<MeshFilter>().sharedMesh.vertexCount, 0);
            Assert.IsTrue(panel.GetComponentInChildren<LineRenderer>().enabled);
            StringAssert.Contains("DAVE", ui.Q<Label>(className:"telemetry").text);
            panel.Toggle();
            ui.Q<Toggle>("Free camera").value = false;
            ui.Q<Toggle>("NavMesh").value = false;
            ui.Q<Toggle>("Dave route").value = false;
            panel.Toggle();
            Assert.IsTrue(player.enabled);
            Assert.IsTrue(Object.FindAnyObjectByType<PlayerCameraController>().enabled);
            Assert.IsFalse(panel.GetComponentInChildren<MeshRenderer>().enabled);
            Assert.IsFalse(panel.GetComponentInChildren<LineRenderer>().enabled);
            GameManager.Current.Pause();
            panel.Toggle();
            panel.Toggle();
            Assert.AreEqual(GameState.Paused, GameManager.Current.State);
            GameManager.Current.Resume();
        }
    }
}
