// AI-assisted: written with Codex: test for feeding Dave and bringing him home; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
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
    public sealed class RecoveryFlowTests
    {
        [UnityTest]
        public IEnumerator ThreeNearbyWrongGuessesLoseTheDay()
        {
            yield return SceneManager.LoadSceneAsync("Neighborhood");
            yield return null;
            var actor=Object.FindAnyObjectByType<Interactor>();
            var loop=actor.GetComponent<RecoveryLoop>();
            var stop=StopMarker.Active.Single(s=>s.Definition.mapNumber==2);
            Assert.IsFalse(loop.Guess(stop,actor.Book,actor.Elapsed));
            Move(actor.transform,stop.Position);
            for(int i=0;i<3;i++) Assert.IsTrue(loop.Guess(stop,actor.Book,actor.Elapsed));
            Assert.AreEqual(3,actor.Book.Guesses.Count);
            Assert.AreEqual(GameState.Lost,GameManager.Current.State);
            Assert.IsFalse(loop.PlaceBowl());
        }

        [UnityTest]
        public IEnumerator HungryDaveReachesBowlAndFollowsToKaelen()
        {
            yield return SceneManager.LoadSceneAsync("Neighborhood");
            yield return null;
            var actor=Object.FindAnyObjectByType<Interactor>();
            var loop=actor.GetComponent<RecoveryLoop>();
            var cat=Object.FindAnyObjectByType<DaveBrain>();
            var settings=Object.Instantiate(cat.Settings);
            settings.decideDuration=100;
            settings.initialNeeds=Vector2.one; settings.initialHunger=Vector2.one;
            cat.Configure(settings);
            var home=LevelAnchor.Find(LevelAnchorType.KaelenDoor).transform.position;
            Move(actor.transform,home+Vector3.forward*2.8f);
            actor.transform.rotation=Quaternion.LookRotation(Vector3.forward);
            var agent=cat.GetComponent<NavMeshAgent>();
            var filter=new NavMeshQueryFilter{agentTypeID=agent.agentTypeID,areaMask=agent.areaMask};
            Assert.IsTrue(NavMesh.SamplePosition(home+Vector3.forward*5, out var hit,2,filter));
            Assert.IsTrue(agent.Warp(hit.position));
            Assert.IsTrue(loop.PlaceBowl());
            Assert.AreEqual(DaveState.GoToBowl,cat.State,loop.Notice);
            float until=Time.time+7;
            while(!cat.AtBowl && Time.time<until)yield return null;
            Assert.IsTrue(cat.AtBowl);
            Assert.IsTrue(loop.Invite());
            Assert.AreEqual(DaveState.Follow,cat.State);
            Move(actor.transform,home+Vector3.forward*.4f);
            until=Time.time+8;
            while(GameManager.Current.State==GameState.Playing && Time.time<until)yield return null;
            Assert.AreEqual(GameState.Won,GameManager.Current.State);
            Object.Destroy(settings);
        }

        static void Move(Transform actor,Vector3 position)
        {
            var motor=actor.GetComponent<CharacterController>();
            motor.enabled=false;
            actor.position=position+Vector3.up*.1f;
            motor.enabled=true;
            Physics.SyncTransforms();
        }
    }
}
