// AI-assisted: written with Claude (Opus 5.5), reviewed by the team. See Docs/prompt_log.md.
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using WhereIsDave.AI;
using WhereIsDave.Core;

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// Phase 2, repeatable from the menu: builds the 80 × 80 m greybox neighborhood from the
    /// GDD sketch (section 7), the five SO_Stop assets + StopMarkers, level anchors, the
    /// "Dave" NavMesh agent type, bakes the NavMesh and places the player rig.
    /// Coordinates are documented in Docs/level-design.md (x = east, z = north, street on z = 0).
    /// </summary>
    public static class NeighborhoodBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Neighborhood.unity";
        public const string StopFolder = "Assets/_Project/ScriptableObjects/Stops";
        public const string NavMeshDataPath = "Assets/_Project/Scenes/Neighborhood_NavMesh.asset";
        public const string DaveAgentName = "Dave";

        // Cat-sized NavMesh agent (project settings, not gameplay tuning).
        const float DaveRadius = 0.25f, DaveHeight = 0.5f, DaveSlope = 40f, DaveClimb = 0.3f;

        static Transform s_parent;
        static Material s_mat;

        struct StopSpec
        {
            public string file, id, name; public int number; public NeedWeights w; public DaveActivity act; public string[] knownBy; public Vector3 pos;
            public StopSpec(string file, string id, string name, int number, NeedWeights w, DaveActivity act, string[] knownBy, Vector3 pos)
            { this.file = file; this.id = id; this.name = name; this.number = number; this.w = w; this.act = act; this.knownBy = knownBy; this.pos = pos; }
        }

        // GDD 5.1 table: weights (hunger, sleep, curiosity, sociability), who knows it; positions from the GDD 7 sketch.
        static readonly StopSpec[] Stops =
        {
            new StopSpec("SO_Stop_1_BehindGrocery", "grocery", "Behind the grocery", 1, new NeedWeights(0.8f, 0f, 0.2f, 0f), DaveActivity.Eat, new[] { "bram" }, new Vector3(0f, 0f, -24f)),
            new StopSpec("SO_Stop_2_WrensGarden", "wren_garden", "Wren's garden", 2, new NeedWeights(0f, 0f, 0.5f, 0.7f), DaveActivity.Play, new[] { "wren" }, new Vector3(27f, 0f, -30f)),
            new StopSpec("SO_Stop_3_ParkBench", "park_bench", "Park bench", 3, new NeedWeights(0f, 0.6f, 0f, 0.2f), DaveActivity.Sleep, new[] { "isolde" }, new Vector3(-22f, 0f, 23f)),
            new StopSpec("SO_Stop_4_UnderBalcony", "isolde_balcony", "Under Isolde's balcony", 4, new NeedWeights(0.6f, 0f, 0f, 0.4f), DaveActivity.Eat, new[] { "isolde" }, new Vector3(7f, 0f, 22.8f)),
            new StopSpec("SO_Stop_5_Greenhouse", "greenhouse", "Sir Aleric's greenhouse", 5, new NeedWeights(0f, 0.9f, 0f, 0.5f), DaveActivity.Sleep, new[] { "aleric" }, new Vector3(31f, 0f, 22f)),
        };

        [MenuItem("Tools/Where's Dave/Phase 2/Build Neighborhood Greybox + NavMesh")]
        public static void BuildAll()
        {
            var stops = CreateStopAssets();
            int daveAgent = EnsureDaveAgentType();
            AssetDatabase.SaveAssets(); // must be on disk before OpenScene (debug.md Bug 2)

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            foreach (var root in scene.GetRootGameObjects())
                if (root.name == "Level" || root.name == "Stops" || root.name == "Anchors") Object.DestroyImmediate(root);

            var level = new GameObject("Level");
            BuildGreybox(level.transform);
            BuildStopMarkers(stops);
            BuildAnchors();
            BakeNavMesh(level, daveAgent);

            var start = LevelAnchor.Find(LevelAnchorType.PlayerStart).transform;
            PlayerRigBuilder.PlaceRig(scene, start.position, start.eulerAngles.y);

            var sun = GameObject.Find("Directional Light");
            if (sun != null) sun.transform.SetPositionAndRotation(new Vector3(0f, 20f, 0f), Quaternion.Euler(50f, -30f, 0f));
            GameSystemsBuilder.RewireIfPresent(scene); // new player rig → re-link GameManager input (Phase 4)

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[NeighborhoodBuilder] Neighborhood greybox, stops and NavMesh built.");
        }

        // ---------- data ----------

        static StopDefinition[] CreateStopAssets()
        {
            if (!AssetDatabase.IsValidFolder(StopFolder)) AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects", "Stops");
            var result = new StopDefinition[Stops.Length];
            for (int i = 0; i < Stops.Length; i++)
            {
                var spec = Stops[i];
                string path = $"{StopFolder}/{spec.file}.asset";
                var so = AssetDatabase.LoadAssetAtPath<StopDefinition>(path);
                if (so == null)
                {
                    // Only new assets get the GDD values; existing ones keep any balance changes made in the inspector.
                    so = ScriptableObject.CreateInstance<StopDefinition>();
                    so.stopId = spec.id; so.displayName = spec.name; so.mapNumber = spec.number;
                    so.needWeights = spec.w; so.activity = spec.act; so.knownByNeighborIds = spec.knownBy;
                    AssetDatabase.CreateAsset(so, path);
                }
                result[i] = so;
            }
            return result;
        }

        /// <summary>Adds a cat-sized "Dave" agent type to the NavMesh project settings if it is missing; returns its id.</summary>
        public static int EnsureDaveAgentType()
        {
            int existing = FindDaveAgentTypeId();
            if (existing != -1) return existing;

            var settingsAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset")[0];
            var so = new SerializedObject(settingsAsset);
            var settings = so.FindProperty("m_Settings");
            var names = so.FindProperty("m_SettingNames");
            int index = settings.arraySize;
            settings.InsertArrayElementAtIndex(index);
            names.InsertArrayElementAtIndex(index);

            int id;
            do { id = Random.Range(1, int.MaxValue); } while (NavMesh.GetSettingsByID(id).agentTypeID == id);
            var e = settings.GetArrayElementAtIndex(index);
            e.FindPropertyRelative("agentTypeID").intValue = id;
            e.FindPropertyRelative("agentRadius").floatValue = DaveRadius;
            e.FindPropertyRelative("agentHeight").floatValue = DaveHeight;
            e.FindPropertyRelative("agentSlope").floatValue = DaveSlope;
            e.FindPropertyRelative("agentClimb").floatValue = DaveClimb;
            e.FindPropertyRelative("minRegionArea").floatValue = 1f;
            e.FindPropertyRelative("manualCellSize").intValue = 0;
            e.FindPropertyRelative("manualTileSize").intValue = 0;
            names.GetArrayElementAtIndex(index).stringValue = DaveAgentName;
            so.FindProperty("m_LastAgentTypeID").intValue = id;
            so.ApplyModifiedPropertiesWithoutUndo();
            return id;
        }

        public static int FindDaveAgentTypeId()
        {
            for (int i = 0; i < NavMesh.GetSettingsCount(); i++)
            {
                int id = NavMesh.GetSettingsByIndex(i).agentTypeID;
                if (NavMesh.GetSettingsNameFromID(id) == DaveAgentName) return id;
            }
            return -1;
        }

        // ---------- greybox ----------

        static GameObject Box(string name, Vector3 center, Vector3 size, float yaw = 0f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.isStatic = true;
            go.transform.SetParent(s_parent, false);
            go.transform.SetPositionAndRotation(center, Quaternion.Euler(0f, yaw, 0f));
            go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = s_mat;
            return go;
        }

        /// <summary>Box from min/max corners on the ground plane: x0..x1, z0..z1, y from yBottom with height h.</summary>
        static GameObject Rect(string name, float x0, float x1, float z0, float z1, float yBottom, float h) =>
            Box(name, new Vector3((x0 + x1) * 0.5f, yBottom + h * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, h, z1 - z0));

        static Transform Group(Transform parent, string name)
        {
            var g = new GameObject(name) { isStatic = true };
            g.transform.SetParent(parent, false);
            return g.transform;
        }

        static Material Mat(string name, Color c) => PlayerRigBuilder.GetOrCreateMaterial(name, c);

        static void Tree(float x, float z)
        {
            s_mat = Mat("M_Greybox_Trunk", new Color(0.45f, 0.33f, 0.22f));
            var trunk = Box("Trunk", new Vector3(x, 1.5f, z), new Vector3(0.5f, 3f, 0.5f));
            s_mat = Mat("M_Greybox_Leaves", new Color(0.32f, 0.55f, 0.3f));
            var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Crown";
            crown.isStatic = true;
            crown.transform.SetParent(trunk.transform.parent, false);
            crown.transform.SetPositionAndRotation(new Vector3(x, 4f, z), Quaternion.identity);
            crown.transform.localScale = new Vector3(3.5f, 3f, 3.5f);
            crown.GetComponent<MeshRenderer>().sharedMaterial = s_mat;
        }

        static void BuildGreybox(Transform level)
        {
            var hedge = Mat("M_Greybox_Hedge", new Color(0.25f, 0.42f, 0.25f));

            // Ground, street, sidewalks, outer hedge (80 × 80 m, centre at the origin).
            s_parent = Group(level, "Ground");
            s_mat = Mat("M_Greybox_Ground", new Color(0.55f, 0.6f, 0.52f)); Rect("Grass", -40f, 40f, -40f, 40f, -1f, 1f);
            s_mat = Mat("M_Greybox_Street", new Color(0.35f, 0.35f, 0.37f)); Rect("Street", -40f, 40f, -4f, 4f, 0f, 0.02f);
            s_mat = Mat("M_Greybox_Sidewalk", new Color(0.75f, 0.73f, 0.68f));
            Rect("Sidewalk_N", -40f, 40f, 4f, 6f, 0f, 0.1f);
            Rect("Sidewalk_S", -40f, 40f, -6f, -4f, 0f, 0.1f);
            s_mat = hedge;
            Rect("Border_N", -41f, 41f, 40f, 41f, 0f, 1.5f);
            Rect("Border_S", -41f, 41f, -41f, -40f, 0f, 1.5f);
            Rect("Border_W", -41f, -40f, -40f, 40f, 0f, 1.5f);
            Rect("Border_E", 40f, 41f, -40f, 40f, 0f, 1.5f);

            // North-west: park with the bench (stop 3).
            s_parent = Group(level, "Park");
            s_mat = Mat("M_Greybox_ParkGrass", new Color(0.48f, 0.66f, 0.42f)); Rect("ParkLawn", -38f, -6f, 8f, 38f, 0f, 0.04f);
            s_mat = hedge;
            Rect("Hedge_S_West", -38f, -26f, 7f, 8f, 0f, 0.8f);
            Rect("Hedge_S_East", -18f, -6f, 7f, 8f, 0f, 0.8f);
            Rect("Hedge_E", -6f, -5f, 14f, 38f, 0f, 0.8f);
            s_mat = Mat("M_Greybox_Wood", new Color(0.6f, 0.45f, 0.3f));
            Rect("Bench_Seat", -23f, -21f, 23.6f, 24.2f, 0f, 0.45f);
            Rect("Bench_Back", -23f, -21f, 24.2f, 24.35f, 0.45f, 0.5f);
            Tree(-32f, 30f); Tree(-12f, 32f); Tree(-31f, 14f); Tree(-13f, 17f);

            // North-middle: Isolde's house with the street-side balcony (stop 4 under it).
            s_parent = Group(level, "IsoldeHouse");
            s_mat = Mat("M_Greybox_House_Isolde", new Color(0.85f, 0.7f, 0.75f)); Rect("House", 0f, 14f, 24f, 34f, 0f, 7f);
            s_mat = Mat("M_Greybox_Roof", new Color(0.55f, 0.3f, 0.25f)); Rect("Roof", -0.5f, 14.5f, 23.5f, 34.5f, 7f, 0.4f);
            s_mat = Mat("M_Greybox_Wood", new Color(0.6f, 0.45f, 0.3f));
            Rect("Balcony", 3f, 11f, 22f, 24f, 3.4f, 0.2f);
            Rect("Balcony_Rail", 3f, 11f, 22f, 22.1f, 3.6f, 0.8f);

            // North-east: Sir Aleric's house and back garden with the greenhouse (stop 5), reached through the garden gate.
            s_parent = Group(level, "AlericGarden");
            s_mat = Mat("M_Greybox_House_Aleric", new Color(0.7f, 0.75f, 0.85f)); Rect("House", 24f, 36f, 32f, 38f, 0f, 6f);
            s_mat = Mat("M_Greybox_Roof", new Color(0.55f, 0.3f, 0.25f)); Rect("Roof", 23.5f, 36.5f, 31.5f, 38.5f, 6f, 0.4f);
            s_mat = hedge;
            Rect("Hedge_W", 20f, 21f, 10f, 40f, 0f, 1.5f);
            Rect("Hedge_S_West", 21f, 21.7f, 10f, 11f, 0f, 1.5f); // butts against Hedge_W, no overlap (debug.md Bug 3)
            Rect("Hedge_S_East", 25.3f, 40f, 10f, 11f, 0f, 1.5f);
            s_mat = Mat("M_Greybox_Wood", new Color(0.6f, 0.45f, 0.3f));
            Rect("Gate_PostW", 21.7f, 22f, 9.9f, 11.1f, 0f, 2.2f); // posts stand proud of the hedge (Bug 3)
            Rect("Gate_PostE", 25f, 25.3f, 9.9f, 11.1f, 0f, 2.2f);
            Rect("Gate_Beam", 21.7f, 25.3f, 10.4f, 10.6f, 2.2f, 0.2f);
            s_mat = Mat("M_Greybox_Path", new Color(0.7f, 0.66f, 0.58f)); Rect("GardenPath", 22.5f, 24.5f, 11f, 17f, 0f, 0.03f);
            s_mat = Mat("M_Greybox_Glass", new Color(0.78f, 0.9f, 0.92f));
            Rect("Greenhouse_N", 26f, 36f, 25.9f, 26f, 0f, 3.5f);
            Rect("Greenhouse_W", 26f, 26.1f, 18.1f, 25.9f, 0f, 3.5f);
            Rect("Greenhouse_E", 35.9f, 36f, 18.1f, 25.9f, 0f, 3.5f);
            Rect("Greenhouse_S_West", 26f, 30f, 18f, 18.1f, 0f, 3.5f);
            Rect("Greenhouse_S_East", 32f, 36f, 18f, 18.1f, 0f, 3.5f);
            Rect("Greenhouse_S_OverDoor", 30f, 32f, 18f, 18.1f, 2.4f, 1.1f);
            Rect("Greenhouse_Roof", 26f, 36f, 18f, 26f, 3.5f, 0.1f);

            // South: Kaelen's house (start), grocery (stop 1 behind it), Wren's house and garden (stop 2).
            s_parent = Group(level, "KaelenHouse");
            s_mat = Mat("M_Greybox_House_Kaelen", new Color(0.95f, 0.85f, 0.6f)); Rect("House", -36f, -22f, -20f, -10f, 0f, 6f);
            s_mat = Mat("M_Greybox_Roof", new Color(0.55f, 0.3f, 0.25f)); Rect("Roof", -36.5f, -21.5f, -20.5f, -9.5f, 6f, 0.4f);
            s_mat = Mat("M_Greybox_Wood", new Color(0.6f, 0.45f, 0.3f)); Rect("Door", -30f, -28f, -10f, -9.9f, 0f, 2.2f);

            s_parent = Group(level, "Grocery");
            s_mat = Mat("M_Greybox_Grocery", new Color(0.7f, 0.85f, 0.65f)); Rect("Shop", -8f, 8f, -20f, -10f, 0f, 5f);
            s_mat = Mat("M_Greybox_Awning", new Color(0.85f, 0.35f, 0.3f)); Rect("Awning", -8f, 8f, -10f, -8f, 3f, 0.2f);
            s_mat = Mat("M_Greybox_Block", new Color(0.78f, 0.74f, 0.66f));
            Rect("Counter", -2f, 2f, -9.5f, -8.8f, 0f, 1f);
            Rect("Dumpster", -5f, -2f, -23.5f, -22f, 0f, 1.5f);
            Rect("Crate_A", 2.5f, 3.5f, -22.5f, -21.5f, 0f, 1f);
            Rect("Crate_B", 3.8f, 4.8f, -23.8f, -22.8f, 0f, 1f);

            s_parent = Group(level, "WrenHouse");
            s_mat = Mat("M_Greybox_House_Wren", new Color(0.65f, 0.8f, 0.95f)); Rect("House", 20f, 34f, -20f, -10f, 0f, 6f);
            s_mat = Mat("M_Greybox_Roof", new Color(0.55f, 0.3f, 0.25f)); Rect("Roof", 19.5f, 34.5f, -20.5f, -9.5f, 6f, 0.4f);
            s_mat = Mat("M_Greybox_Wood", new Color(0.6f, 0.45f, 0.3f));
            Rect("Fence_N_West", 18f, 19f, -24.1f, -24f, 0f, 1f);
            Rect("Fence_N_East", 23f, 36f, -24.1f, -24f, 0f, 1f);
            Rect("Fence_W", 18f, 18.1f, -37.9f, -24.1f, 0f, 1f);
            Rect("Fence_E", 35.9f, 36f, -37.9f, -24.1f, 0f, 1f);
            Rect("Fence_S", 18f, 36f, -38f, -37.9f, 0f, 1f);
            s_mat = Mat("M_Greybox_Sand", new Color(0.9f, 0.82f, 0.6f)); Rect("Sandbox", 29f, 32f, -34f, -31f, 0f, 0.3f);
            Tree(21f, -35f);
        }

        // ---------- stops, anchors, navmesh ----------

        static void BuildStopMarkers(StopDefinition[] stops)
        {
            var root = new GameObject("Stops");
            for (int i = 0; i < Stops.Length; i++)
            {
                var go = new GameObject($"Stop_{Stops[i].number}_{Stops[i].id}");
                go.transform.SetParent(root.transform, false);
                go.transform.SetPositionAndRotation(Stops[i].pos, Quaternion.identity);
                go.AddComponent<StopMarker>().SetDefinition(stops[i]);
            }
        }

        static void BuildAnchors()
        {
            var root = new GameObject("Anchors");
            void Anchor(LevelAnchorType type, Vector3 pos, float yaw)
            {
                var go = new GameObject(type.ToString());
                go.transform.SetParent(root.transform, false);
                go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
                go.AddComponent<LevelAnchor>().SetType(type);
            }
            Anchor(LevelAnchorType.PlayerStart, new Vector3(-29f, 0.1f, -5f), 90f);   // sidewalk in front of Kaelen's house, looking down the street
            Anchor(LevelAnchorType.KaelenDoor, new Vector3(-29f, 0f, -8.5f), 0f);
            Anchor(LevelAnchorType.GardenGate, new Vector3(23.5f, 0f, 10.5f), 0f);
        }

        static void BakeNavMesh(GameObject level, int agentTypeId)
        {
            var surface = level.AddComponent<NavMeshSurface>();
            surface.agentTypeID = agentTypeId;
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            DaveRoutes.Layout(level);
            surface.BuildNavMesh();

            var data = surface.navMeshData;
            var old = AssetDatabase.LoadAssetAtPath<NavMeshData>(NavMeshDataPath);
            if (old != null) AssetDatabase.DeleteAsset(NavMeshDataPath);
            AssetDatabase.CreateAsset(data, NavMeshDataPath);
            surface.navMeshData = data;
            EditorUtility.SetDirty(surface);
        }
    }
}
