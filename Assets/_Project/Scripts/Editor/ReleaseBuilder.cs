// AI-assisted: written with Claude (Opus 5.5): menu entry that builds the Windows release. See Docs/prompt_log.md.
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// The Windows release holds the menu and the park only. The test scenes stay in the scene list,
    /// because PlayMode tests load them by name; they are left out here and in File > Build.
    /// </summary>
    [InitializeOnLoad]
    public static class ReleaseBuilder
    {
        public const string Target = "Builds/WheresDave/Game/WhereIsDave.exe";
        public static readonly string[] Scenes =
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/ParkNeighborhoodPrototype.unity",
        };

        static ReleaseBuilder() => BuildPlayerWindow.RegisterBuildPlayerHandler(options =>
        {
            options.scenes = Scenes;
            BuildPlayerWindow.DefaultBuildMethods.BuildPlayer(options);
        });

        [MenuItem("Tools/Where's Dave/Build Windows Release")]
        public static void Build()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Target));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = Target,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None,
            });
            var result = report.summary;
            string text = $"{result.result}, {result.totalErrors} errors, {result.totalWarnings} warnings, {result.totalSize / 1048576f:0} MB, {result.totalTime.TotalSeconds:0} s";
            File.WriteAllText("Temp/build_result.txt", text);
            if (result.result != BuildResult.Succeeded) throw new BuildFailedException(text);
            Debug.Log("[Release] " + text);
        }
    }
}
