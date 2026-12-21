// AI-assisted: written with Claude (Opus 5.5): editor script that places the game systems; later changed with Codex. See Docs/prompt_log.md.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using WhereIsDave.Core;
using WhereIsDave.Player;

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// Phase 4, repeatable from the menu: SO_GameSettings and a "GameSystems" object in the
    /// Neighborhood with GameManager, DayClock, DaySunLight (drives the scene's directional light)
    /// and GameDebugOverlay, all references wired.
    /// </summary>
    public static class GameSystemsBuilder
    {
        public const string SettingsPath = "Assets/_Project/ScriptableObjects/SO_GameSettings.asset";
        public const string RootName = "GameSystems";

        [MenuItem("Tools/Where's Dave/Phase 4/Build Game Systems In Neighborhood")]
        public static void BuildAll()
        {
            if (AssetDatabase.LoadAssetAtPath<GameSettings>(SettingsPath) == null)
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<GameSettings>(), SettingsPath);
            AssetDatabase.SaveAssets(); // before OpenScene (debug.md Bug 2)

            var scene = EditorSceneManager.OpenScene(NeighborhoodBuilder.ScenePath, OpenSceneMode.Single);
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == RootName) Object.DestroyImmediate(root);

            var go = new GameObject(RootName);
            Wire(go);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[GameSystemsBuilder] GameSystems built in Neighborhood.");
        }

        /// <summary>
        /// Re-links GameSystems after another builder replaced the player rig or the light
        /// (called by the Phase 2 builder). Does nothing if the scene has no GameSystems yet.
        /// </summary>
        public static void RewireIfPresent(UnityEngine.SceneManagement.Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == RootName) { Wire(root); return; }
        }

        internal static void Wire(GameObject go)
        {
            var settings = AssetDatabase.LoadAssetAtPath<GameSettings>(SettingsPath);
            Light sun = null;
            foreach (var light in Object.FindObjectsByType<Light>())
                if (light.type == LightType.Directional) { sun = light; break; }
            var input = Object.FindAnyObjectByType<PlayerInputReader>();
            if (settings == null || sun == null || input == null)
                throw new System.InvalidOperationException("GameSystems needs SO_GameSettings, a directional light and the player rig (run Phase 2 and Phase 4).");

            var clock = GetOrAdd<DayClock>(go);
            var game = GetOrAdd<GameManager>(go);
            var sunLight = GetOrAdd<DaySunLight>(go);
            var overlay = GetOrAdd<GameDebugOverlay>(go);

            Set(clock, ("settings", settings));
            Set(game, ("settings", settings), ("clock", clock), ("input", input));
            Set(sunLight, ("settings", settings), ("clock", clock), ("sun", sun));
            Set(overlay, ("game", game));

            // Show the morning sun in the editor too.
            var morning = DaySunLight.Evaluate(settings, 0f);
            sun.transform.rotation = morning.rotation;
            sun.color = morning.color;
            sun.intensity = morning.intensity;
            RenderSettings.ambientIntensity = morning.ambientIntensity;
        }

        static T GetOrAdd<T>(GameObject go) where T : Component =>
            go.TryGetComponent<T>(out var c) ? c : go.AddComponent<T>();

        static void Set(Object target, params (string field, Object value)[] refs)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in refs) so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
