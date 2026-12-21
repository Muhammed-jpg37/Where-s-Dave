// AI-assisted: written with Claude (Opus 5.5): editor script that builds fences, flowers, signs and other props. See Docs/prompt_log.md.
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using WhereIsDave.AI;
using WhereIsDave.Core;

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// Dresses the park: Kaelen's door on the park side, name boards instead of numbered marks, fences, flowers,
    /// lamps, benches, mailboxes and the kittens in the greenhouse. Safe to run again: it replaces its own objects.
    /// </summary>
    public static class ParkDecor
    {
        /// <summary>x, z, turn of the name boards beside the stops.</summary>
        static readonly (Vector3 at, string text)[] Boards =
        {
            (new(-24.6f, -26.4f, 0), "Bram's Grocery"), (new(30.4f, -39.8f, 0), "Wren's Garden"), (new(5.2f, -4.6f, 0), "Park Bench"),
            (new(-41.8f, 19.2f, 0), "Isolde's Balcony"), (new(43.4f, 25.6f, 0), "Aleric's Greenhouse"), (new(-45.2f, -6.6f, 0), "Kaelen"),
        };
        /// <summary>Fences: from x, z to x, z.</summary>
        static readonly Vector4[] Fences =
        {
            new(-53, -5.8f, -50.2f, -5.8f), new(-46.6f, -5.8f, -41.6f, -5.8f), new(-53, 6, -53, -5.8f),
            new(22.4f, -35.1f, 26, -35.1f), new(-46, 13.6f, -41.2f, 13.6f), new(-20, 30.4f, -11.5f, 30.4f),
            new(50.4f, -2.5f, 50.4f, 6.5f), new(7.2f, 31.5f, 7.2f, 38), new(-38.5f, -25.5f, -38.5f, -34),
        };
        // x, z, turn
        static readonly Vector3[] Benches = { new(-35.6f, 9.6f, 118), new(36, -7.6f, 285), new(3.5f, -27.3f, 0), new(-3, 27.9f, 180) };
        static readonly Vector3[] Mailboxes = { new(-50.4f, -6.7f, 180), new(-34, 16.2f, 100), new(28.9f, -26.2f, 330), new(37.3f, 2.8f, 256), new(11.6f, 26, 180), new(-26.4f, -20.4f, 32) };
        static readonly Vector3[] Crates = { new(-23.4f, -29.2f, 12), new(-23.2f, -28, -8), new(-24.4f, -30.6f, 40) };

        static Transform root;

        static Material Paint(string name, float r, float g, float b)
        {
            var paint = PlayerRigBuilder.GetOrCreateMaterial("M_Decor_" + name, new Color(r, g, b));
            paint.SetFloat("_Smoothness", .12f);
            return paint;
        }

        static GameObject Put(string name, Mesh mesh, Material[] materials, Vector3 at, float turn, Vector3? box = null)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0, turn, 0));
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterials = materials;
            if (box.HasValue)
            {
                var solid = go.AddComponent<BoxCollider>();
                solid.size = box.Value;
                solid.center = Vector3.up * box.Value.y * .5f;
            }
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
            return go;
        }

        [MenuItem("Tools/Where's Dave/Build Park Decor")]
        public static void Build()
        {
            var level = GameObject.Find("Park Neighborhood").transform;
            var old = level.Find("Decor");
            if (old) Object.DestroyImmediate(old.gameObject);
            foreach (var t in Object.FindObjectsByType<Transform>().Where(t => t.name is "Stop decal" or "Stop number" or "Blue start marker").ToArray())
                Object.DestroyImmediate(t.gameObject);
            TurnHome(level);

            root = new GameObject("Decor").transform;
            root.SetParent(level, false);
            var modifier = root.gameObject.AddComponent<NavMeshModifier>();
            modifier.overrideArea = true;
            modifier.area = NavMesh.GetAreaFromName("Not Walkable");

            Material wood = Paint("Wood", .55f, .36f, .22f), white = Paint("Fence", .96f, .93f, .86f), leaf = Paint("Leaf", .25f, .50f, .27f),
                metal = Paint("Metal", .17f, .23f, .24f), red = Paint("Red", .78f, .22f, .17f), cream = Paint("Cream", .99f, .92f, .74f),
                yellow = Paint("Yellow", .99f, .76f, .27f), pink = Paint("Pink", .95f, .55f, .62f), violet = Paint("Violet", .60f, .50f, .85f),
                orange = Paint("Orange", .95f, .60f, .29f), dark = Paint("Dark", .24f, .14f, .10f), glow = Paint("Lamp", 1f, .86f, .55f), blanket = Paint("Blanket", .47f, .66f, .76f);
            glow.EnableKeyword("_EMISSION");
            glow.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            glow.SetColor("_EmissionColor", new Color(1f, .72f, .35f) * .9f);

            // Picket fence, about two metres per piece
            var fence = new LowPolyShape();
            for (int i = 0; i < 6; i++)
            {
                float x = -1f + (i + .5f) / 3f;
                fence.Box(white, new(x, .42f, 0), new(.14f, .74f, .05f)).Box(white, new(x, .79f, 0), new(.10f, .10f, .048f), new(0, 0, 45));
            }
            fence.Box(white, new(0, .28f, -.05f), new(2f, .09f, .05f)).Box(white, new(0, .60f, -.05f), new(2f, .09f, .05f));
            var fenceMesh = fence.Save("Fence");
            foreach (var run in Fences)
            {
                Vector3 from = new(run.x, 0, run.y), to = new(run.z, 0, run.w);
                float length = (to - from).magnitude;
                int pieces = Mathf.Max(1, Mathf.RoundToInt(length / 2f));
                float turn = Quaternion.LookRotation(to - from).eulerAngles.y - 90f;
                for (int i = 0; i < pieces; i++)
                {
                    var piece = Put("Fence", fenceMesh, fence.Materials, Vector3.Lerp(from, to, (i + .5f) / pieces), turn, new Vector3(2f, .85f, .16f));
                    piece.transform.localScale = new Vector3(length / pieces / 2f, 1, 1);
                }
            }

            var bench = new LowPolyShape();
            for (int i = 0; i < 3; i++) bench.Box(wood, new(0, .46f, -.18f + i * .18f), new(1.9f, .06f, .15f));
            for (int i = 0; i < 2; i++) bench.Box(wood, new(0, .68f + i * .2f, -.31f - i * .04f), new(1.9f, .15f, .05f), new(-10, 0, 0));
            foreach (int side in new[] { -1, 1 })
                bench.Box(metal, new(.8f * side, .22f, 0), new(.07f, .44f, .5f)).Box(metal, new(.8f * side, .66f, -.34f), new(.07f, .5f, .05f), new(-10, 0, 0));
            var benchMesh = bench.Save("Bench");
            foreach (var b in Benches) Put("Garden bench", benchMesh, bench.Materials, new(b.x, 0, b.y), b.z, new Vector3(1.9f, .95f, .7f));

            var mail = new LowPolyShape().Box(wood, new(0, .5f, 0), new(.1f, 1f, .1f)).Box(red, new(0, 1.12f, .02f), new(.28f, .26f, .44f))
                .Tube(red, new(0, 1.25f, .02f), new(.28f, .22f, .28f), new(90, 0, 0)).Box(yellow, new(.16f, 1.3f, -.06f), new(.02f, .24f, .05f));
            var mailMesh = mail.Save("Mailbox");
            foreach (var m in Mailboxes) Put("Mailbox", mailMesh, mail.Materials, new(m.x, 0, m.y), m.z, new Vector3(.3f, 1.4f, .4f));

            var crate = new LowPolyShape();
            for (int i = 0; i < 3; i++)
            {
                float y = .1f + i * .17f;
                crate.Box(wood, new(0, y, .36f), new(.9f, .13f, .05f)).Box(wood, new(0, y, -.36f), new(.9f, .13f, .05f))
                    .Box(wood, new(.44f, y, 0), new(.05f, .13f, .7f)).Box(wood, new(-.44f, y, 0), new(.05f, .13f, .7f));
            }
            for (int i = 0; i < 8; i++)
                crate.Blob(i % 3 == 0 ? orange : i % 3 == 1 ? red : yellow, new(-.28f + i % 4 * .19f, .5f, i < 4 ? -.15f : .13f), Vector3.one * .23f);
            var crateMesh = crate.Save("Crate");
            foreach (var c in Crates) Put("Fruit crate", crateMesh, crate.Materials, new(c.x, 0, c.y), c.z, new Vector3(.95f, .6f, .77f));

            // Lamps along the lane
            var lamp = new LowPolyShape().Tube(metal, new(0, 1.35f, 0), new(.09f, 1.35f, .09f)).Tube(metal, new(0, .1f, 0), new(.26f, .1f, .26f))
                .Box(glow, new(0, 2.85f, 0), new(.24f, .32f, .24f)).Box(metal, new(0, 3.05f, 0), new(.36f, .07f, .36f)).Box(metal, new(0, 2.67f, 0), new(.3f, .05f, .3f));
            var lampMesh = lamp.Save("Lamp");
            for (int i = 0; i < 12; i++)
            {
                float a = (i * 30f + 8f) * Mathf.Deg2Rad;
                Vector3 spot = new(Mathf.Cos(a) * 40.8f, 0, 1 + Mathf.Sin(a) * 28.6f);
                if (!Physics.CheckSphere(spot + Vector3.up, .5f)) Put("Lamp", lampMesh, lamp.Materials, spot, 0, new Vector3(.2f, 3f, .2f));
            }

            var board = new LowPolyShape().Box(wood, new(-.75f, .7f, 0), new(.1f, 1.4f, .1f)).Box(wood, new(.75f, .7f, 0), new(.1f, 1.4f, .1f))
                .Box(cream, new(0, 1.12f, 0), new(2.1f, .46f, .13f)).Box(wood, new(0, 1.39f, 0), new(2.3f, .08f, .2f));
            var boardMesh = board.Save("Name board");
            foreach (var (at, text) in Boards)
            {
                var sign = Put("Name board", boardMesh, board.Materials, new(at.x, 0, at.y), at.z, new Vector3(1.7f, 1.4f, .14f));
                foreach (int side in new[] { -1, 1 })
                    Write(sign.transform, text, new(0, 1.12f, -.075f * side), side > 0 ? 0 : 180, Mathf.Min(.065f, .82f / text.Length), dark.GetColor("_BaseColor").linear);
            }

            Bicycle(red, metal, dark);
            TeaTable(white, cream, orange);
            ParkKittens.Build(level, wood, orange, cream, dark, pink, blanket);
            Garden(level, leaf, new[] { yellow, pink, violet, cream, red });
            ParkHedges.Rebuild(level);
        }

        /// <summary>Kaelen's house looks at the lane: door, step, sign, garden path, anchors and player start.</summary>
        static void TurnHome(Transform level)
        {
            var home = ParkLayout.Home;
            level.Find("Kaelen's house").SetPositionAndRotation(new Vector3(-46, 0, 2), Quaternion.identity);
            var made = level.Find("Gameplay geometry");
            made.Find("Kaelen doorstep").SetPositionAndRotation(new Vector3(home.x, .04f, -1.95f), Quaternion.identity);
            var sign = made.Find("Kaelen sign");
            if (sign) Object.DestroyImmediate(sign.gameObject); // a name board stands at her fence now
            var path = level.Find("West cottage path");
            path.SetPositionAndRotation(new Vector3(home.x, path.position.y, -7.7f), Quaternion.identity);
            path.localScale = new Vector3(path.localScale.x, path.localScale.y, 9.8f);
            foreach (var anchor in Object.FindObjectsByType<LevelAnchor>())
                anchor.transform.position = anchor.name == nameof(LevelAnchorType.KaelenDoor) ? home : ParkLayout.Start;
            var player = GameObject.Find("Player").transform;
            var view = GameObject.Find("PlayerFollowCamera").transform;
            player.SetPositionAndRotation(ParkLayout.Start + Vector3.up * .1f, Quaternion.Euler(0, 10, 0));
            view.position = player.position + new Vector3(-.7f, 2.5f, -4f);
        }

        static void Write(Transform parent, string words, Vector3 at, float turn, float size, Color ink)
        {
            var text = new GameObject("Text").AddComponent<TextMesh>();
            text.transform.SetParent(parent, false);
            text.transform.localPosition = at;
            text.transform.localRotation = Quaternion.Euler(0, turn, 0);
            text.text = words;
            text.color = ink;
            text.anchor = TextAnchor.MiddleCenter;
            text.fontSize = 48;
            text.fontStyle = FontStyle.Bold;
            text.characterSize = size;
            text.gameObject.AddComponent<WorldLabel>().Configure(Shader.Find("WhereIsDave/World Text"));
        }

        static void Bicycle(Material frame, Material metal, Material tyre)
        {
            var bike = new LowPolyShape();
            foreach (int side in new[] { -1, 1 })
            {
                var hub = new Vector3(.42f * side, .27f, 0);
                for (int i = 0; i < 14; i++)
                {
                    float a = i * Mathf.PI * 2 / 14;
                    bike.Box(tyre, hub + new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * .25f, new(.045f, .12f, .04f), new(0, 0, a * Mathf.Rad2Deg));
                }
                for (int i = 0; i < 3; i++) bike.Box(metal, hub, new(.48f, .012f, .012f), new(0, 0, i * 60));
            }
            void Bar(Vector2 a, Vector2 b) => bike.Box(frame, (a + b) * .5f, new((b - a).magnitude, .04f, .04f), new(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg));
            Bar(new(-.42f, .27f), new(-.02f, .25f)); Bar(new(-.42f, .27f), new(-.15f, .58f)); Bar(new(-.02f, .25f), new(-.17f, .68f));
            Bar(new(-.15f, .56f), new(.3f, .6f)); Bar(new(-.02f, .25f), new(.3f, .58f)); Bar(new(.42f, .27f), new(.27f, .74f));
            bike.Box(tyre, new(-.18f, .7f, 0), new(.2f, .05f, .1f)).Box(metal, new(.26f, .75f, 0), new(.04f, .04f, .42f)).Box(metal, new(-.02f, .12f, .1f), new(.02f, .26f, .02f), new(25, 0, 0));
            Put("Wren's bicycle", bike.Save("Bicycle"), bike.Materials, new(35.6f, 0, -38.2f), 60, new Vector3(1.3f, .8f, .3f));
        }

        static void TeaTable(Material white, Material cream, Material tea)
        {
            var table = new LowPolyShape().Tube(white, new(0, .36f, 0), new(.06f, .36f, .06f)).Tube(white, new(0, .73f, 0), new(.6f, .02f, .6f)).Tube(white, new(0, .02f, 0), new(.34f, .02f, .34f))
                .Tube(cream, new(.1f, .765f, .05f), new(.16f, .008f, .16f)).Tube(tea, new(.1f, .83f, .05f), new(.075f, .06f, .075f)).Blob(cream, new(-.12f, .84f, -.04f), new(.2f, .18f, .2f)).Box(cream, new(-.24f, .86f, -.04f), new(.1f, .03f, .03f), new(0, 0, -30));
            Put("Isolde's tea table", table.Save("Tea table"), table.Materials, new(-39.9f, 0, 17.4f), 20, new Vector3(.5f, .8f, .5f));
        }

        /// <summary>Flowers and grass on free lawn: never on a path, in a wall, or on a stop.</summary>
        static void Garden(Transform level, Material leaf, Material[] colours)
        {
            var random = new System.Random(21);
            float Vary(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
            var clumps = colours.Select((colour, n) =>
            {
                var clump = new LowPolyShape();
                for (int i = 0; i < 6; i++)
                {
                    float a = i * 1.1f + n, r = i == 0 ? 0 : Vary(.14f, .34f), tall = Vary(.18f, .34f);
                    var at = new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
                    clump.Box(leaf, at + Vector3.up * tall * .5f, new(.022f, tall, .022f)).Box(leaf, at + new Vector3(.04f, tall * .35f, 0), new(.1f, .015f, .04f), new(0, a * 50, 25));
                    var head = at + Vector3.up * tall;
                    for (int p = 0; p < 5; p++)
                        clump.Box(colour, head + Quaternion.Euler(0, p * 72, 0) * Vector3.forward * .042f, new(.045f, .018f, .06f), new(-14, p * 72, 0));
                    clump.Blob(n == 0 ? colours[3] : colours[0], head + Vector3.up * .008f, new(.045f, .03f, .045f));
                }
                return (mesh: clump.Save("Flowers " + n, true), materials: clump.Materials);
            }).ToArray();
            var tuft = new LowPolyShape();
            var blade = Paint("Grass", .44f, .68f, .38f);
            for (int i = 0; i < 9; i++) tuft.Box(blade, new(Vary(-.12f, .12f), .1f, Vary(-.12f, .12f)), new(.025f, Vary(.18f, .3f), .012f), new(Vary(-22, 22), Vary(0, 180), Vary(-22, 22)));
            var tuftMesh = tuft.Save("Grass tuft", true);

            var paths = level.Cast<Transform>().Where(t => new[] { "lane", "loop", "entrance", "crosswalk", "path" }.Any(t.name.EndsWith))
                .SelectMany(t => t.GetComponentsInChildren<MeshFilter>()).SelectMany(f =>
                {
                    var v = f.sharedMesh.vertices.Select(p => f.transform.TransformPoint(p)).Select(p => new Vector2(p.x, p.z)).ToArray();
                    var i = f.sharedMesh.triangles;
                    return Enumerable.Range(0, i.Length / 3).Select(k => (a: v[i[k * 3]], b: v[i[k * 3 + 1]], c: v[i[k * 3 + 2]]));
                }).ToArray();
            static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
            bool OnPath(Vector2 p) => paths.Any(t =>
            {
                float x = Cross(t.b - t.a, p - t.a), y = Cross(t.c - t.b, p - t.b), z = Cross(t.a - t.c, p - t.c);
                return (x > 0 && y > 0 && z > 0) || (x < 0 && y < 0 && z < 0);
            });
            var keep = Object.FindObjectsByType<StopMarker>().Select(s => s.Position).Concat(ParkLayout.HideSpots).Concat(ParkLayout.ShortcutCenters)
                .Append(ParkLayout.Home).Append(ParkLayout.Kaelen).Append(ParkLayout.Start).Select(p => new Vector2(p.x, p.z)).ToArray();
            var clues = ParkLayout.Clues.Select(p => new Vector2(p.x, p.z)).ToArray();
            Physics.SyncTransforms();
            var around = new[] { Vector2.zero, Vector2.up, Vector2.down, Vector2.left, Vector2.right };
            bool Free(Vector2 p) => Mathf.Abs(p.x) < 66 && Mathf.Abs(p.y) < 66 && !keep.Any(k => (k - p).magnitude < 1.7f) && !clues.Any(k => (k - p).magnitude < .9f)
                && !around.Any(d => OnPath(p + d * .4f)) && !Physics.CheckSphere(new Vector3(p.x, .55f, p.y), .42f)
                && Physics.Raycast(new Vector3(p.x, 3, p.y), Vector3.down, out var hit, 5) && hit.point.y < .12f;

            int beds = 0;
            for (int tries = 0; beds < 60 && tries < 900; tries++)
            {
                // Beds of three to five clumps of one colour
                var centre = new Vector2(Vary(-54, 54), Vary(-46, 46));
                if (!Free(centre)) continue;
                beds++;
                var kind = clumps[random.Next(clumps.Length)];
                int count = random.Next(3, 6);
                for (int i = 0; i < count; i++)
                {
                    var p = centre + new Vector2(Vary(-1.1f, 1.1f), Vary(-1.1f, 1.1f));
                    if (Free(p)) Put("Flowers", kind.mesh, kind.materials, new(p.x, .02f, p.y), Vary(0, 360));
                }
            }
            for (int i = 0; i < 520; i++)
            {
                var p = new Vector2(Vary(-64, 64), Vary(-60, 60));
                if (Free(p)) Put("Grass", tuftMesh, tuft.Materials, new(p.x, .02f, p.y), Vary(0, 360)).transform.localScale = Vector3.one * Vary(.9f, 1.7f);
            }
            foreach (var plant in root.GetComponentsInChildren<MeshRenderer>())
                if (plant.name is "Grass" or "Flowers") plant.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
}
