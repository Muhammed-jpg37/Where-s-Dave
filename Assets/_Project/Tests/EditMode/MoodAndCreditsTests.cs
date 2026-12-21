// AI-assisted: written with Claude (Opus 5.5): tests for the mood rules and the credits page. See Docs/prompt_log.md.
using NUnit.Framework;
using UnityEngine;
using WhereIsDave.Investigation;
using WhereIsDave.UI;

namespace WhereIsDave.Tests
{
    public sealed class MoodAndCreditsTests
    {
        static MoodChange Hear(NeighborMood mood, Tone tone, string said, float now) => mood.Hear(tone, said, now, 2, 45);

        [Test] public void TwoDifferentKindMessagesEarnTrustOnce()
        {
            var mood = new NeighborMood();
            Assert.AreEqual(MoodChange.None, Hear(mood, Tone.Friendly, "Lovely shop!", 0));
            Assert.AreEqual(MoodChange.None, Hear(mood, Tone.Friendly, " lovely SHOP! ", 1), "The same words twice do not count.");
            Assert.AreEqual(MoodChange.None, Hear(mood, Tone.Neutral, "Do you sell fish?", 2));
            Assert.AreEqual(MoodChange.Trusts, Hear(mood, Tone.Friendly, "Thank you!", 3));
            Assert.IsTrue(mood.Trusts);
            Assert.AreEqual(MoodChange.None, Hear(mood, Tone.Friendly, "You are great!", 4));
        }

        [Test] public void RudeWordsEndWithAnApologyOrWithTime()
        {
            var mood = new NeighborMood();
            Hear(mood, Tone.Friendly, "Lovely shop!", 0);
            Assert.AreEqual(MoodChange.Upset, Hear(mood, Tone.Rude, "Idiot.", 10));
            Assert.AreEqual(45, mood.UpsetFor(10));
            Assert.AreEqual(MoodChange.None, Hear(mood, Tone.Neutral, "So?", 20));
            Assert.AreEqual(35, mood.UpsetFor(20));
            Assert.AreEqual(MoodChange.Forgiven, Hear(mood, Tone.Friendly, "I am sorry.", 21));
            Assert.AreEqual(0, mood.UpsetFor(21));
            Assert.AreEqual(MoodChange.None, Hear(mood, Tone.Friendly, "You are nice.", 22), "Trust starts again from zero.");
            Hear(mood, Tone.Rude, "Idiot.", 100);
            Assert.AreEqual(0, mood.UpsetFor(145));
        }

        [Test] public void OnlyThreeLabelsAreAccepted()
        {
            Assert.AreEqual(Tone.Friendly, SpeechGuard.ParseTone(" Friendly.\n"));
            Assert.AreEqual(Tone.Rude, SpeechGuard.ParseTone("rude"));
            foreach (var bad in new[] { null, "", "neutral", "not rude", "friendly rude", "rude because he shouts", "42" })
                Assert.AreEqual(Tone.Neutral, SpeechGuard.ParseTone(bad), bad);
        }

        [Test] public void WordListsJudgeTheToneWithoutAModel()
        {
            var data = Resources.Load<WitnessSettings>("SO_WitnessSettings");
            Tone By(string text) => SpeechGuard.ToneByWords(text, data.friendlyWords, data.rudeWords);
            foreach (var text in new[] { "Thank you so much!", "I'm sorry.", "Özür dilerim" }) Assert.AreEqual(Tone.Friendly, By(text), text);
            foreach (var text in new[] { "Shut up!", "Thanks for nothing, idiot", "aptal" }) Assert.AreEqual(Tone.Rude, By(text), text);
            foreach (var text in new[] { "", "What kind of fish is this?", "Was he lying on the bench?", "Did he go away?" }) Assert.AreEqual(Tone.Neutral, By(text), text);
        }

        [Test] public void EveryNeighborHasMoodLines()
        {
            var talk = Resources.Load<TalkProfiles>("SO_TalkProfiles");
            foreach (Neighbor who in System.Enum.GetValues(typeof(Neighbor)))
            {
                var profile = talk.Get(who);
                foreach (var line in new[] { profile.upset, profile.forgiven, profile.trust, profile.trustStopId }) Assert.IsNotEmpty(line, who.ToString());
            }
        }

        [Test] public void CreditsNameEverybodyAndHoldNoPlaceholder()
        {
            string text = Resources.Load<StoryLines>("SO_Story").credits;
            foreach (var name in new[]
            {
                "Muhammed Kaya", "Özgür Güneş Akkuş", "İlhan Türk", "Hüseyin Cem Kapçık", "Claude Code", "Codex", "ChatGPT", "Qwen3-4B", "Qwen3-1.7B",
                "llama.cpp", "Quaternius", "Kenney", "Kistol", "Pro Sensory", "Yoiyami", "Fantozzi", "qubodup", "Kerzoven", "AntumDeluge", "TinyWorlds",
                "glTFast", "CC0 1.0", "Apache 2.0", "MIT",
            }) StringAssert.Contains(name, text);
            foreach (var left in new[] { "[", "TO DO", "TODO", "FILL", "confirm" }) StringAssert.DoesNotContain(left, text);
        }
    }
}
