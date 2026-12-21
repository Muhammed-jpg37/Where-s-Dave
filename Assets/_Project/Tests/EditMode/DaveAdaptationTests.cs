// AI-assisted: written with Codex: tests for what Dave learns; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using NUnit.Framework;
using UnityEngine;
using WhereIsDave.AI;

namespace WhereIsDave.Tests
{
    public sealed class DaveAdaptationTests
    {
        DaveDirectorSettings settings;
        DaveAdaptation learning;

        [SetUp]
        public void SetUp()
        {
            settings = ScriptableObject.CreateInstance<DaveDirectorSettings>();
            learning = new DaveAdaptation(settings);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(settings);

        [Test]
        public void QuietOrUnsuccessfulRunKeepsBaseDifficulty()
        {
            Assert.AreEqual(0, learning.BonusEscapes);
            Assert.AreEqual(1f, learning.EscapeCooldownMultiplier);
            Assert.AreEqual(.5f, learning.BowlHunger(.5f));
        }

        [Test]
        public void SuccessThresholdsAreBoundedAndFreshRunsReset()
        {
            learning.RecordChase();
            learning.RecordBowl();
            Assert.AreEqual(0, learning.BonusEscapes);
            Assert.AreEqual(.5f, learning.BowlHunger(.5f));
            learning.RecordChase();
            learning.RecordBowl();
            Assert.AreEqual(1, learning.BonusEscapes);
            Assert.AreEqual(.8f, learning.EscapeCooldownMultiplier);
            Assert.AreEqual(settings.learnedBowlHunger, learning.BowlHunger(.3f));
            learning.RecordChase();
            learning.RecordBowl();
            Assert.AreEqual(2, learning.SuccessfulChases);
            Assert.AreEqual(2, learning.SuccessfulBowls);
            var nextDay = new DaveAdaptation(settings);
            Assert.AreEqual(0, nextDay.BonusEscapes);
            Assert.AreEqual(.5f, nextDay.BowlHunger(.5f));
        }

        [Test]
        public void SuccessfulCampAvoidsOnlyThatStopForSixtySeconds()
        {
            var first = new GameObject("Camped").AddComponent<StopMarker>();
            var other = new GameObject("Other").AddComponent<StopMarker>();
            try
            {
                Assert.IsFalse(learning.Avoids(first, 10f));
                learning.RecordCamp(first, 10f);
                Assert.IsTrue(learning.Avoids(first, 69.99f));
                Assert.IsFalse(learning.Avoids(first, 70f));
                Assert.IsFalse(learning.Avoids(other, 10f));
            }
            finally
            {
                Object.DestroyImmediate(first.gameObject);
                Object.DestroyImmediate(other.gameObject);
            }
        }

        [Test]
        public void UtilityKeepsAnAlternativeAndDoesNotExcludeOnlyRemainingStop()
        {
            var config = ScriptableObject.CreateInstance<DaveSettings>();
            var firstDef = ScriptableObject.CreateInstance<StopDefinition>();
            var otherDef = ScriptableObject.CreateInstance<StopDefinition>();
            firstDef.mapNumber = 1;
            otherDef.mapNumber = 2;
            var first = new GameObject("Camped").AddComponent<StopMarker>();
            var other = new GameObject("Other").AddComponent<StopMarker>();
            first.SetDefinition(firstDef);
            other.SetDefinition(otherDef);
            try
            {
                var random = new System.Random(3);
                var utility = new DaveUtility(config, random) { Adaptation = learning };
                learning.RecordCamp(first, Time.time);
                var context = new StopChoiceContext { Stops = new[] { first, other }, Random = random };
                Assert.AreEqual(other, utility.Choose(context));
                context.Stops = new[] { first };
                Assert.AreEqual(first, utility.Choose(context));
            }
            finally
            {
                Object.DestroyImmediate(first.gameObject);
                Object.DestroyImmediate(other.gameObject);
                Object.DestroyImmediate(firstDef);
                Object.DestroyImmediate(otherDef);
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void DisablingLearningRetainsTheOriginalRules()
        {
            settings.enableLearning = false;
            learning.RecordChase();
            learning.RecordChase();
            learning.RecordBowl();
            learning.RecordBowl();
            Assert.AreEqual(0, learning.BonusEscapes);
            Assert.AreEqual(.5f, learning.BowlHunger(.5f));
        }
    }
}
