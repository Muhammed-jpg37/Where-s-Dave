// AI-assisted: written with Codex: tests for the park map; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.AI;
using WhereIsDave.Core;
using WhereIsDave.Investigation;

namespace WhereIsDave.Tests
{
    public sealed class ParkPrototypeTests
    {
        [UnityTest]
        public IEnumerator ParkHasRoutesEvidenceAndWorkingCatPassage()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var cat=Object.FindAnyObjectByType<DaveBrain>();
            var agent=cat.GetComponent<NavMeshAgent>();
            var director=cat.GetComponent<DaveDirector>();
            var actor=Object.FindAnyObjectByType<Interactor>();
            Assert.AreEqual(12,actor.Items.Length);
            var witnesses=Object.FindObjectsByType<NpcWitness>(FindObjectsSortMode.None);
            Assert.AreEqual(5,witnesses.Length,"Four witnesses and Kaelen at her door.");
            Assert.IsNotNull(GameObject.Find("Kaelen").GetComponentInChildren<Animator>(),"Kaelen needs her own model.");
            var first=cat.CurrentStop;
            Assert.IsNotNull(first,"Dave starts the day at a stop.");
            Assert.GreaterOrEqual(Vector3.Distance(first.Position,actor.transform.position),44f,"Dave must not start next to the player.");
            Assert.IsTrue(cat.BeginAt(StopMarker.Active.Single(s=>s.Definition.mapNumber==1)));
            yield return null;
            Assert.Greater(witnesses.Single(w=>w.Memory.Who==Neighbor.Bram).Memory.Entries.Count,0,
                "The grocery stop decal must not block Bram's view at the start of the day.");
            Assert.AreEqual(5,StopMarker.Active.Count);
            Assert.IsNotNull(LevelAnchor.Find(LevelAnchorType.KaelenDoor));
            var path=new NavMeshPath();
            var filter=new NavMeshQueryFilter{agentTypeID=agent.agentTypeID,areaMask=agent.areaMask};
            foreach(var start in StopMarker.Active)
            foreach(var end in StopMarker.Active)
            {
                if(start==end)continue;
                Assert.IsTrue(NavMesh.CalculatePath(start.Position,end.Position,filter,path));
                Assert.AreEqual(NavMeshPathStatus.PathComplete,path.status,$"{start.name} to {end.name}");
            }

            var portal=ParkLayout.ShortcutCenters[0];
            var entry=portal+Vector3.back*1.5f;
            var exit=portal+Vector3.forward*1.5f;
            float until=Time.time+5;
            while(cat.State==DaveState.Decide && Time.time<until)yield return null;
            Assert.IsTrue(agent.Warp(entry));
            Assert.IsTrue(cat.StartShortcut(entry,exit));
            until=Time.time+10;
            while(director.Traversals==0 && Time.time<until)yield return null;
            Assert.Greater(director.Traversals,0);
            Assert.GreaterOrEqual(cat.GetComponent<DaveTrail>().Count,2);
        }

        [UnityTest]
        public IEnumerator BowlsAreLimitedEarnedByEvidenceAndKeepWorking()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var cat=Object.FindAnyObjectByType<DaveBrain>();
            var actor=Object.FindAnyObjectByType<Interactor>();
            var loop=actor.GetComponent<RecoveryLoop>();
            Assert.AreEqual(3,loop.BowlsLeft);
            actor.Book.AddWitness("t1","Bram","Park bench","I saw Dave.",1);
            Assert.AreEqual(4,loop.BowlsLeft);
            actor.Book.AddWitness("t1","Bram","Park bench","I saw Dave.",1);
            Assert.AreEqual(4,loop.BowlsLeft,"The same statement earns only once.");

            var settings=Object.Instantiate(cat.Settings);
            settings.initialNeeds=new Vector2(.28f,.28f); settings.initialHunger=new Vector2(.28f,.28f);
            settings.hungerGrowthPerSecond=new Vector2(.02f,.02f);
            settings.decideDuration=100;
            cat.Configure(settings);
            Move(actor.transform,ParkLayout.Home+Vector3.back*2.8f);
            actor.transform.rotation=Quaternion.LookRotation(Vector3.back);
            var filter=new NavMeshQueryFilter{agentTypeID=cat.Agent.agentTypeID,areaMask=cat.Agent.areaMask};
            Assert.IsTrue(NavMesh.SamplePosition(ParkLayout.Home+Vector3.back*5,out var hit,1,filter));
            Assert.IsTrue(cat.Agent.Warp(hit.position));
            Assert.IsTrue(loop.PlaceBowl());
            Assert.AreEqual(3,loop.BowlsLeft);
            Assert.AreNotEqual(DaveState.GoToBowl,cat.State,"Dave is not hungry yet.");
            float until=Time.time+10;
            while(!cat.AtBowl && Time.time<until)yield return null;
            Assert.IsTrue(cat.AtBowl,"The bowl must still work when Dave gets hungry later.");
            Object.Destroy(settings);
        }

        [UnityTest]
        public IEnumerator ParkCanDeliverDaveToKaelen()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var cat=Object.FindAnyObjectByType<DaveBrain>();
            var actor=Object.FindAnyObjectByType<Interactor>();
            var recovery=actor.GetComponent<RecoveryLoop>();
            var settings=Object.Instantiate(cat.Settings);
            settings.initialNeeds=Vector2.one; settings.initialHunger=Vector2.one;
            settings.decideDuration=100;
            cat.Configure(settings);
            var home=ParkLayout.Home;
            Move(actor.transform,home+Vector3.back*2.8f);
            actor.transform.rotation=Quaternion.LookRotation(Vector3.back);
            var agent=cat.GetComponent<NavMeshAgent>();
            var filter=new NavMeshQueryFilter{agentTypeID=agent.agentTypeID,areaMask=agent.areaMask};
            Assert.IsTrue(NavMesh.SamplePosition(home+Vector3.back*5,out var hit,1,filter));
            Assert.IsTrue(agent.Warp(hit.position));
            Assert.IsTrue(recovery.PlaceBowl());
            Assert.AreEqual(DaveState.GoToBowl,cat.State,recovery.Notice);
            float until=Time.time+7;
            while(!cat.AtBowl && Time.time<until)yield return null;
            Assert.IsTrue(cat.AtBowl);
            Assert.IsTrue(recovery.Invite());
            Move(actor.transform,home+Vector3.back*.4f);
            until=Time.time+8;
            while(GameManager.Current.State==GameState.Playing && Time.time<until)yield return null;
            Assert.AreEqual(GameState.Won,GameManager.Current.State);
            Object.Destroy(settings);
        }

        static void Move(Transform player,Vector3 point)
        {
            var motor=player.GetComponent<CharacterController>();
            motor.enabled=false;
            player.position=point+Vector3.up*.12f;
            motor.enabled=true;
            Physics.SyncTransforms();
        }
    }
}
