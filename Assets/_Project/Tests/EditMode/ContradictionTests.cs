// AI-assisted: written with Claude (Opus 5.5): tests for contradicting statements and the map. See Docs/prompt_log.md.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using WhereIsDave.AI;
using WhereIsDave.Investigation;

namespace WhereIsDave.Tests
{
    public sealed class ContradictionTests
    {
        [Test] public void NotebookPairsStatementsThatNameTwoPlacesAtOneTime()
        {
            var book=new Notebook();
            book.AddStatement("Wren","Garden","a",90,73);
            book.AddStatement("Isolde","Bench","b",95,80);
            book.AddStatement("Bram","Grocery","no time given",96);
            book.AddStatement("Isolde","Garden","much later",300,280);
            book.AddStatement("Wren",WitnessMemory.Street,"on his way",301,281);
            var pairs=book.Conflicts(30);
            Assert.AreEqual(1,pairs.Count);
            Assert.AreEqual((0,1),pairs[0]);
            Assert.IsEmpty(book.Conflicts(5));
            var next=book.ForNextDay();
            next.AddStatement("Bram","Grocery","another day",80,75);
            Assert.AreEqual(1,next.Conflicts(30).Count,"Different days cannot contradict each other.");
        }

        [Test] public void ARelevantClueUnlocksTimeAndEndsTheGossip()
        {
            var bram=new WitnessMemory(Neighbor.Bram);
            bram.Record("Behind the grocery",73,"eating","Park bench",0);
            Assert.AreEqual(-1,bram.Ask(true).seen);
            var full=bram.Ask(true,true);
            Assert.AreEqual("I saw Dave behind the grocery at 10:31, eating.",full.text);
            Assert.AreEqual(73,full.seen);
            var isolde=new WitnessMemory(Neighbor.Isolde);
            isolde.Record("Under Isolde's balcony",73,"eating","Park bench",0);
            Assert.AreEqual("Park bench",isolde.Ask(true).place);
            Assert.AreEqual("Under Isolde's balcony",isolde.Ask(true,true).place);
            Assert.AreNotEqual(isolde.Ask(true).id,isolde.Ask(true,true).id,"The correction is a new note.");
        }

        [Test] public void GossipNamesEveryOtherStopButNeverTheRealOne()
        {
            var made=new List<Object>();
            try
            {
                var stops=Enumerable.Range(1,5).Select(i=>
                {
                    var definition=ScriptableObject.CreateInstance<StopDefinition>();
                    definition.mapNumber=i;
                    var mark=new GameObject("Stop "+i).AddComponent<StopMarker>();
                    mark.SetDefinition(definition);
                    made.Add(definition);
                    made.Add(mark.gameObject);
                    return mark;
                }).ToList();
                var named=Enumerable.Range(0,101).Select(i=>NpcWitness.OtherStop(stops,stops[1],i/100f)).ToList();
                CollectionAssert.DoesNotContain(named,stops[1]);
                Assert.AreEqual(4,named.Distinct().Count());
                Assert.IsNull(NpcWitness.OtherStop(new[]{stops[0]},stops[0],.5f));
            }
            finally{foreach(var item in made)Object.DestroyImmediate(item);}
        }

        [Test] public void MapDrawingIsExactAtTheStopsAndSensibleBetween()
        {
            var points=new List<(Vector2 world,Vector2 art)>{
                (new(-27,-28),new(.34f,.80f)),(new(32,-37),new(.74f,.82f)),(new(6,-7),new(.53f,.55f)),
                (new(-37,19),new(.22f,.32f)),(new(41,26),new(.86f,.29f))};
            var map=new MapProjection(points);
            foreach(var (world,art) in points)
                Assert.Less(Vector2.Distance(art,map.ToArt(new Vector3(world.x,0,world.y))),.002f);
            var start=map.ToArt(new Vector3(-49,0,-9.5f));
            Assert.That(start.x,Is.InRange(.05f,.25f));
            Assert.That(start.y,Is.InRange(.45f,.75f));
        }

        [Test] public void EveryClueConcernsSomebodyAndEveryHabitNamesARealStop()
        {
            var talk=Resources.Load<TalkProfiles>("SO_TalkProfiles");
            var clues=Resources.LoadAll<ClueDefinition>("DaveClues").Select(c=>c.id).ToList();
            var ids=new[]{"grocery","wren_garden","park_bench","isolde_balcony","greenhouse",""};
            foreach(var profile in talk.profiles)
            {
                Assert.IsNotEmpty(profile.otherClue,profile.who.ToString());
                foreach(var reply in profile.clues)
                {
                    CollectionAssert.Contains(clues,reply.clueId);
                    CollectionAssert.Contains(ids,reply.stopId ?? "");
                    Assert.IsNotEmpty(reply.line);
                }
            }
            foreach(var id in clues)Assert.IsTrue(talk.profiles.Any(p=>talk.Reply(p.who,id)!=null),"Nobody reacts to clue "+id);
        }
    }
}
