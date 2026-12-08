// AI-assisted: written with Claude (Opus 5.5), reviewed by the team. See Docs/prompt_log.md.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using WhereIsDave.AI;
using WhereIsDave.Core;
using WhereIsDave.EditorTools;

namespace WhereIsDave.Tests
{
    /// <summary>Phase 2: stop data matches GDD 5.1, the Neighborhood has 5 stops, and Dave's NavMesh connects them all.</summary>
    public class NeighborhoodTests
    {
        Scene _scene;
        bool _openedByTest;

        [SetUp]
        public void SetUp()
        {
            _scene = SceneManager.GetSceneByPath(NeighborhoodBuilder.ScenePath);
            _openedByTest = !_scene.isLoaded;
            if (_openedByTest) _scene = EditorSceneManager.OpenScene(NeighborhoodBuilder.ScenePath, OpenSceneMode.Additive);
        }

        [TearDown]
        public void TearDown()
        {
            if (_openedByTest) EditorSceneManager.CloseScene(_scene, true);
        }

        static StopDefinition[] LoadStops() =>
            AssetDatabase.FindAssets("t:StopDefinition", new[] { NeighborhoodBuilder.StopFolder })
                .Select(g => AssetDatabase.LoadAssetAtPath<StopDefinition>(AssetDatabase.GUIDToAssetPath(g)))
                .ToArray();

        List<T> InScene<T>() where T : Component =>
            _scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToList();

        [TestCase("grocery", 0.8f, 0f, 0.2f, 0f, DaveActivity.Eat, "bram")]
        [TestCase("wren_garden", 0f, 0f, 0.5f, 0.7f, DaveActivity.Play, "wren")]
        [TestCase("park_bench", 0f, 0.6f, 0f, 0.2f, DaveActivity.Sleep, "isolde")]
        [TestCase("isolde_balcony", 0.6f, 0f, 0f, 0.4f, DaveActivity.Eat, "isolde")]
        [TestCase("greenhouse", 0f, 0.9f, 0f, 0.5f, DaveActivity.Sleep, "aleric")]
        public void StopAsset_MatchesGddTable(string id, float hunger, float sleep, float curiosity, float social, DaveActivity activity, string knownBy)
        {
            var stop = LoadStops().SingleOrDefault(s => s.stopId == id);
            Assert.IsNotNull(stop, $"SO_Stop with id {id} missing");
            Assert.AreEqual(hunger, stop.needWeights.hunger, 1e-4f);
            Assert.AreEqual(sleep, stop.needWeights.sleep, 1e-4f);
            Assert.AreEqual(curiosity, stop.needWeights.curiosity, 1e-4f);
            Assert.AreEqual(social, stop.needWeights.sociability, 1e-4f);
            Assert.AreEqual(activity, stop.activity);
            CollectionAssert.Contains(stop.knownByNeighborIds, knownBy);
        }

        [Test]
        public void Neighborhood_HasFiveStopMarkers_InsideTheMap()
        {
            var markers = InScene<StopMarker>();
            Assert.AreEqual(5, markers.Count);
            Assert.IsTrue(markers.All(m => m.Definition != null), "every marker needs a StopDefinition");
            Assert.AreEqual(5, markers.Select(m => m.Definition).Distinct().Count(), "each stop asset used once");
            CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4, 5 }, markers.Select(m => m.Definition.mapNumber));
            foreach (var m in markers)
                Assert.IsTrue(Mathf.Abs(m.Position.x) < 40f && Mathf.Abs(m.Position.z) < 40f, $"{m.name} outside 80 x 80 m");
        }

        [Test]
        public void Neighborhood_HasAnchorsAndPlayerRig()
        {
            var anchors = InScene<LevelAnchor>().Select(a => a.Type).ToList();
            CollectionAssert.Contains(anchors, LevelAnchorType.PlayerStart);
            CollectionAssert.Contains(anchors, LevelAnchorType.KaelenDoor);
            CollectionAssert.Contains(anchors, LevelAnchorType.GardenGate);
            Assert.IsTrue(_scene.GetRootGameObjects().Any(r => r.name == "Player"), "Player missing");
            Assert.IsTrue(_scene.GetRootGameObjects().Any(r => r.name == "PlayerFollowCamera"), "PlayerFollowCamera missing");
        }

        [Test]
        public void DaveAgentType_IsCatSized()
        {
            int id = NeighborhoodBuilder.FindDaveAgentTypeId();
            Assert.AreNotEqual(-1, id, "NavMesh agent type 'Dave' missing");
            var s = NavMesh.GetSettingsByID(id);
            Assert.LessOrEqual(s.agentRadius, 0.3f);
            Assert.LessOrEqual(s.agentHeight, 0.6f);
        }

        [Test]
        public void DaveNavMesh_ConnectsKaelenDoorAndAllStops()
        {
            int id = NeighborhoodBuilder.FindDaveAgentTypeId();
            var filter = new NavMeshQueryFilter { agentTypeID = id, areaMask = NavMesh.AllAreas };

            var points = InScene<StopMarker>().Select(m => (m.name, m.Position)).ToList();
            var door = InScene<LevelAnchor>().First(a => a.Type == LevelAnchorType.KaelenDoor);
            points.Add((door.name, door.transform.position));

            foreach (var (name, pos) in points)
                Assert.IsTrue(NavMesh.SamplePosition(pos, out _, 1f, filter), $"{name} is not on Dave's NavMesh");

            for (int i = 0; i < points.Count; i++)
            for (int j = i + 1; j < points.Count; j++)
            {
                NavMesh.SamplePosition(points[i].Position, out var a, 1f, filter);
                NavMesh.SamplePosition(points[j].Position, out var b, 1f, filter);
                var path = new NavMeshPath();
                Assert.IsTrue(NavMesh.CalculatePath(a.position, b.position, filter, path), $"no path {points[i].name} -> {points[j].name}");
                Assert.AreEqual(NavMeshPathStatus.PathComplete, path.status, $"{points[i].name} -> {points[j].name}");
            }
        }
    }
}
