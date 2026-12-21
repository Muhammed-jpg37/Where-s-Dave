// AI-assisted: written with Claude (Opus 5.5): editor script that builds Dave's prefab and settings. See Docs/prompt_log.md.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using WhereIsDave.AI;

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// Phase 3, repeatable from the menu: SO_DaveSettings, the orange placeholder cat PF_Dave
    /// (NavMeshAgent with the "Dave" agent type) and one Dave in the Neighborhood at stop 1.
    /// </summary>
    public static class DaveBuilder
    {
        public const string SettingsPath = "Assets/_Project/ScriptableObjects/SO_DaveSettings.asset";
        public const string PrefabPath = "Assets/_Project/Prefabs/PF_Dave.prefab";

        [MenuItem("Tools/Where's Dave/Phase 3/Build Dave Prefab + Place In Neighborhood")]
        public static void BuildAll()
        {
            if (AssetDatabase.LoadAssetAtPath<DaveSettings>(SettingsPath) == null)
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<DaveSettings>(), SettingsPath);
            int agentType = NeighborhoodBuilder.EnsureDaveAgentType();
            BuildPrefab(agentType);
            AssetDatabase.SaveAssets(); // before OpenScene (debug.md Bug 2)

            var scene = EditorSceneManager.OpenScene(NeighborhoodBuilder.ScenePath, OpenSceneMode.Single);
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "Dave") Object.DestroyImmediate(root);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var dave = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            dave.name = "Dave";
            Vector3 spawn = new Vector3(0f, 0f, -24f); // stop 1, behind the grocery
            foreach (var marker in Object.FindObjectsByType<StopMarker>())
                if (marker.Definition != null && marker.Definition.mapNumber == 1) spawn = marker.Position + new Vector3(1f, 0f, 0f);
            dave.transform.SetPositionAndRotation(spawn, Quaternion.identity);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[DaveBuilder] PF_Dave built and placed in Neighborhood.");
        }

        static void BuildPrefab(int agentType)
        {
            var settings = AssetDatabase.LoadAssetAtPath<DaveSettings>(SettingsPath);
            var orange = PlayerRigBuilder.GetOrCreateMaterial("M_Greybox_Dave", new Color(0.949f, 0.6f, 0.29f)); // GDD #F2994A
            var red = PlayerRigBuilder.GetOrCreateMaterial("M_Greybox_DaveCollar", new Color(0.8f, 0.15f, 0.15f));

            var root = new GameObject("PF_Dave");
            var agent = root.AddComponent<NavMeshAgent>();
            agent.agentTypeID = agentType;
            agent.radius = 0.25f;
            agent.height = 0.5f;
            agent.baseOffset = 0f;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;

            var brain = root.AddComponent<DaveBrain>();
            var so = new SerializedObject(brain);
            so.FindProperty("settings").objectReferenceValue = settings;
            so.ApplyModifiedPropertiesWithoutUndo();
            root.AddComponent<DaveDebugOverlay>();

            GameObject Part(PrimitiveType type, string name, Vector3 pos, Vector3 euler, Vector3 scale, Material mat)
            {
                var p = GameObject.CreatePrimitive(type);
                p.name = name;
                Object.DestroyImmediate(p.GetComponent<Collider>());
                p.transform.SetParent(root.transform, false);
                p.transform.localPosition = pos;
                p.transform.localEulerAngles = euler;
                p.transform.localScale = scale;
                p.GetComponent<MeshRenderer>().sharedMaterial = mat;
                return p;
            }
            // Chubby placeholder cat facing +Z: body, head, ears, tail, red collar.
            Part(PrimitiveType.Capsule, "Body", new Vector3(0f, 0.2f, 0f), new Vector3(90f, 0f, 0f), new Vector3(0.3f, 0.25f, 0.28f), orange);
            Part(PrimitiveType.Sphere, "Head", new Vector3(0f, 0.33f, 0.27f), Vector3.zero, new Vector3(0.22f, 0.2f, 0.2f), orange);
            Part(PrimitiveType.Cube, "Ear_L", new Vector3(-0.06f, 0.45f, 0.27f), new Vector3(0f, 0f, 20f), new Vector3(0.05f, 0.07f, 0.03f), orange);
            Part(PrimitiveType.Cube, "Ear_R", new Vector3(0.06f, 0.45f, 0.27f), new Vector3(0f, 0f, -20f), new Vector3(0.05f, 0.07f, 0.03f), orange);
            Part(PrimitiveType.Capsule, "Tail", new Vector3(0f, 0.3f, -0.3f), new Vector3(-35f, 0f, 0f), new Vector3(0.05f, 0.14f, 0.05f), orange);
            Part(PrimitiveType.Cylinder, "Collar", new Vector3(0f, 0.27f, 0.2f), new Vector3(70f, 0f, 0f), new Vector3(0.2f, 0.015f, 0.2f), red);

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
        }
    }
}
