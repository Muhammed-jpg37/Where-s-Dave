// AI-assisted: written with Claude (Opus 5.5): tests for Dave's states in the scene. See Docs/prompt_log.md.
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.AI;
using WhereIsDave.Core;

namespace WhereIsDave.Tests
{
    /// <summary>
    /// Phase 3: in the Neighborhood, Dave runs Decide → Walk → Activity → Decide on the NavMesh and
    /// reaches the stops he picks. Uses a short-timing settings instance so the test runs in seconds.
    /// </summary>
    public class DaveBrainTests
    {
        DaveSettings _fast;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return SceneManager.LoadSceneAsync(ProjectInfo.SceneNeighborhood, LoadSceneMode.Single);
            yield return null;
            _fast = ScriptableObject.CreateInstance<DaveSettings>();
            _fast.decideDuration = 0.1f;
            _fast.activityDurationMin = 0.2f;
            _fast.activityDurationMax = 0.3f;
            _fast.walkSpeed = 14f;
            _fast.acceleration = 60f;
            _fast.angularSpeed = 2000f;
            _fast.randomSeed = 12345;
        }

        [TearDown]
        public void TearDown() => Object.Destroy(_fast);

        [UnityTest]
        public IEnumerator Dave_CyclesStates_AndReachesStops()
        {
            var dave = Object.FindAnyObjectByType<DaveBrain>();
            Assert.IsNotNull(dave, "Dave missing in Neighborhood");
            Assert.AreEqual(5, StopMarker.Active.Count, "5 stops should be registered");

            var transitions = new List<(DaveState from, DaveState to)>();
            var arrivals = new List<StopMarker>();
            var arrivalErrors = new List<float>();
            dave.StateChanged += (a, b) => transitions.Add((a, b));
            dave.ArrivedAtStop += s => { arrivals.Add(s); arrivalErrors.Add(Vector3.Distance(Flat(dave.transform.position), Flat(s.Position))); };
            dave.Configure(_fast);

            float timeout = 40f;
            while (arrivals.Count < 3 && timeout > 0f) { timeout -= Time.deltaTime; yield return null; }

            Debug.Log($"[DAVE_TEST] arrivals: {string.Join(" -> ", arrivals.ConvertAll(a => a.Definition.stopId))}");
            Assert.GreaterOrEqual(arrivals.Count, 3, "Dave should reach 3 stops within the timeout");
            CollectionAssert.Contains(transitions, (DaveState.Decide, DaveState.Walk));
            CollectionAssert.Contains(transitions, (DaveState.Walk, DaveState.Activity));
            CollectionAssert.Contains(transitions, (DaveState.Activity, DaveState.Decide));
            for (int i = 1; i < arrivals.Count; i++) Assert.AreNotSame(arrivals[i - 1], arrivals[i], "Dave should not pick the stop he is at");
            foreach (var err in arrivalErrors) Assert.LessOrEqual(err, _fast.arrivalDistance + 0.3f, "arrived too far from the stop");
        }

        [UnityTest]
        public IEnumerator Dave_Hide_WaitsThenDecides()
        {
            var dave = Object.FindAnyObjectByType<DaveBrain>();
            _fast.hideDuration = 0.3f;
            dave.Configure(_fast);
            yield return null;
            dave.StartHide();
            Assert.AreEqual(DaveState.Hide, dave.State);
            yield return new WaitForSeconds(0.5f);
            Assert.AreNotEqual(DaveState.Hide, dave.State, "Dave should leave Hide after hideDuration");
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
