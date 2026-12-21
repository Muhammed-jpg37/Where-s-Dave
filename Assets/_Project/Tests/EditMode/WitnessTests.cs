// AI-assisted: written with Codex: tests for witness rules and the answer checks; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using NUnit.Framework;
using UnityEngine;
using WhereIsDave.Investigation;

namespace WhereIsDave.Tests
{
    public class WitnessTests
    {
        [Test] public void ConeHasRangeAndAngleLimits()
        {
            Assert.IsTrue(NpcWitness.InCone(Vector3.forward,Vector3.forward*10));
            Assert.IsFalse(NpcWitness.InCone(Vector3.forward,Vector3.forward*10.1f));
            Assert.IsFalse(NpcWitness.InCone(Vector3.forward,Quaternion.Euler(0,61,0)*Vector3.forward));
        }
        [Test] public void RulesAndTruthBoundary()
        {
            WitnessMemory Seen(Neighbor who,float roll=0)
            {
                var m=new WitnessMemory(who);
                m.Record("garden",73,"playing","park",roll);
                return m;
            }
            Assert.IsNull(new WitnessMemory(Neighbor.Wren).Ask(false).place);
            Assert.AreEqual("I saw Dave near garden.",Seen(Neighbor.Bram).Ask(false).text);
            Assert.AreEqual("I saw Cinnamon near garden at 10:31, playing.",Seen(Neighbor.Wren).Ask(false).text);
            var knight=Seen(Neighbor.Aleric);
            Assert.IsNull(knight.Ask(true).place);
            Assert.IsNull(knight.Ask(false).place);
            Assert.AreEqual("garden",knight.Ask(true).place);
            var gossip=Seen(Neighbor.Isolde);
            Assert.AreEqual("park",gossip.Ask(false).place);
            Assert.AreEqual("park",gossip.Ask(true).place);
            Assert.AreEqual("garden",Seen(Neighbor.Isolde,.5f).Ask(false).place);
        }
        [Test] public void FreeSpeechCannotInventSightings()
        {
            const string seen="I saw Dave behind the grocery at 10:31, eating.";
            string Say(string reply,string approved=seen,bool aboutCat=false)=>SpeechGuard.Filter(reply,approved,aboutCat,3,260);
            Assert.AreEqual("He was behind the shop.",Say("He was behind the shop. Maybe he is in the park now."));
            Assert.IsNull(Say("I saw him near the greenhouse."));
            Assert.IsNull(Say("He was behind the shop at 02:40."));
            Assert.IsNull(Say("Dave is hiding in the flowers.",null));
            Assert.IsNull(Say("No, Cinnamon isn't in the greenhouse.",null),"A denial leaks as much as a claim.");
            Assert.AreEqual("I don't know.",Say("I don't know. He might be there.",null));
            Assert.IsNull(Say("I am right here, under the bench.",seen,true),"Playing Dave must not leak a place.");
            Assert.AreEqual("He was behind the shop.",Say("He was behind the shop. He's more likely to be near the compost pile.",seen,true),"Places outside the word list count too.");
            Assert.IsNull(Say("He was darting between the plants.",seen,true));
            Assert.AreEqual("I saw him in the morning, dear.",Say("I saw him in the morning, dear.",null,true));
            Assert.AreEqual("I grow herbs in my greenhouse.",Say("I grow herbs in my greenhouse.",null));
            Assert.AreEqual("I sell cod.",Say("*grins* I sell cod. <b>unfinished",null));
            Assert.IsNull(Say("I am an AI language model."));
            Assert.IsNull(Say(" "));
        }
        [Test] public void CatQuestionsAreToldApartFromSmallTalk()
        {
            foreach(var text in new[]{"","Have you seen Dave?","Where did he go","kediyi g\u00f6rd\u00fcn m\u00fc"}) Assert.IsTrue(SpeechGuard.AboutCat(text),text);
            foreach(var text in new[]{"What is your favourite fish?","Tell me about the location","How are you?"}) Assert.IsFalse(SpeechGuard.AboutCat(text),text);
            Assert.IsTrue(SpeechGuard.Tells("Behind the shop, at 10:31!","I saw Dave behind the grocery at 10:31, eating."));
            Assert.IsFalse(SpeechGuard.Tells("Behind the shop!","I saw Dave behind the grocery at 10:31, eating."));
        }
        [Test] public void EveryNeighborHasPersonaAndWrittenSmallTalk()
        {
            var talk=Resources.Load<TalkProfiles>("SO_TalkProfiles");
            Assert.IsNotNull(talk);
            foreach(Neighbor who in System.Enum.GetValues(typeof(Neighbor)))
            {
                var profile=talk.Get(who);
                Assert.IsNotNull(profile,who.ToString());
                Assert.IsNotEmpty(profile.persona);
                Assert.GreaterOrEqual(profile.otherwise.Length,3);
                Assert.IsNotNull(new WitnessMemory(who).Name);
            }
        }
    }
}
