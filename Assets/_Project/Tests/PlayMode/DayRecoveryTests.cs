// AI-assisted: written with Codex: tests for the restart, hints and recovery; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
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
    public sealed class DayRecoveryTests
    {
        sealed class FixedChoice : IStopSelector
        {
            readonly StopMarker marker;
            public FixedChoice(StopMarker marker)=>this.marker=marker;
            public StopMarker Choose(in StopChoiceContext context)=>marker;
        }

        [UnityTest]
        public IEnumerator RestartKeepsKnowledgeAndResetsTheDay()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var oldGame=GameManager.Current;
            var actor=Object.FindAnyObjectByType<Interactor>();
            Assert.IsTrue(actor.Items[0].Inspect(actor));
            actor.Book.Meet("Sir Aleric");
            actor.Book.AddWitness("Bram1","Grocer Bram","Behind the grocery","I saw Dave behind the grocery.",20);
            actor.Book.RecordTrack("Paw print",Vector3.zero,23);
            actor.Book.AddGuess("Park bench",24,false);
            for(int i=0;i<3;i++)oldGame.RegisterWrongGuess();
            Assert.AreEqual(GameState.Lost,oldGame.State);
            oldGame.RestartDay();
            float reloadUntil=Time.realtimeSinceStartup+8;
            while((!GameManager.Current || GameManager.Current==oldGame) && Time.realtimeSinceStartup<reloadUntil)yield return null;
            Assert.IsTrue(GameManager.Current && GameManager.Current!=oldGame);
            yield return null;
            var game=GameManager.Current;
            actor=Object.FindAnyObjectByType<Interactor>();
            Assert.AreEqual(GameState.Playing,game.State);
            Assert.AreEqual(0,game.WrongGuesses);
            Assert.Greater(game.Clock.Remaining,game.Settings.dayLengthSeconds-2);
            Assert.AreEqual(2,actor.Book.Day);
            Assert.AreEqual(1,actor.Book.Clues.Count);
            Assert.IsFalse(actor.Items[0].gameObject.activeSelf);
            Assert.AreEqual(1,actor.Book.Statements.Count);
            CollectionAssert.AreEquivalent(new[]{"Sir Aleric","Grocer Bram"},actor.Book.Profiles);
            Assert.IsNull(actor.Book.LastTrack);
            Assert.IsEmpty(actor.Book.Guesses);
            Assert.AreEqual(0,actor.Book.EvidenceToday);
            actor.Book.AddWitness("Bram1","Grocer Bram","Park bench","I saw Dave by the park bench.",12);
            Assert.AreEqual(2,actor.Book.Statements.Count);
            Assert.AreEqual(2,actor.Book.Statements[1].day);
            Assert.AreEqual(1,actor.Book.Statements[0].day);
            yield return SceneManager.LoadSceneAsync("Neighborhood");
            yield return null;
            Assert.AreEqual(1,Object.FindAnyObjectByType<Interactor>().Book.Day);
            Assert.IsEmpty(Object.FindAnyObjectByType<Interactor>().Book.Clues);
        }

        [UnityTest]
        public IEnumerator MiddayHintTriggersOnceWithoutNewEvidence()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var game=GameManager.Current;
            var hint=Object.FindAnyObjectByType<KaelenHints>();
            Assert.AreEqual(0,hint.Count);
            game.Clock.Advance(game.Settings.midDayWarningAt+1);
            Assert.AreEqual(1,hint.Count);
            StringAssert.Contains("photo",hint.Text);
            game.Clock.Advance(10);
            Assert.AreEqual(1,hint.Count);
            game.Clock.Advance(game.Clock.Remaining-game.Settings.finalWarningSecondsLeft+1);
            StringAssert.Contains("sun is almost down",hint.Text);
        }

        [UnityTest]
        public IEnumerator MissingPathFallsBackAndStuckDaveSleepsThenResumes()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var cat=Object.FindAnyObjectByType<DaveBrain>();
            var impossible=StopMarker.Active.Single(stop=>stop.Definition.mapNumber==2);
            impossible.transform.position=Vector3.one*500;
            var settings=Object.Instantiate(cat.Settings);
            settings.decideDuration=.05f;
            settings.stuckTimeout=1.2f;
            settings.recoverySleep=.28f;
            cat.Agent.Warp(new Vector3(-32,0,-23));
            cat.Configure(settings,new FixedChoice(impossible));
            float until=Time.time+2;
            while(!cat.OnFallbackRoute && Time.time<until)yield return null;
            StringAssert.Contains("fixed route",cat.LastRecovery);
            Assert.AreEqual(DaveState.Walk,cat.State);
            Assert.IsNotNull(cat.TargetStop);
            Assert.AreNotSame(impossible,cat.TargetStop);
            cat.Agent.isStopped=true;
            until=Time.time+2;
            while(cat.State!=DaveState.RecoverySleep && Time.time<until)yield return null;
            Assert.AreEqual(DaveState.RecoverySleep,cat.State);
            Assert.AreEqual("Z z z",cat.GetComponent<DaveTrail>().Signal);
            until=Time.time+2;
            while(cat.State!=DaveState.Walk && Time.time<until)yield return null;
            Assert.AreEqual(DaveState.Walk,cat.State);
            Assert.IsFalse(cat.Agent.isStopped);
            Object.Destroy(settings);
        }
    }
}
