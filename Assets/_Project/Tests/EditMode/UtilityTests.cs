// AI-assisted: written with Codex: tests for the Utility AI scores; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using NUnit.Framework;
using UnityEngine;
using WhereIsDave.AI;

namespace WhereIsDave.Tests
{
    public class UtilityTests
    {
        [Test]
        public void ScoreAndReliefFollowSettings()
        {
            var settings=ScriptableObject.CreateInstance<DaveSettings>();
            try
            {
                settings.initialNeeds=Vector2.one*.5f; settings.initialHunger=Vector2.one*.5f;
                settings.growthPerSecond=Vector2.one*.003f;
                settings.reliefPerSecond=.02f;
                var u=new DaveUtility(settings,new System.Random(12));
                Assert.AreEqual(.35f,u.Score(new NeedWeights(1,0,0,0),10,.5f),.0001f);
                u.Tick(10,DaveActivity.Eat);
                Assert.AreEqual(.3f,u.Needs.hunger,.0001f);
                Assert.AreEqual(.53f,u.Needs.sleep,.0001f);
                u.Tick(1000,DaveActivity.Play);
                Assert.AreEqual(0,u.Needs.curiosity);
                Assert.AreEqual(0,u.Needs.sociability);
                Assert.AreEqual(1,u.Needs.hunger);
                u.Tick(1000,DaveActivity.Sleep);
                Assert.AreEqual(0,u.Needs.sleep);
            }
            finally { Object.DestroyImmediate(settings); }
        }
    }
}
