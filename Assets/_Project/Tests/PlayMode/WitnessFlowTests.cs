// AI-assisted: Codex. See Docs/prompt_log.md.
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using NUnit.Framework;
using WhereIsDave.Core;
using WhereIsDave.Investigation;

namespace WhereIsDave.Tests
{
    public class WitnessFlowTests
    {
        [UnityTest] public IEnumerator ModelOfflineTimeoutAndClose()
        {
            yield return SceneManager.LoadSceneAsync("Neighborhood");
            yield return null;
            yield return null;
            var talk=Object.FindAnyObjectByType<WitnessTalk>();
            var actor=talk.GetComponent<Interactor>();
            var bram=GameObject.Find("Bram").GetComponent<NpcWitness>();
            Assert.AreEqual(4,Object.FindObjectsByType<NpcWitness>(FindObjectsSortMode.None).Length);
            Assert.Greater(bram.Memory.Entries.Count,0);
            var fact=bram.Memory.Ask(false);
            talk.Provider=(p,g,l,c)=>Task.FromResult(fact.id+"|"+LocalDialogue.Lines(Neighbor.Bram,fact.text)[0]);
            talk.Open(bram);
            StringAssert.StartsWith("Model",talk.Status);
            talk.SetOffline(true);
            talk.Ask(false);
            Assert.AreEqual(actor.Book.Statements[0].text,talk.Answer);
            Assert.AreEqual(1,actor.Book.Statements.Count);
            talk.SetOffline(false);
            talk.Provider=(p,g,l,c)=>Task.FromResult("Extra facts");
            talk.Ask(false,"Where is he right now?");
            StringAssert.Contains("rejected",talk.Status);
            var late=new TaskCompletionSource<string>();
            talk.Provider=(p,g,l,c)=>late.Task;
            talk.timeoutMs=1;
            talk.Ask(false,"When?");
            yield return new WaitForSecondsRealtime(.12f);
            StringAssert.Contains("timeout",talk.Status);
            talk.Ask(false,"Again?");
            talk.Close();
            late.SetResult("unapproved");
            yield return null;
            Assert.AreEqual(fact.text,talk.Answer);
            talk.SetOffline(true);
            talk.Open(bram);
            talk.Close();
            var game=GameManager.Current;
            game.Clock.Advance(game.Clock.Remaining+1);
            yield return null;
            Assert.AreEqual(GameState.Lost,game.State);
        }
    }
}
