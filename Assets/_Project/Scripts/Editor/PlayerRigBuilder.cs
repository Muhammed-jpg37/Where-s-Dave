// AI-assisted: written with Claude (Opus 5.5): editor script that builds the player and the camera. See Docs/prompt_log.md.
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using WhereIsDave.Core;
using WhereIsDave.Player;
using PlayerSettings = WhereIsDave.Player.PlayerSettings; // avoid clash with UnityEditor.PlayerSettings

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// Phase 1 setup, repeatable from the menu: creates SO_PlayerSettings, greybox
    /// materials, the PF_Player prefab, and the player + camera rig in TestRange.
    /// Running it again rebuilds the same objects (it replaces, never duplicates).
    /// </summary>
    public static class PlayerRigBuilder
    {
        public const string SettingsPath = "Assets/_Project/ScriptableObjects/SO_PlayerSettings.asset";
        public const string PrefabPath = "Assets/_Project/Prefabs/PF_Player.prefab";
        const string MaterialFolder = "Assets/_Project/Art/Materials";
        const string TestRangePath = "Assets/_Project/Scenes/TestRange.unity";

        [MenuItem("Tools/Where's Dave/Phase 1/Build Player Prefab + TestRange Rig")]
        public static void BuildAll()
        {
            var settings = GetOrCreateSettings();
            BuildPlayerPrefab(settings);
            AssetDatabase.SaveAssets(); // new assets must be on disk before OpenScene unloads unused objects
            BuildTestRange();
            AssetDatabase.SaveAssets();
            Debug.Log("[PlayerRigBuilder] PF_Player and TestRange rig built.");
        }

        public static PlayerSettings GetOrCreateSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<PlayerSettings>(SettingsPath);
            if (settings != null) return settings;
            settings = ScriptableObject.CreateInstance<PlayerSettings>();
            AssetDatabase.CreateAsset(settings, SettingsPath);
            AssetDatabase.SaveAssets();
            return settings;
        }

        public static Material GetOrCreateMaterial(string name, Color color)
        {
            if (!AssetDatabase.IsValidFolder(MaterialFolder))
                AssetDatabase.CreateFolder("Assets/_Project/Art", "Materials");
            string path = $"{MaterialFolder}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static GameObject BuildPlayerPrefab(PlayerSettings settings)
        {
            var playerMat = GetOrCreateMaterial("M_Greybox_Player", new Color(0.29f, 0.48f, 0.82f));
            var root = new GameObject("PF_Player") { tag = "Player" };

            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.3f;
            cc.skinWidth = 0.05f;

            root.AddComponent<PlayerInputReader>();
            var controller = root.AddComponent<PlayerController>();
            var so = new SerializedObject(controller);
            so.FindProperty("settings").objectReferenceValue = settings;
            so.ApplyModifiedPropertiesWithoutUndo();

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
            body.GetComponent<MeshRenderer>().sharedMaterial = playerMat;

            var nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
            nose.name = "FacingMarker";
            Object.DestroyImmediate(nose.GetComponent<Collider>());
            nose.transform.SetParent(root.transform, false);
            nose.transform.localPosition = new Vector3(0f, 1.45f, 0.33f);
            nose.transform.localScale = new Vector3(0.2f, 0.12f, 0.2f);
            nose.GetComponent<MeshRenderer>().sharedMaterial = playerMat;

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        static void BuildTestRange()
        {
            var scene = EditorSceneManager.OpenScene(TestRangePath, OpenSceneMode.Single);
            foreach (var name in new[] { "Ground", "Obstacles" })
            {
                var old = GameObject.Find(name);
                if (old != null) Object.DestroyImmediate(old);
            }

            var groundMat = GetOrCreateMaterial("M_Greybox_Ground", new Color(0.55f, 0.6f, 0.52f));
            var blockMat = GetOrCreateMaterial("M_Greybox_Block", new Color(0.78f, 0.74f, 0.66f));

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.isStatic = true;
            ground.transform.SetPositionAndRotation(new Vector3(0f, -0.5f, 0f), Quaternion.identity);
            ground.transform.localScale = new Vector3(60f, 1f, 60f);
            ground.GetComponent<MeshRenderer>().sharedMaterial = groundMat;

            // A few blocks, a step and a ramp so speed, collision and the camera can be felt.
            var obstacles = new GameObject("Obstacles") { isStatic = true };
            void Block(string n, Vector3 pos, Vector3 scale, Vector3 euler)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                b.name = n;
                b.isStatic = true;
                b.transform.SetParent(obstacles.transform, false);
                b.transform.SetPositionAndRotation(pos, Quaternion.Euler(euler));
                b.transform.localScale = scale;
                b.GetComponent<MeshRenderer>().sharedMaterial = blockMat;
            }
            Block("Wall_10m", new Vector3(0f, 1f, 12f), new Vector3(10f, 2f, 0.5f), Vector3.zero);
            Block("Box_A", new Vector3(-6f, 0.5f, 5f), new Vector3(1f, 1f, 1f), Vector3.zero);
            Block("Box_B", new Vector3(6f, 1f, 5f), new Vector3(2f, 2f, 2f), Vector3.zero);
            Block("Step_0.25m", new Vector3(-8f, 0.125f, -6f), new Vector3(3f, 0.25f, 3f), Vector3.zero);
            Block("Ramp_15deg", new Vector3(8f, 0.6f, -6f), new Vector3(3f, 0.2f, 6f), new Vector3(-15f, 0f, 0f));

            PlaceRig(scene, Vector3.zero, 0f);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        /// <summary>
        /// Puts PF_Player and the Cinemachine follow camera into an open scene (replacing old ones).
        /// Assets are loaded here, after any OpenScene call (debug.md Bug 2).
        /// </summary>
        public static GameObject PlaceRig(UnityEngine.SceneManagement.Scene scene, Vector3 position, float yaw)
        {
            var settings = AssetDatabase.LoadAssetAtPath<PlayerSettings>(SettingsPath);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (settings == null || prefab == null)
                throw new System.InvalidOperationException("Run 'Build Player Prefab + TestRange Rig' first (SO_PlayerSettings / PF_Player missing).");

            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "Player" || root.name == "PlayerFollowCamera") Object.DestroyImmediate(root);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            player.name = "Player";
            player.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));

            GameObject mainCam = null;
            foreach (var root in scene.GetRootGameObjects())
                if (root.CompareTag("MainCamera")) mainCam = root;
            if (mainCam == null)
            {
                mainCam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(mainCam, scene);
            }
            if (mainCam.GetComponent<CinemachineBrain>() == null) mainCam.AddComponent<CinemachineBrain>();

            var camGo = new GameObject("PlayerFollowCamera");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(camGo, scene);
            camGo.transform.SetPositionAndRotation(position + new Vector3(0f, 2.5f, -4f), Quaternion.identity);
            var vcam = camGo.AddComponent<CinemachineCamera>();
            vcam.Follow = player.transform;
            vcam.LookAt = player.transform;
            camGo.AddComponent<CinemachineOrbitalFollow>();
            camGo.AddComponent<CinemachineRotationComposer>();
            var deoccluder = camGo.AddComponent<CinemachineDeoccluder>();
            deoccluder.IgnoreTag = "Player";
            var camController = camGo.AddComponent<PlayerCameraController>();
            var so = new SerializedObject(camController);
            so.FindProperty("settings").objectReferenceValue = settings;
            so.FindProperty("input").objectReferenceValue = player.GetComponent<PlayerInputReader>();
            so.ApplyModifiedPropertiesWithoutUndo();
            return player;
        }
    }
}
