// AI-assisted: written with Claude (Opus 5.5): tests for the model files and the build copy. See Docs/prompt_log.md.
using System.IO;
using NUnit.Framework;
using WhereIsDave.EditorTools;
using WhereIsDave.Investigation;

namespace WhereIsDave.Tests
{
    public sealed class DialogueFilesTests
    {
        [TestCase("qwen3-4b-00001-of-00002.gguf", 1000)]
        [TestCase("qwen3-4b-00002-of-00002.gguf", 500)]
        [TestCase("qwen3-1.7b.gguf", 900)]
        [TestCase("llama/llama-server.exe", 0)]
        [TestCase("llama/ggml-cpu-x64.dll", 0)]
        [TestCase("llama/vcruntime140.dll", 0)]
        [TestCase("llama/msvcp140.dll", 0)]
        public void ModelShipsWithTheProject(string file, int megabytes)
        {
            var info = new FileInfo(Path.Combine(LocalDialogue.Folder, file));
            Assert.IsTrue(info.Exists, file + " is missing. Run: git lfs pull");
            Assert.Greater(info.Length, megabytes * 1000000L + 5000, file + " is only a pointer. Run: git lfs pull");
        }

        [Test]
        public void BuildStepCopiesTheWholeFolder()
        {
            string root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()), source = Path.Combine(root, "a"), target = Path.Combine(root, "b");
            try
            {
                Directory.CreateDirectory(Path.Combine(source, "llama"));
                File.WriteAllText(Path.Combine(source, "llama", "server.txt"), "x");
                DialogueBuildStep.Copy(source, target);
                DialogueBuildStep.Copy(source, target);
                Assert.IsTrue(File.Exists(Path.Combine(target, "llama", "server.txt")));
                File.WriteAllText(Path.Combine(source, "model.gguf"), "version https://git-lfs");
                Assert.Throws<UnityEditor.Build.BuildFailedException>(() => DialogueBuildStep.Copy(source, target));
            }
            finally { Directory.Delete(root, true); }
        }
    }
}
