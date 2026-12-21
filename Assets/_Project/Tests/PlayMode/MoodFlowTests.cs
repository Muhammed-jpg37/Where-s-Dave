// AI-assisted: written with Claude (Opus 5.5): tests for the effects of the mood in a real talk. See Docs/prompt_log.md.
using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.Core;
using WhereIsDave.Investigation;

namespace WhereIsDave.Tests
{
    public sealed class MoodFlowTests
    {
        [UnityTest] public IEnumerator TheLabelDecidesWhatTheNeighborTells()
        {
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            yield return null;
            var actor = Object.FindAnyObjectByType<Interactor>();
            var talk = actor.GetComponent<WitnessTalk>();
            var loop = actor.GetComponent<RecoveryLoop>();
            var clock = GameManager.Current.Clock;
            var bram = GameObject.Find("Bram").GetComponent<NpcWitness>();
            bram.Memory.Entries.Clear();
            string label = "neutral";
            talk.Provider = (p, l, c) => Task.FromResult("Fresh mackerel today.");
            talk.Classifier = (p, c) => Task.FromResult(label);
            void Say(string text, string tone) { label = tone; talk.Ask(false, text); }

            talk.Open(bram);
            Assert.IsEmpty(actor.Book.Statements);
            int bowls = loop.BowlsLeft;
            Say("You run a good shop.", "friendly");
            Assert.AreEqual("Fresh mackerel today.", talk.Answer, "One kind word: the talk goes on.");
            Say("I could help you with the crates.", "friendly");
            StringAssert.Contains("park bench", talk.Answer);
            Assert.AreEqual("Park bench", actor.Book.Statements.Single().stop);
            Assert.AreEqual(bowls + loop.BowlsPerFind, loop.BowlsLeft);
            Say("You are the best.", "friendly");
            Assert.AreEqual(1, actor.Book.Statements.Count, "Trust is earned once.");

            bram.Memory.Record("Behind the grocery", 120, "eating", null, 1);
            Say("What a silly mustache.", "rude");
            string upset = talk.Answer;
            talk.Ask(false, "");
            Assert.AreEqual(upset, talk.Answer);
            talk.Close();
            talk.Open(bram);
            Assert.AreEqual(upset, talk.Answer, "Leaving and coming back does not help.");
            Assert.AreEqual(1, actor.Book.Statements.Count, "An upset neighbor keeps the sighting.");
            Say("I did not mean that.", "friendly");
            Assert.AreNotEqual(upset, talk.Answer);
            talk.Ask(false, "");
            Assert.AreEqual(2, actor.Book.Statements.Count, "An apology opens the topic at once.");

            Say("Nonsense.", "I think this is rude");
            Assert.AreEqual(Tone.Neutral, talk.LastTone);
            Say("Silly again.", "rude");
            clock.Advance(talk.Limits.upsetSeconds + 1);
            talk.Ask(false, "");
            Assert.AreNotEqual(upset, talk.Answer, "Time ends it too.");

            talk.Classifier = (p, c) => Task.FromException<string>(new System.Exception("server gone"));
            talk.Ask(false, "You stupid man.");
            Assert.AreEqual(Tone.Rude, talk.LastTone, "Without an answer the word lists decide.");
            talk.SetOffline(true);
            talk.Ask(false, "I'm sorry.");
            Assert.AreEqual(0, talk.Moods[Neighbor.Bram].UpsetFor(actor.Elapsed));
            talk.Close();
        }
    }
}
