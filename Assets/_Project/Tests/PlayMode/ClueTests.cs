// AI-assisted: Codex. See Docs/prompt_log.md.
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.Investigation;
using WhereIsDave.Player;

namespace WhereIsDave.Tests
{
    public class ClueTests
    {
        [UnityTest]
        public IEnumerator Inspect([Values("DevGym","Neighborhood","TestRange")] string scene)
        {
            yield return SceneManager.LoadSceneAsync(scene);
            yield return null;
            yield return null;
            var actor=Object.FindAnyObjectByType<Interactor>();
            Assert.IsNotNull(actor);
            Assert.AreEqual(12,actor.Items.Length);
            Assert.AreEqual(2f,actor.Range);
            var motor=actor.GetComponent<CharacterController>();
            motor.enabled=false;
            actor.transform.position=Vector3.up*12;
            Physics.SyncTransforms();
            Assert.IsFalse(actor.TryInspect());
            foreach(var item in actor.Items)
            {
                Assert.IsTrue(item.Definition.model);
                actor.transform.position=item.Point+Vector3.back*.65f;
                Physics.SyncTransforms();
                var player=actor.GetComponent<PlayerController>();
                player.enabled=false;
                Assert.IsFalse(actor.TryInspect());
                player.enabled=true;
                Assert.IsTrue(actor.TryInspect(),item.name);
                Assert.IsTrue(actor.Book.Has(item.Definition),item.name);
                var entry=actor.Book.Clues[actor.Book.Clues.Count-1];
                Assert.AreEqual(item.Point,entry.position);
                Assert.AreEqual(item.Place,entry.place);
                Assert.AreEqual(actor.Elapsed,entry.seconds,.01f);
            }
            Assert.AreEqual(12,actor.Book.Clues.Count);
            Assert.IsFalse(actor.TryInspect());
            var first=actor.Items[0];
            var home=first.Point;
            first.PlaceAt(Vector3.up*10,"Debug spawn");
            actor.ResetClues();
            Assert.AreEqual(home,first.Point);
            Assert.IsEmpty(actor.Book.Clues);
            foreach(var item in actor.Items) Assert.IsTrue(item.gameObject.activeSelf);
            motor.enabled=true;
        }
    }
}
