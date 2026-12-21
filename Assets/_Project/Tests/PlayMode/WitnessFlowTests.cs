// AI-assisted: written with Codex: test for a talk with, without and against the model; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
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
            talk.Provider=(p,l,c)=>Task.FromResult("Well, my friend, he was behind the grocery. He is in the greenhouse now.");
            talk.Classifier=(p,c)=>Task.FromResult("neutral");
            talk.Open(bram);
            StringAssert.StartsWith("Model",talk.Status);
            Assert.AreEqual("Well, my friend, he was behind the grocery.",talk.Answer,"An invented second sighting must be removed.");
            Assert.AreEqual(fact.text,actor.Book.Statements[0].text,"The notebook keeps the approved sentence.");
            talk.SetOffline(true);
            talk.Ask(false);
            Assert.AreEqual(actor.Book.Statements[0].text,talk.Answer);
            Assert.AreEqual(1,actor.Book.Statements.Count);
            talk.Ask(false,"What do you think of Kaelen?");
            StringAssert.Contains("fine lady",talk.Answer);
            talk.SetOffline(false);
            string sent=null;
            talk.Provider=(p,l,c)=>{sent=p;return Task.FromResult("I adore smoked mackerel.");};
            talk.Ask(false,"What is your favourite fish?");
            Assert.AreEqual("I adore smoked mackerel.",talk.Answer);
            StringAssert.DoesNotContain(fact.text,sent.Substring(0,sent.IndexOf("Rules:")),"Small talk must not hand the sighting to the model.");
            Assert.AreEqual(1,actor.Book.Statements.Count);
            talk.Provider=(p,l,c)=>Task.FromResult("Dave is in the greenhouse at 12:30.");
            talk.Ask(false,"Where is he right now?");
            StringAssert.Contains("rejected",talk.Status);
            Assert.AreEqual(fact.text,talk.Answer);
            var late=new TaskCompletionSource<string>();
            talk.Provider=(p,l,c)=>late.Task;
            talk.timeoutMs=1;
            talk.Ask(false,"When did you see him?");
            yield return new WaitForSecondsRealtime(.12f);
            StringAssert.Contains("timeout",talk.Status);
            talk.timeoutMs=5000;
            talk.Ask(false,"Again?");
            talk.Close();
            string before=talk.Answer;
            late.SetResult("Too late.");
            yield return null;
            Assert.AreEqual(before,talk.Answer);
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
