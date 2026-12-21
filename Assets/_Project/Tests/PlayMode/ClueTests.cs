// AI-assisted: written with Codex: tests for inspecting clues in the scenes. See Docs/prompt_log.md.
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
        public IEnumerator WalkNeighborhoodWithoutTeleporting()
        {
            yield return SceneManager.LoadSceneAsync("Neighborhood");
            yield return null;
            yield return null;
            var actor=Object.FindAnyObjectByType<Interactor>();
            var motor=actor.GetComponent<CharacterController>();
            // Move in short collision-checked steps through the park, alleys and gates.
            void Walk(float x, float z, int clue=0)
            {
                Vector3 goal=new Vector3(x,0,z);
                for(int i=0;i<500;i++)
                {
                    Vector3 delta=Vector3.ProjectOnPlane(goal-motor.transform.position,Vector3.up);
                    if(delta.magnitude<.1f) break;
                    motor.Move(Vector3.ClampMagnitude(delta,.12f)+Vector3.down*.04f);
                }
                Assert.Less(Vector3.ProjectOnPlane(goal-motor.transform.position,Vector3.up).magnitude,.2f,
                    $"Blocked going to {goal} at {motor.transform.position}");
                if(clue==0) return;
                Assert.IsTrue(actor.TryInspect(), $"Could not inspect clue {clue}");
                Assert.IsTrue(actor.Book.Has(actor.Items[clue-1].Definition));
            }
            Walk(-29,-6.8f,1);
            Walk(-22,0); Walk(-22,21.7f,2); Walk(-22,0);
            Walk(0,-7,4); Walk(12,-6); Walk(12,-25); Walk(0,-25,3);
            Walk(16,-25); Walk(16,-22); Walk(21,-22,5);
            Walk(21,-29); Walk(26,-30,6); Walk(21,-29); Walk(21,-22);
            Walk(16,-22); Walk(19.5f,-7); Walk(19.5f,0); Walk(9.5f,0); Walk(9.5f,7); Walk(5,21.5f,7); Walk(9,21.5f,8);
            Walk(16,6); Walk(23.5f,6); Walk(23.5f,15,9);
            Walk(31,16,10); Walk(31,21,11); Walk(34,19.5f,12);
            Assert.AreEqual(12,actor.Book.Clues.Count);
        }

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
