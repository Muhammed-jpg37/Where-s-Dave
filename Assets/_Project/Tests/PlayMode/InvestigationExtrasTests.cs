// AI-assisted: written with Claude (Opus 5.5): tests for clue answers, Dave's poses and being watched. See Docs/prompt_log.md.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.AI;
using WhereIsDave.Core;
using WhereIsDave.Investigation;

namespace WhereIsDave.Tests
{
    public sealed class InvestigationExtrasTests
    {
        static StopMarker Stop(int number)=>StopMarker.Active.First(s=>s.Definition.mapNumber==number);

        [UnityTest] public IEnumerator TheChosenClueDecidesWhatTheNeighborTells()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var actor=Object.FindAnyObjectByType<Interactor>();
            var talk=actor.GetComponent<WitnessTalk>();
            talk.SetOffline(true);
            var bram=Object.FindObjectsByType<NpcWitness>(FindObjectsSortMode.None).First(w=>w.Memory.Who==Neighbor.Bram);
            foreach(var item in actor.Items.Where(i=>i.Definition.id is "03" or "08"))
                actor.Book.Record(item.Definition,1,item.transform.position,"x");
            var bone=actor.Book.Clues.First(c=>c.clue.id=="03").clue;
            var pot=actor.Book.Clues.First(c=>c.clue.id=="08").clue;
            bram.Memory.Entries.Clear();
            talk.Open(bram);
            Assert.IsEmpty(actor.Book.Statements);
            talk.Ask(true,null,pot);
            StringAssert.Contains("tells me nothing",talk.Answer);
            Assert.IsEmpty(actor.Book.Statements,"A clue that does not concern him unlocks nothing.");
            talk.Ask(true,null,bone);
            StringAssert.Contains("mackerel",talk.Answer);
            Assert.AreEqual("Behind the grocery",actor.Book.Statements.Single().stop);
            talk.Ask(true,null,bone);
            Assert.AreEqual(1,actor.Book.Statements.Count,"The same habit is noted once.");
            talk.Close();
        }

        [UnityTest] public IEnumerator DaveLiesDownToSleepBowsToEatAndPurrs()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            yield return null;
            var cat=Object.FindAnyObjectByType<DaveBrain>();
            var pose=cat.GetComponent<DaveVisualAnimation>();
            var head=cat.GetComponentsInChildren<Transform>().First(t=>t.name=="Bone.003_end");
            var purr=ParkAudio.Current.transform.Find("Dave purring").GetComponent<AudioSource>();
            Assert.Greater(ParkAudio.Current.Variants(AudioCue.GrassStep),1);
            Assert.Greater(ParkAudio.Current.Variants(AudioCue.Meow),1);
            float HeadHeight()=>head.position.y-cat.transform.position.y;

            Assert.IsTrue(cat.BeginAt(Stop(2)));
            yield return new WaitForSeconds(1.2f);
            float standing=HeadHeight();
            Assert.AreEqual(0,pose.SleepPose+pose.EatPose);

            Assert.IsTrue(cat.BeginAt(Stop(3)));
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual(1,pose.SleepPose);
            Assert.Less(HeadHeight(),standing-.1f);
            Assert.IsTrue(purr.isPlaying);

            Assert.IsTrue(cat.BeginAt(Stop(1)));
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual(1,pose.EatPose);
            Assert.AreEqual(0,pose.SleepPose);
            Assert.Less(HeadHeight(),standing-.1f);
        }

        [UnityTest] public IEnumerator AFullDaveLeavesWhenHeIsWatchedButAHeldOneStays()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            yield return null;
            var cat=Object.FindAnyObjectByType<DaveBrain>();
            var director=cat.GetComponent<DaveDirector>();
            var actor=Object.FindAnyObjectByType<Interactor>();
            var loop=actor.GetComponent<RecoveryLoop>();
            var data=Object.Instantiate(cat.Settings);
            data.initialHunger=data.hungerGrowthPerSecond=Vector2.zero;
            data.activityDurationMin=data.activityDurationMax=60;
            cat.Configure(data);
            var motor=actor.GetComponent<CharacterController>();
            motor.enabled=false;
            actor.transform.position=Stop(3).Position+new Vector3(-5,.05f,0);
            motor.enabled=true;
            Physics.SyncTransforms();
            Assert.IsTrue(cat.BeginAt(Stop(3)));
            cat.StayLonger(20);
            Assert.IsTrue(loop.Senses.Clear(actor.transform.position+Vector3.up,cat.transform.position+Vector3.up*.4f),"The bench must be in view here.");
            Time.timeScale=4;
            yield return new WaitForSeconds(8);
            Assert.AreEqual(0,director.SlippedAway,"A correct guess keeps him there.");
            yield return new WaitForSeconds(20);
            Time.timeScale=1;
            Assert.GreaterOrEqual(director.SlippedAway,1);
            Object.Destroy(data);
        }
    }
}
