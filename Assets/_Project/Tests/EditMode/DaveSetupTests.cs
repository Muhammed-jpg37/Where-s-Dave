// AI-assisted: written with Claude (Opus 5.5), reviewed by the team. See Docs/prompt_log.md.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using WhereIsDave.AI;
using WhereIsDave.EditorTools;

namespace WhereIsDave.Tests
{
    /// <summary>Phase 3: Dave data, prefab wiring and the placeholder stop selector.</summary>
    public class DaveSetupTests
    {
        readonly List<GameObject> _spawned = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _spawned) Object.DestroyImmediate(go);
            _spawned.Clear();
        }

        StopMarker MakeStop(string name)
        {
            var go = new GameObject(name);
            _spawned.Add(go);
            var marker = go.AddComponent<StopMarker>();
            var def = ScriptableObject.CreateInstance<StopDefinition>();
            def.stopId = name;
            marker.SetDefinition(def);
            return marker;
        }

        [Test]
        public void DaveSettings_HasGddValues()
        {
            var s = AssetDatabase.LoadAssetAtPath<DaveSettings>(DaveBuilder.SettingsPath);
            Assert.IsNotNull(s, "SO_DaveSettings missing");
            Assert.AreEqual(2f, s.decideDuration, 1e-4f);
            Assert.AreEqual(20f, s.activityDurationMin, 1e-4f);
            Assert.AreEqual(40f, s.activityDurationMax, 1e-4f);
            Assert.AreEqual(4f, s.hideTriggerDistance, 1e-4f);
            Assert.AreEqual(15f, s.hideDuration, 1e-4f);
            Assert.AreEqual(0.5f, s.bowlHungerThreshold, 1e-4f);
            Assert.AreEqual(6f, s.bowlRange, 1e-4f);
            Assert.AreEqual(60f, s.stuckTimeout, 1e-4f);
            Assert.AreEqual(0, s.randomSeed, "the shipped asset must give a new route every run");
        }

        [Test]
        public void DavePrefab_UsesDaveAgentType_AndHasSettings()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(DaveBuilder.PrefabPath);
            Assert.IsNotNull(prefab, "PF_Dave missing");
            var agent = prefab.GetComponent<NavMeshAgent>();
            Assert.IsNotNull(agent);
            Assert.AreEqual(NeighborhoodBuilder.FindDaveAgentTypeId(), agent.agentTypeID);
            Assert.IsNotNull(prefab.GetComponent<DaveBrain>().Settings, "DaveBrain has no settings asset");
            Assert.IsNotNull(prefab.GetComponent<DaveDebugOverlay>());
        }

        [Test]
        public void RandomSelector_NeverPicksCurrentStop_AndCoversAllOthers()
        {
            var stops = new List<StopMarker> { MakeStop("a"), MakeStop("b"), MakeStop("c"), MakeStop("d"), MakeStop("e") };
            var selector = new RandomStopSelector();
            var rng = new System.Random(1);
            var seen = new HashSet<StopMarker>();
            for (int i = 0; i < 200; i++)
            {
                var pick = selector.Choose(new StopChoiceContext { Stops = stops, CurrentStop = stops[2], Random = rng });
                Assert.AreNotSame(stops[2], pick);
                seen.Add(pick);
            }
            Assert.AreEqual(4, seen.Count, "all other stops should be picked at some point");
        }

        [Test]
        public void RandomSelector_ReturnsNull_WhenNothingToChoose()
        {
            var only = MakeStop("only");
            var selector = new RandomStopSelector();
            Assert.IsNull(selector.Choose(new StopChoiceContext { Stops = new List<StopMarker> { only }, CurrentStop = only, Random = new System.Random(1) }));
            Assert.IsNull(selector.Choose(new StopChoiceContext { Stops = new List<StopMarker>(), Random = new System.Random(1) }));
        }

        [Test]
        public void RandomSelector_SameSeed_SameRoute()
        {
            var stops = new List<StopMarker> { MakeStop("a"), MakeStop("b"), MakeStop("c"), MakeStop("d"), MakeStop("e") };
            List<StopMarker> Route(int seed)
            {
                var sel = new RandomStopSelector(); var rng = new System.Random(seed); StopMarker cur = null; var route = new List<StopMarker>();
                for (int i = 0; i < 8; i++) { cur = sel.Choose(new StopChoiceContext { Stops = stops, CurrentStop = cur, Random = rng }); route.Add(cur); }
                return route;
            }
            CollectionAssert.AreEqual(Route(7), Route(7));
        }
    }
}
