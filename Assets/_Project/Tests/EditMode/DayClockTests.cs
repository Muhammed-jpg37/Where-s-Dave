// AI-assisted: written with Claude (Opus 5.5): tests for the day timer and sun. See Docs/prompt_log.md.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using WhereIsDave.Core;
using WhereIsDave.EditorTools;
using WhereIsDave.Player;

namespace WhereIsDave.Tests
{
    /// <summary>Phase 4: day timer rules, SO_GameSettings = GDD values, sun curve, GameSystems wired in the Neighborhood.</summary>
    public class DayClockTests
    {
        static List<string> Record(DayTimer t)
        {
            var log = new List<string>();
            t.MidDayReached += () => log.Add("mid");
            t.FinalWarning += () => log.Add("final");
            t.Sunset += () => log.Add("sunset");
            return log;
        }

        [Test]
        public void Timer_RaisesWarningsOnce_InOrder()
        {
            var t = new DayTimer(480f, 240f, 60f);
            var log = Record(t);
            for (int i = 0; i < 4900; i++) t.Tick(0.1f); // 490 s in small steps
            CollectionAssert.AreEqual(new[] { "mid", "final", "sunset" }, log);
            Assert.IsTrue(t.IsOver);
            Assert.AreEqual(0f, t.Remaining, 1e-4f);
            Assert.AreEqual(1f, t.Normalized, 1e-4f);
        }

        [Test]
        public void Timer_WarningTimes_MatchGdd()
        {
            var t = new DayTimer(480f, 240f, 60f);
            var log = Record(t);
            t.Tick(239.9f); Assert.IsEmpty(log);
            t.Tick(0.2f); CollectionAssert.AreEqual(new[] { "mid" }, log);
            t.Tick(179.8f); Assert.AreEqual(1, log.Count, "final warning must wait until 60 s are left");
            t.Tick(0.2f); CollectionAssert.AreEqual(new[] { "mid", "final" }, log);
            Assert.AreEqual(59.9f, t.Remaining, 1e-3f); // 480 - (239.9 + 0.2 + 179.8 + 0.2)
        }

        [Test]
        public void Timer_BigJump_FiresAllPassedEvents()
        {
            var t = new DayTimer(480f, 240f, 60f);
            var log = Record(t);
            t.Tick(1000f);
            CollectionAssert.AreEqual(new[] { "mid", "final", "sunset" }, log);
            t.Tick(10f);
            Assert.AreEqual(3, log.Count, "nothing fires after sunset");
        }

        [Test]
        public void Timer_IgnoresZeroAndNegativeTime()
        {
            var t = new DayTimer(480f, 240f, 60f);
            t.Tick(0f); t.Tick(-5f);
            Assert.AreEqual(0f, t.Elapsed);
        }

        [Test]
        public void GameSettings_Asset_HasGddValues()
        {
            var s = AssetDatabase.LoadAssetAtPath<GameSettings>(GameSystemsBuilder.SettingsPath);
            Assert.IsNotNull(s, "SO_GameSettings missing (run Phase 4 builder)");
            Assert.AreEqual(480f, s.dayLengthSeconds);
            Assert.AreEqual(240f, s.midDayWarningAt);
            Assert.AreEqual(60f, s.finalWarningSecondsLeft);
            Assert.AreEqual(3, s.maxWrongGuesses);
            Assert.AreEqual("8EC5FC", ColorUtility.ToHtmlStringRGB(s.morningColor));
            Assert.AreEqual("F6A56B", ColorUtility.ToHtmlStringRGB(s.eveningColor));
        }

        [Test]
        public void Sun_MovesFromMorningToSunset()
        {
            var s = ScriptableObject.CreateInstance<GameSettings>();
            var morning = DaySunLight.Evaluate(s, 0f);
            var evening = DaySunLight.Evaluate(s, 1f);
            Assert.AreEqual(s.sunElevationStart, morning.rotation.eulerAngles.x, 0.01f);
            Assert.AreEqual(s.sunElevationEnd, evening.rotation.eulerAngles.x, 0.01f);
            Assert.Greater(morning.color.b, morning.color.r, "morning light is bluish");
            Assert.Greater(evening.color.r, evening.color.b, "evening light is orange");
            Assert.Greater(morning.intensity, evening.intensity);
            Assert.Greater(morning.ambientIntensity, evening.ambientIntensity, "sky light dims toward sunset");
            Assert.AreEqual(evening.intensity, DaySunLight.Evaluate(s, 5f).intensity, 1e-5f, "t is clamped");
            // Sun goes from east to west: light points west in the morning, east at sunset.
            Assert.Less((morning.rotation * Vector3.forward).x, 0f);
            Assert.Greater((evening.rotation * Vector3.forward).x, 0f);
            Object.DestroyImmediate(s);
        }

        [Test]
        public void Neighborhood_HasWiredGameSystems()
        {
            var scene = SceneManager.GetSceneByPath(NeighborhoodBuilder.ScenePath);
            bool opened = !scene.isLoaded;
            if (opened) scene = EditorSceneManager.OpenScene(NeighborhoodBuilder.ScenePath, OpenSceneMode.Additive);
            try
            {
                GameManager game = null;
                foreach (var root in scene.GetRootGameObjects())
                    if (game == null) game = root.GetComponentInChildren<GameManager>(true);
                Assert.IsNotNull(game, "GameManager missing in Neighborhood");
                var so = new SerializedObject(game);
                Assert.IsNotNull(so.FindProperty("settings").objectReferenceValue, "GameManager.settings");
                Assert.IsNotNull(so.FindProperty("clock").objectReferenceValue, "GameManager.clock");
                var input = so.FindProperty("input").objectReferenceValue as PlayerInputReader;
                Assert.IsNotNull(input, "GameManager.input");
                Assert.AreEqual(scene, input.gameObject.scene, "input must be the player in this scene");
                var sun = new SerializedObject(game.GetComponent<DaySunLight>());
                Assert.IsNotNull(sun.FindProperty("sun").objectReferenceValue, "DaySunLight.sun");
                Assert.IsNotNull(new SerializedObject(game.GetComponent<DayClock>()).FindProperty("settings").objectReferenceValue, "DayClock.settings");
            }
            finally { if (opened) EditorSceneManager.CloseScene(scene, true); }
        }
    }
}
