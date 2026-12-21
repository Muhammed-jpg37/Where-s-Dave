// AI-assisted: written with Claude (Opus 5.5): editor helper that joins simple shapes into one mesh. See Docs/prompt_log.md.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace WhereIsDave.EditorTools
{
    /// <summary>Joins cubes, cylinders and blobs into one mesh asset with one submesh per material.</summary>
    public sealed class LowPolyShape
    {
        const string AssetPath = "Assets/_Project/Art/ParkDecorMeshes.asset";
        readonly Dictionary<Material, List<CombineInstance>> parts = new();
        static Mesh blob;

        public LowPolyShape Box(Material material, Vector3 at, Vector3 size, Vector3 turn = default) =>
            Add(Resources.GetBuiltinResource<Mesh>("Cube.fbx"), material, at, size, turn);
        public LowPolyShape Tube(Material material, Vector3 at, Vector3 size, Vector3 turn = default) =>
            Add(Resources.GetBuiltinResource<Mesh>("Cylinder.fbx"), material, at, size, turn);
        public LowPolyShape Blob(Material material, Vector3 at, Vector3 size, Vector3 turn = default) =>
            Add(blob ? blob : blob = MakeBlob(10, 6), material, at, size, turn);

        LowPolyShape Add(Mesh mesh, Material material, Vector3 at, Vector3 size, Vector3 turn)
        {
            if (!parts.TryGetValue(material, out var list)) parts[material] = list = new();
            list.Add(new CombineInstance { mesh = mesh, transform = Matrix4x4.TRS(at, Quaternion.Euler(turn), size) });
            return this;
        }

        public Material[] Materials => parts.Keys.ToArray();

        /// <summary>Saves the mesh under its name; a second run updates the same asset.</summary>
        public Mesh Save(string name, bool lawnShading = false)
        {
            var layers = parts.Values.Select(list =>
            {
                var layer = new Mesh();
                layer.CombineMeshes(list.ToArray(), true);
                return new CombineInstance { mesh = layer, transform = Matrix4x4.identity };
            }).ToArray();
            var mesh = new Mesh();
            mesh.CombineMeshes(layers, false);
            // Thin blades shaded like the lawn, or they look like black sticks
            if (lawnShading) mesh.normals = Enumerable.Repeat(Vector3.up, mesh.vertexCount).ToArray();
            mesh.RecalculateBounds();
            foreach (var layer in layers) Object.DestroyImmediate(layer.mesh);
            mesh.name = name;
            var old = AssetDatabase.LoadAllAssetsAtPath(AssetPath).OfType<Mesh>().FirstOrDefault(m => m.name == name);
            if (old)
            {
                EditorUtility.CopySerialized(mesh, old);
                Object.DestroyImmediate(mesh);
                return old;
            }
            if (AssetDatabase.LoadMainAssetAtPath(AssetPath)) AssetDatabase.AddObjectToAsset(mesh, AssetPath);
            else AssetDatabase.CreateAsset(mesh, AssetPath);
            return mesh;
        }

        static Mesh MakeBlob(int around, int rows)
        {
            var points = new List<Vector3>();
            var faces = new List<int>();
            for (int y = 0; y <= rows; y++)
                for (int x = 0; x <= around; x++)
                {
                    float a = x * Mathf.PI * 2f / around, b = y * Mathf.PI / rows;
                    points.Add(new Vector3(Mathf.Cos(a) * Mathf.Sin(b), Mathf.Cos(b), Mathf.Sin(a) * Mathf.Sin(b)) * .5f);
                }
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < around; x++)
                {
                    int i = y * (around + 1) + x, j = i + around + 1;
                    faces.AddRange(new[] { i, i + 1, j, i + 1, j + 1, j });
                }
            return new Mesh
            {
                vertices = points.ToArray(), normals = points.Select(p => p.normalized).ToArray(),
                uv = new Vector2[points.Count], triangles = faces.ToArray()
            };
        }
    }
}
