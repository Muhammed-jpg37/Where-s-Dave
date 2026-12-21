// AI-assisted: written with Claude (Opus 5.5): editor script that builds the hedges. See Docs/prompt_log.md.
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using WhereIsDave.Core;

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// Head-high hedges along both sides of the lane and around the gardens, so Dave can only be seen
    /// from close by. Every path keeps an opening. Rebuilds the hedges and bakes the NavMesh again.
    /// </summary>
    public static class ParkHedges
    {
        const string ScenePath = "Assets/_Project/Scenes/ParkNeighborhoodPrototype.unity";
        const string DataPath = "Assets/_Project/Scenes/ParkPrototypeNavMesh.asset";
        const float Height = 2.1f, Thickness = .8f;

        /// <summary>Openings where a path crosses the ring: x, z, half width.</summary>
        static readonly Vector3[] Openings =
        {
            new(-42, 1, 6.5f), new(-33, 17, 2.4f), new(-6, 31, 2.6f), new(13, 30, 1.9f), new(31, 22, 2.6f), new(42, 1, 5.5f),
            new(20.5f, -25.5f, 2.8f), new(-9, -28.5f, 3f), new(-28, -21.5f, 2.6f), new(-39.5f, -11, 3.4f),
            new(-31, -8, 3f), new(-5, 23.5f, 2.2f), new(16.5f, -19, 2.6f), new(33, 3, 2f), new(-18, 20, 1.6f), new(-14, -20, 1.6f), new(22, 18, 1.6f),
        };

        /// <summary>Straight garden and park hedges: from x, z to x, z.</summary>
        static readonly Vector4[] Lines =
        {
            // Behind the grocery (1)
            new(-20.5f, -34, -20.5f, -25), new(-31, -37.5f, -20.5f, -37.5f),
            // Wren's garden (2)
            new(38.5f, -41, 38.5f, -29), new(21.5f, -42, 29, -42), new(32.5f, -42, 38.5f, -42), new(21, -42, 21, -34),
            // Bench (3) and the park
            new(0, -11.5f, 11, -11.5f), new(-1, -2.8f, 8, -2.8f), new(13.5f, -9, 13.5f, -2),
            new(-16, 4, -7, 8), new(-13, -5, -5, -1.5f), new(1, 5, 1, 14), new(6, 9, 14, 11.5f), new(15.5f, 0, 22, 1.8f), new(-21.5f, 2, -15.5f, -2), new(-12, 9.5f, -5, 13.2f), new(-12, -10.2f, -4, -12.8f),
            // Isolde's balcony (4)
            new(-46.5f, 16, -46.5f, 28), new(-31, 21.5f, -31, 30),
            // Greenhouse (5)
            new(48.5f, 21, 48.5f, 35), new(34, 27.5f, 34, 36),
            // Between the gardens
            new(-24, 28.5f, -27, 42), new(-.5f, 32.5f, -.5f, 46), new(23, 28.5f, 25, 42), new(43.5f, -9, 57, -12),
            new(2, -31.5f, 2, -46), new(-47, 11, -60, 12.5f), new(-44, -20, -44, -32), new(46, 11.5f, 58, 14),
        };

        [MenuItem("Tools/Where's Dave/Build Park Hedges")]
        public static void Build()
        {
            EditorSceneManager.OpenScene(ScenePath);
            Rebuild(GameObject.Find("Park Neighborhood").transform);
        }

        /// <summary>Hedges, NavMesh and save for the open park scene (also the last step of ParkDecor).</summary>
        internal static void Rebuild(Transform level)
        {
            var scene = level.gameObject.scene;
            var old = level.Find("Hedges");
            if (old) Object.DestroyImmediate(old.gameObject);
            var root = new GameObject("Hedges").transform;
            root.SetParent(level, false);
            root.gameObject.AddComponent<NavMeshModifier>().overrideArea = true;
            root.GetComponent<NavMeshModifier>().area = NavMesh.GetAreaFromName("Not Walkable");
            var crown = level.Cast<Transform>().First(t => t.name == "Tree crown");
            var leaf = crown.GetComponent<MeshFilter>().sharedMesh;
            var green = crown.GetComponent<Renderer>().sharedMaterial;
            var random = new System.Random(7);

            Ring(new Vector2(42.2f, 30f), root, leaf, green, random);
            Ring(new Vector2(33.5f, 22.8f), root, leaf, green, random);
            foreach (var line in Lines) Hedge(new Vector3(line.x, 0, line.y), new Vector3(line.z, 0, line.w), root, leaf, green, random);

            Bake(level.GetComponent<NavMeshSurface>());
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        static void Ring(Vector2 radius, Transform root, Mesh leaf, Material green, System.Random random)
        {
            const int Steps = 720;
            Vector3 At(int i)
            {
                float a = i * Mathf.PI * 2f / Steps;
                return new Vector3(Mathf.Cos(a) * radius.x, 0, 1 + Mathf.Sin(a) * radius.y);
            }
            bool Open(Vector3 p) => Openings.Any(o => new Vector2(p.x - o.x, p.z - o.y).magnitude < o.z);
            int first = Enumerable.Range(0, Steps).First(i => Open(At(i)));
            Vector3? from = null;
            Vector3 last = At(first);
            for (int k = 1; k <= Steps; k++)
            {
                var point = At(first + k);
                if (Open(point))
                {
                    if (from.HasValue) Hedge(from.Value, last, root, leaf, green, random);
                    from = null;
                }
                else
                {
                    from ??= point;
                    if ((point - from.Value).magnitude > 4f) { Hedge(from.Value, point, root, leaf, green, random); from = point; }
                }
                last = point;
            }
        }

        static void Hedge(Vector3 from, Vector3 to, Transform root, Mesh leaf, Material green, System.Random random)
        {
            float length = (to - from).magnitude;
            if (length < .8f) return;
            var hedge = new GameObject("Hedge").transform;
            hedge.SetParent(root, false);
            hedge.SetPositionAndRotation((from + to) * .5f, Quaternion.LookRotation(to - from));
            var box = hedge.gameObject.AddComponent<BoxCollider>();
            box.center = Vector3.up * Height * .5f;
            box.size = new Vector3(Thickness, Height, length + .3f);
            int count = Mathf.Max(1, Mathf.RoundToInt(length / .95f));
            float Vary(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
            for (int i = 0; i < count; i++)
            {
                var bush = new GameObject("Bush").transform;
                bush.SetParent(hedge, false);
                float along = ((i + .5f) / count - .5f) * length;
                float tall = Height * Vary(1f, 1.14f);
                bush.localPosition = new Vector3(Vary(-.05f, .05f), tall * .44f, along);
                bush.localRotation = Quaternion.Euler(0, Vary(0, 360), 0);
                var size = leaf.bounds.size;
                bush.localScale = new Vector3(Vary(1.35f, 1.6f) / size.x, tall * 1.12f / size.y, Vary(1.35f, 1.6f) / size.z);
                bush.gameObject.AddComponent<MeshFilter>().sharedMesh = leaf;
                bush.gameObject.AddComponent<MeshRenderer>().sharedMaterial = green;
            }
            foreach (var t in hedge.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
        }

        static void Bake(NavMeshSurface surface)
        {
            surface.BuildNavMesh();
            var data = surface.navMeshData;
            var asset = AssetDatabase.LoadAssetAtPath<NavMeshData>(DataPath);
            surface.RemoveData();
            EditorUtility.CopySerialized(data, asset);
            surface.navMeshData = asset;
            surface.AddData();
            EditorUtility.SetDirty(asset);
        }
    }
}
