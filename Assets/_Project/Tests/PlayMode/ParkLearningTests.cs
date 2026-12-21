// AI-assisted: written with Codex: tests for Dave's learning in the park; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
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
using WhereIsDave.Player;

namespace WhereIsDave.Tests
{
    public sealed class ParkLearningTests
    {
        sealed class TestInput : IPlayerInputSource
        {
            public Vector2 Move { get; set; }
            public bool RunHeld { get; set; }
            public bool JumpPressed => false;
            public Vector2 Look => Vector2.zero;
            public bool LookIsPointerDelta => false;
        }

        [UnityTest]
        public IEnumerator OnlyFreshTracksInspectedWhileRunningTeachPursuit()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var actor = Object.FindAnyObjectByType<Interactor>();
            var player = actor.GetComponent<PlayerController>();
            var director = Object.FindAnyObjectByType<DaveDirector>();
            var input = new TestInput { Move = Vector2.up };
            player.Configure(player.Settings, input, Camera.main.transform);
            yield return null;
            InspectTrack(actor, 90f);
            Assert.AreEqual(0, director.Adaptation.SuccessfulChases);
            input.RunHeld = true;
            yield return null;
            Assert.IsTrue(player.IsRunning);
            var old = NewTrack(actor, .01f);
            yield return new WaitForSeconds(.05f);
            Assert.IsTrue(old.Old);
            Assert.IsTrue(old.Inspect(actor));
            Object.Destroy(old.gameObject);
            Assert.AreEqual(0, director.Adaptation.SuccessfulChases);
            InspectTrack(actor, 90f);
            Assert.AreEqual(1, director.Adaptation.SuccessfulChases);
            InspectTrack(actor, 90f);
            Assert.AreEqual(1, director.Adaptation.BonusEscapes);
            player.Configure(player.Settings, actor.GetComponent<PlayerInputReader>(), Camera.main.transform);
        }

        [UnityTest]
        public IEnumerator OnlyArrivedBowlsTeachHungerThreshold()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var cat = Object.FindAnyObjectByType<DaveBrain>();
            var actor = Object.FindAnyObjectByType<Interactor>();
            var loop = actor.GetComponent<RecoveryLoop>();
            var director = cat.GetComponent<DaveDirector>();
            var settings = Object.Instantiate(cat.Settings);
            settings.initialNeeds = Vector2.one; settings.initialHunger = Vector2.one;
            settings.decideDuration = 100f;
            var home = ParkLayout.Home;
            var filter = new NavMeshQueryFilter { agentTypeID = cat.Agent.agentTypeID, areaMask = cat.Agent.areaMask };
            try
            {
                cat.Configure(settings);
                Move(actor.transform, home + Vector3.back * 2.8f);
                actor.transform.rotation = Quaternion.LookRotation(Vector3.back);
                Assert.IsTrue(loop.PlaceBowl());
                Assert.AreNotEqual(DaveState.GoToBowl, cat.State);
                Time.timeScale = 8f;
                float expiry = Time.time + 48f;
                while (loop.HasBowl && Time.time < expiry) yield return null;
                Assert.IsFalse(loop.HasBowl);
                Assert.AreEqual(0, director.Adaptation.SuccessfulBowls);
                for (int attempt = 0; attempt < 2; attempt++)
                {
                    cat.Configure(settings);
                    Assert.IsTrue(NavMesh.SamplePosition(home + Vector3.back * 5f, out var hit, 1f, filter));
                    Assert.IsTrue(cat.Agent.Warp(hit.position));
                    Assert.IsTrue(loop.PlaceBowl());
                    float until = Time.time + 7f;
                    while (!cat.AtBowl && Time.time < until) yield return null;
                    Assert.IsTrue(cat.AtBowl, loop.Notice);
                    yield return null;
                    Assert.AreEqual(attempt + 1, director.Adaptation.SuccessfulBowls);
                    if (attempt == 0)
                    {
                        expiry = Time.time + 48f;
                        while (loop.HasBowl && Time.time < expiry) yield return null;
                        Assert.IsFalse(loop.HasBowl);
                    }
                }
                Assert.AreEqual(.4f, director.Adaptation.BowlHunger(.3f));
                Assert.AreEqual(0, loop.BowlsLeft, "Three bowls a day.");
                Assert.IsFalse(loop.PlaceBowl());
            }
            finally
            {
                Time.timeScale = 1f;
                Object.Destroy(settings);
            }
        }

        sealed class FixedStop : IStopSelector
        {
            readonly StopMarker stop;
            public FixedStop(StopMarker stop) => this.stop = stop;
            public StopMarker Choose(in StopChoiceContext context) => stop;
        }

        [UnityTest]
        public IEnumerator OnlyCorrectGuessAfterDwellingTeachesCampAvoidance()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var game = GameManager.Current;
            var cat = Object.FindAnyObjectByType<DaveBrain>();
            var actor = Object.FindAnyObjectByType<Interactor>();
            var loop = actor.GetComponent<RecoveryLoop>();
            var director = cat.GetComponent<DaveDirector>();
            var grocery = StopMarker.Active.Single(s => s.Definition.mapNumber == 1);
            var park = StopMarker.Active.Single(s => s.Definition.mapNumber == 3);
            var settings = Object.Instantiate(cat.Settings);
            settings.decideDuration = .1f;
            settings.activityDurationMin = settings.activityDurationMax = 100f;
            try
            {
                game.Clock.Advance(420f);
                Assert.IsTrue(cat.Agent.Warp(grocery.Position));
                cat.Configure(settings, new FixedStop(grocery));
                float until = Time.time + 4f;
                while (cat.State != DaveState.Activity && Time.time < until) yield return null;
                Assert.AreEqual(DaveState.Activity, cat.State);
                Time.timeScale = 8f;
                Move(actor.transform, park.Position + Vector3.right * 2.5f);
                yield return new WaitForSeconds(10.5f);
                Assert.IsTrue(loop.Guess(park, actor.Book, actor.Elapsed));
                Assert.IsFalse(actor.Book.Guesses.Last().correct);
                Assert.IsFalse(director.Adaptation.Avoids(park, Time.time));
                Move(actor.transform, grocery.Position + Vector3.right * 2.5f);
                yield return new WaitForSeconds(10.5f);
                Assert.IsTrue(loop.Guess(grocery, actor.Book, actor.Elapsed));
                Assert.IsTrue(actor.Book.Guesses.Last().correct);
                Assert.IsTrue(director.Adaptation.Avoids(grocery, Time.time));
                Assert.IsFalse(director.Adaptation.Avoids(grocery, Time.time + 61f));
            }
            finally
            {
                Time.timeScale = 1f;
                Object.Destroy(settings);
            }
        }

        static DaveTrack NewTrack(Interactor actor, float lifetime)
        {
            var track = new GameObject("Learning track").AddComponent<DaveTrack>();
            track.Place(actor.transform.position, Quaternion.identity, lifetime, false);
            return track;
        }

        static void InspectTrack(Interactor actor, float lifetime)
        {
            var track = NewTrack(actor, lifetime);
            Assert.IsTrue(track.Inspect(actor));
            Object.Destroy(track.gameObject);
        }

        static void Move(Transform player, Vector3 point)
        {
            var motor = player.GetComponent<CharacterController>();
            motor.enabled = false;
            player.position = point + Vector3.up * .12f;
            motor.enabled = true;
            Physics.SyncTransforms();
        }
    }
}
