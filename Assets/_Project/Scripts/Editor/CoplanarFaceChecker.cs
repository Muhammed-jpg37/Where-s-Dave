// AI-assisted: written with Claude (Opus 5.5): editor tool that finds flickering, overlapping faces. See Docs/prompt_log.md.
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// Finds z-fighting between greybox boxes: two axis-aligned cube renderers with a face on the same
    /// plane, facing the same way, overlapping by more than a sliver. Bottom faces resting on the
    /// ground (y ≈ 0) are skipped because the camera can never see them. Used by an EditMode test
    /// and by the menu item below (debug.md Bug 3).
    /// </summary>
    public static class CoplanarFaceChecker
    {
        public const float PlaneEpsilon = 0.001f;   // faces closer than this count as the same plane
        public const float MinOverlap = 0.005f;     // overlap needed on both face axes to be visible
        const float GroundY = 0.05f;

        public struct Issue
        {
            public string A, B, Face;
            public float Width, Height;
            public override string ToString() => $"{A} <-> {B}: {Face} overlap {Width:F2} x {Height:F2} m";
        }

        static readonly string[] AxisName = { "x", "y", "z" };

        public static List<Issue> Check(Scene scene)
        {
            var boxes = new List<(string name, Bounds b)>();
            foreach (var root in scene.GetRootGameObjects())
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                var r = mf.GetComponent<MeshRenderer>();
                if (r == null || !r.enabled || mf.sharedMesh == null || mf.sharedMesh.name != "Cube") continue;
                if (!IsAxisAligned(mf.transform.rotation)) continue;
                boxes.Add((Path(mf.transform), r.bounds));
            }

            var issues = new List<Issue>();
            for (int i = 0; i < boxes.Count; i++)
            for (int j = i + 1; j < boxes.Count; j++)
                Compare(boxes[i], boxes[j], issues);
            return issues;
        }

        static void Compare((string name, Bounds b) a, (string name, Bounds b) c, List<Issue> issues)
        {
            for (int axis = 0; axis < 3; axis++)
            for (int side = 0; side < 2; side++)
            {
                float pa = side == 0 ? a.b.min[axis] : a.b.max[axis];
                float pc = side == 0 ? c.b.min[axis] : c.b.max[axis];
                if (Mathf.Abs(pa - pc) > PlaneEpsilon) continue;
                if (axis == 1 && side == 0 && pa <= GroundY) continue; // bottom faces on the ground are never seen

                int u = (axis + 1) % 3, v = (axis + 2) % 3;
                float ou = Mathf.Min(a.b.max[u], c.b.max[u]) - Mathf.Max(a.b.min[u], c.b.min[u]);
                float ov = Mathf.Min(a.b.max[v], c.b.max[v]) - Mathf.Max(a.b.min[v], c.b.min[v]);
                if (ou > MinOverlap && ov > MinOverlap)
                    issues.Add(new Issue { A = a.name, B = c.name, Face = $"{(side == 0 ? "-" : "+")}{AxisName[axis]} at {pa:F2}", Width = ou, Height = ov });
            }
        }

        static bool IsAxisAligned(Quaternion q)
        {
            Vector3 f = q * Vector3.forward, up = q * Vector3.up;
            bool Aligned(Vector3 d) => Mathf.Abs(Mathf.Abs(d.x) + Mathf.Abs(d.y) + Mathf.Abs(d.z) - 1f) < 1e-3f &&
                                      (Mathf.Abs(d.x) > 0.999f || Mathf.Abs(d.y) > 0.999f || Mathf.Abs(d.z) > 0.999f);
            return Aligned(f) && Aligned(up);
        }

        static string Path(Transform t)
        {
            var sb = new StringBuilder(t.name);
            for (var p = t.parent; p != null; p = p.parent) sb.Insert(0, p.name + "/");
            return sb.ToString();
        }

        [MenuItem("Tools/Where's Dave/Check Coplanar Faces (open scenes)")]
        public static void CheckOpenScenes()
        {
            int total = 0;
            for (int s = 0; s < SceneManager.sceneCount; s++)
            {
                var scene = SceneManager.GetSceneAt(s);
                foreach (var issue in Check(scene)) { Debug.LogWarning($"[Coplanar] {scene.name}: {issue}"); total++; }
            }
            Debug.Log($"[Coplanar] {total} z-fighting face pair(s) found.");
        }
    }
}
