// AI-assisted: written with Codex: test of a whole day with sound; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.Core;
using WhereIsDave.Investigation;
using WhereIsDave.UI;
using Object=UnityEngine.Object;

namespace WhereIsDave.Tests
{
    public sealed class ParkDayAudioTests
    {
        [UnityTest]
        public IEnumerator ParkDayRunsFromTitleThroughEveryMusicPhaseToSunset()
        {
            yield return SceneManager.LoadSceneAsync(ProjectInfo.SceneMainMenu);
            yield return null;
            var title=Object.FindAnyObjectByType<GameMenus>();
            title.StartSearch();
            var deadline=Time.realtimeSinceStartup+12;
            while(SceneManager.GetActiveScene().name!=ParkLayout.SceneName && Time.realtimeSinceStartup<deadline)
                yield return null;
            Assert.AreEqual(ParkLayout.SceneName,SceneManager.GetActiveScene().name);
            yield return null;
            var game=GameManager.Current;
            var actor=Object.FindAnyObjectByType<Interactor>();
            var audio=ParkAudio.Current;
            Assert.IsNotNull(audio);
            foreach(AudioCue cue in Enum.GetValues(typeof(AudioCue)))
                Assert.IsTrue(audio.HasClip(cue),cue.ToString());
            Assert.AreEqual(AudioCue.Morning,audio.Music);
            Assert.AreEqual(1f,audio.transform.Find("Dave sounds").GetComponent<AudioSource>().spatialBlend);
            Assert.IsTrue(audio.transform.Find("Park ambience").GetComponent<AudioSource>().loop);

            Time.timeScale=12;
            bool evening=false,finalMinute=false;
            int finalWarnings=0;
            game.FinalWarning+=()=>finalWarnings++;
            try
            {
                var motor=actor.GetComponent<CharacterController>();
                yield return Walk(motor,new Vector3(-49.3f,0,-6.5f));
                yield return Walk(motor,ParkLayout.Clues[0]+new Vector3(.4f,0,-.8f));
                Physics.SyncTransforms();
                Assert.IsTrue(actor.TryInspect(),"Could not walk to Kaelen's photo and inspect it.");
                Assert.AreEqual(1,actor.Book.Clues.Count);
                actor.SendMessage("ToggleBook");
                actor.SendMessage("ToggleBook");
                var bowl=actor.GetComponent<RecoveryLoop>();
                Assert.IsTrue(bowl.PlaceBowl());

                deadline=Time.realtimeSinceStartup+155;
                while(game.State==GameState.Playing && Time.realtimeSinceStartup<deadline)
                {
                    evening|=audio.Music==AudioCue.Evening;
                    finalMinute|=audio.Music==AudioCue.FinalMinute;
                    yield return null;
                }
                Assert.AreEqual(LoseReason.Sunset,game.LoseReason);
                Assert.AreEqual(GameState.Lost,game.State);
                Assert.IsTrue(evening);
                Assert.IsTrue(finalMinute);
                Assert.AreEqual(1,finalWarnings);
                Assert.AreEqual(0f,game.Clock.Remaining);
            }
            finally
            {
                Time.timeScale=1f;
            }

            var old=game;
            game.RestartDay();
            deadline=Time.realtimeSinceStartup+12;
            while((!GameManager.Current || GameManager.Current==old) && Time.realtimeSinceStartup<deadline)
                yield return null;
            yield return null;
            Assert.AreNotSame(old,GameManager.Current);
            Assert.AreEqual(GameState.Playing,GameManager.Current.State);
            Assert.AreEqual(2,Object.FindAnyObjectByType<Interactor>().Book.Day);
            Assert.AreEqual(1,Object.FindAnyObjectByType<Interactor>().Book.Clues.Count);
            Assert.AreEqual(AudioCue.Morning,ParkAudio.Current.Music);
        }

        static IEnumerator Walk(CharacterController motor,Vector3 wanted)
        {
            float deadline=Time.realtimeSinceStartup+6;
            while(Time.realtimeSinceStartup<deadline)
            {
                var delta=Vector3.ProjectOnPlane(wanted-motor.transform.position,Vector3.up);
                if(delta.magnitude<.13f)yield break;
                motor.Move(Vector3.ClampMagnitude(delta,Mathf.Min(.25f,4*Time.deltaTime))+Vector3.down*.03f);
                yield return null;
            }
            Assert.Fail("Player could not reach "+wanted+" from "+motor.transform.position);
        }
    }
}
