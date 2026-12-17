// AI-assisted: Codex. See Docs/prompt_log.md.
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
            Assert.AreEqual("I saw Cinnamon near garden at 01:13, playing.",Seen(Neighbor.Wren).Ask(false).text);
            var knight=Seen(Neighbor.Aleric);
            Assert.IsNull(knight.Ask(true).place);
            Assert.IsNull(knight.Ask(false).place);
            Assert.AreEqual("garden",knight.Ask(true).place);
            var gossip=Seen(Neighbor.Isolde);
            Assert.AreEqual("park",gossip.Ask(false).place);
            Assert.AreEqual("park",gossip.Ask(true).place);
            Assert.AreEqual("garden",Seen(Neighbor.Isolde,.5f).Ask(false).place);
        }
        [Test] public void OnlyApprovedLanguageCanRender()
        {
            var lines=LocalDialogue.Lines(Neighbor.Wren,"I saw Cinnamon near the park.");
            Assert.AreEqual(lines[0],LocalDialogue.Validate("Wren1",lines,"Wren1|"+lines[0]));
            Assert.IsNull(LocalDialogue.Validate("Wren1",lines,"Wren2|"+lines[0]));
            Assert.IsNull(LocalDialogue.Validate("Wren1",lines,"Wren1|"+lines[0]+"<b>Live coordinates</b>"));
        }
    }
}
