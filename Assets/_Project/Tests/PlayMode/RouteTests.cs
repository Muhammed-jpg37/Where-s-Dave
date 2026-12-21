// AI-assisted: written with Codex: tests for Dave's routes and visibility. See Docs/prompt_log.md.
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.AI;

namespace WhereIsDave.Tests
{
    public class RouteTests
    {
        DaveBrain dave;
        [UnitySetUp]
        public IEnumerator Begin()
        {
            yield return SceneManager.LoadSceneAsync("Neighborhood");
            yield return null;
            dave=Object.FindAnyObjectByType<DaveBrain>();
        }

        [UnityTest]
        public IEnumerator StreetExposure()
        {
            var agent=dave.Agent;
            var filter=new NavMeshQueryFilter {agentTypeID=agent.agentTypeID,areaMask=agent.areaMask};
            for(int i=0;i<32;i++) filter.SetAreaCost(i,agent.GetAreaCost(i));
            Assert.Greater(filter.GetAreaCost(NavMesh.GetAreaFromName("Street")),filter.GetAreaCost(0));
            var stops=StopMarker.Active;
            int paths=0;
            float length=0,seen=0;
            var visible=new float[5];
            foreach(var a in stops)
            foreach(var b in stops)
            {
                if(a==b) continue;
                var path=new NavMeshPath();
                Assert.IsTrue(NavMesh.CalculatePath(a.Position,b.Position,filter,path));
                Assert.AreEqual(NavMeshPathStatus.PathComplete,path.status);
                paths++;
                var points=path.corners;
                for(int i=1;i<points.Length;i++)
                {
                    float size=Vector3.Distance(points[i-1],points[i]);
                    int samples=Mathf.CeilToInt(size/.5f);
                    for(int j=0;j<samples;j++)
                    {
                        var p=Vector3.Lerp(points[i-1],points[i],(j+.5f)/samples)+Vector3.up*.3f;
                        float weight=size/samples;
                        length+=weight;
                        bool Clear(float x)=>!Physics.Linecast(new Vector3(x,1.6f,0),p,~0,QueryTriggerInteraction.Ignore);
                        if(Clear(p.x)) seen+=weight;
                        for(int k=0;k<5;k++) if(Clear(-30+15*k)) visible[k]+=weight;
                    }
                }
            }
            Assert.AreEqual(20,paths);
            Debug.Log($"Street exposure: nearest {seen/length:P2}, worst fixed {Mathf.Max(visible)/length:P2}");
            Assert.Less(seen/length,.3f);
            Assert.Less(Mathf.Max(visible)/length,.3f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator ReproducibleRoutes()
        {
            string Run(int seed)
            {
                var rng=new System.Random(seed);
                var u=new DaveUtility(dave.Settings,rng);
                var c=new StopChoiceContext { Stops=StopMarker.Active, Random=rng, DavePosition=dave.transform.position };
                string result="";
                for(int i=0;i<8;i++)
                {
                    var next=u.Choose(c);
                    Assert.AreNotSame(c.CurrentStop,next);
                    if(!u.UsedFallback)
                        foreach(var value in u.Scores.Values) Assert.GreaterOrEqual(u.Scores[next],value);
                    result+=next.Definition.mapNumber;
                    u.Tick(Vector3.Distance(c.DavePosition,next.Position)/dave.Settings.walkSpeed,null);
                    u.Tick(30,next.Definition.activity);
                    c.CurrentStop=next;
                    c.DavePosition=next.Position;
                }
                return result;
            }
            var routes=new HashSet<string>();
            for(int seed=1;seed<=3;seed++)
            {
                var first=Run(seed);
                Assert.AreEqual(first,Run(seed));
                routes.Add(first);
            }
            Assert.AreEqual(3,routes.Count);
            yield return null;
        }

        [UnityTest]
        public IEnumerator TracksAndActivity()
        {
            var config=Object.Instantiate(dave.Settings);
            try
            {
                Assert.AreEqual(90,config.oldTrackSeconds);
                config.oldTrackSeconds=.1f;
                config.decideDuration=.1f;
                // The starting grocery stop is only 1 m away, shorter than the 4 m trail interval.
                config.activityDurationMin=config.activityDurationMax=.8f;
                config.walkSpeed=13;
                config.acceleration=50;
                config.randomSeed=41;
                dave.Configure(config);
                var trail=dave.GetComponent<DaveTrail>();
                for(float until=Time.time+18;Time.time<until && (dave.State!=DaveState.Activity || trail.Count==0);) yield return null;
                Assert.IsNotEmpty(trail.Signal);
                Assert.Greater(trail.Count,0);
                yield return new WaitForSeconds(.2f);
                var track=Object.FindAnyObjectByType<DaveTrack>();
                Assert.IsTrue(track.Old);
                var actor=Object.FindAnyObjectByType<Investigation.Interactor>();
                Assert.IsTrue(track.Inspect(actor));
                Assert.IsFalse(track.Inspect(actor));
                Assert.IsTrue(actor.Book.LastTrack.HasValue);
                Assert.AreEqual(0,actor.Book.Clues.Count);
            }
            finally {Object.Destroy(config);}
        }
    }
}
