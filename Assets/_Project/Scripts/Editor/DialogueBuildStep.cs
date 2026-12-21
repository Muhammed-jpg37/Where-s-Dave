// AI-assisted: written with Claude (Opus 5.5): copies the dialogue model next to a build. See Docs/prompt_log.md.
using System.IO;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace WhereIsDave.EditorTools
{
    /// <summary>Copies the dialogue model next to the game after every Windows build, so it works on any PC.</summary>
    public sealed class DialogueBuildStep : IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPostprocessBuild(BuildReport report)
        {
            string source = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "DaveDialogue"));
            Copy(source, Path.Combine(Path.GetDirectoryName(report.summary.outputPath), "DaveDialogue"));
        }

        /// <summary>Copies the folder; files that are already there with the same size and time are kept.</summary>
        public static void Copy(string source, string target)
        {
            if (!Directory.Exists(source)) throw new BuildFailedException("DaveDialogue is missing. Run: git lfs pull");
            foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                var from = new FileInfo(file);
                if (from.Extension == ".gguf" && from.Length < 10000) throw new BuildFailedException(from.Name + " is only a Git LFS pointer. Run: git lfs pull");
                var to = new FileInfo(Path.Combine(target, Path.GetRelativePath(source, file)));
                if (to.Exists && to.Length == from.Length && to.LastWriteTimeUtc == from.LastWriteTimeUtc) continue;
                to.Directory.Create();
                from.CopyTo(to.FullName, true);
            }
        }
    }
}
