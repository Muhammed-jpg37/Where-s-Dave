// AI-assisted: written with Codex: tests for the notebook data. See Docs/prompt_log.md.
using NUnit.Framework;
using UnityEngine;
using WhereIsDave.Investigation;

namespace WhereIsDave.Tests
{
    public class NotebookTests
    {
        [Test]
        public void StableIdPreventsDuplicatesAndClearResetsAllSections()
        {
            var book=new Notebook();
            var clue=ScriptableObject.CreateInstance<ClueDefinition>();
            clue.id="photo";
            var copy=Object.Instantiate(clue);
            try
            {
                int changes=0;
                book.Changed+=()=>changes++;
                Assert.IsTrue(book.Record(clue,42,Vector3.right,"Door"));
                Assert.IsFalse(book.Record(copy,60,Vector3.left,"Street"));
                Assert.AreEqual(1,changes);
                Assert.AreEqual(42,book.Clues[0].seconds);
                Assert.AreEqual("Door",book.Clues[0].place);
                Assert.AreEqual(Vector3.right,book.Clues[0].position);
                book.AddStatement("Wren","Garden","Cinnamon",53);
                book.AddGuess("Garden",55,true);
                Assert.AreEqual(1,book.Statements.Count);
                Assert.AreEqual(1,book.Guesses.Count);
                book.Clear();
                Assert.AreEqual(4,changes);
                Assert.IsEmpty(book.Clues);
                Assert.IsEmpty(book.Guesses);
                Assert.IsEmpty(book.Statements);
                Assert.IsFalse(book.Has(copy));
            }
            finally { Object.DestroyImmediate(clue); Object.DestroyImmediate(copy); }
        }
    }
}
