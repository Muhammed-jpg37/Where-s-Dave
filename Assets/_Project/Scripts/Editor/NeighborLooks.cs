// AI-assisted: written with Claude (Opus 5.5): editor script for the neighbors' clothes and colors. See Docs/prompt_log.md.
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// Gives the neighbors the look from GDD 6: Bram a mustache and an apron, Sir Aleric grey hair and a
    /// green garden apron, Wren a red jacket and a child's big head. Safe to run again.
    /// </summary>
    public static class NeighborLooks
    {
        const string Folder = "Assets/_Project/Resources/DaveWitnesses/", Tag = "Look ";

        [MenuItem("Tools/Where's Dave/Dress Neighbors")]
        public static void Build()
        {
            Material Paint(string name, float r, float g, float b)
            {
                var paint = PlayerRigBuilder.GetOrCreateMaterial("M_Look_" + name, new Color(r, g, b));
                paint.SetFloat("_Smoothness", .12f);
                return paint;
            }
            Material brown = Paint("Mustache", .27f, .16f, .08f), linen = Paint("BramApron", .97f, .93f, .84f), shirt = Paint("BramShirt", .33f, .50f, .62f),
                grey = Paint("AlericHair", .80f, .80f, .79f), green = Paint("AlericApron", .30f, .47f, .30f), tweed = Paint("AlericSuit", .40f, .34f, .28f),
                strap = Paint("Strap", .45f, .29f, .17f), jacket = Paint("WrenJacket", .80f, .17f, .15f), jeans = Paint("WrenJeans", .27f, .38f, .55f), zip = Paint("WrenZip", .98f, .80f, .35f);

            Dress("Bram", new Vector3(1.12f, .98f, 1.16f), (name, head) => name == "LightBrown" ? shirt : null, (part, bone) =>
            {
                foreach (int side in new[] { -1, 1 })
                {
                    part("Mustache", PrimitiveType.Sphere, bone("Head"), new(.026f * side, .042f, .137f), new(.066f, .028f, .03f), brown, -14f * side, 0);
                    part("Mustache tip", PrimitiveType.Sphere, bone("Head"), new(.058f * side, .038f, .127f), new(.03f, .02f, .02f), brown, 28f * side, 0);
                }
                Apron(part, bone, linen, linen);
            });
            Dress("Aleric", Vector3.one, (name, head) => head && name is "Hair" or "Eyebrows" ? grey : name == "Suit" ? tweed : null, (part, bone) =>
            {
                part("Beard", PrimitiveType.Sphere, bone("Head"), new(0, -.012f, .098f), new(.105f, .085f, .07f), grey, 0, 0);
                foreach (int side in new[] { -1, 1 })
                    part("Mustache", PrimitiveType.Sphere, bone("Head"), new(.022f * side, .042f, .134f), new(.052f, .02f, .024f), grey, -16f * side, 0);
                Apron(part, bone, green, strap);
            });
            Dress("Wren", Vector3.one, (name, head) => head ? null : name == "White" ? jacket : name == "Orange" ? jeans : null, (part, bone) =>
            {
                part("Zip", PrimitiveType.Cube, bone("Chest"), new(0, -.10f, .125f), new(.014f, .28f, .02f), zip, 0, 4);
                foreach (string side in new[] { ".L", ".R" })
                {
                    Sleeve(bone("UpperArm" + side), bone("LowerArm" + side), .135f);
                    Sleeve(bone("LowerArm" + side), bone("Wrist" + side), .11f);
                }
                bone("Head").localScale = Vector3.one * 1.32f; // a child's proportions
            });

            void Sleeve(Transform from, Transform to, float width)
            {
                var sleeve = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Object.DestroyImmediate(sleeve.GetComponent<Collider>());
                sleeve.name = Tag + "Sleeve";
                var along = to.position - from.position;
                sleeve.transform.SetPositionAndRotation(from.position + along * .5f, Quaternion.FromToRotation(Vector3.up, along));
                sleeve.transform.localScale = new Vector3(width, along.magnitude * .5f + .02f, width);
                sleeve.GetComponent<Renderer>().sharedMaterial = jacket;
                sleeve.transform.SetParent(from, true);
            }
            AssetDatabase.SaveAssets();
        }

        delegate void Adder(string name, PrimitiveType shape, Transform bone, Vector3 at, Vector3 size, Material material, float roll, float pitch);

        static void Apron(Adder part, System.Func<string, Transform> bone, Material cloth, Material band)
        {
            part("Apron", PrimitiveType.Cube, bone("Hips"), new(0, -.10f, .135f), new(.30f, .40f, .014f), cloth, 0, -8);
            part("Apron band", PrimitiveType.Cube, bone("Hips"), new(0, .10f, 0), new(.325f, .04f, .25f), band, 0, 0);
            part("Apron bib", PrimitiveType.Cube, bone("Chest"), new(0, -.13f, .125f), new(.22f, .30f, .03f), cloth, 0, 4);
        }

        static void Dress(string who, Vector3 size, System.Func<string, bool, Material> paint, System.Action<Adder, System.Func<string, Transform>> add)
        {
            string path = Folder + who + ".prefab";
            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
            foreach (var t in model.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith(Tag)).ToArray()) Object.DestroyImmediate(t.gameObject);
            foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>())
                skin.sharedMaterials = skin.sharedMaterials.Select(m => paint(m.name, skin.name.EndsWith("Head")) ?? m).ToArray();
            model.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            model.transform.localScale = Vector3.one;
            model.GetComponent<Animator>().runtimeAnimatorController.animationClips[0].SampleAnimation(model, 0f);
            Transform Bone(string name) => model.GetComponentsInChildren<Transform>().First(t => t.name == name);
            add((name, shape, bone, at, scale, material, roll, pitch) =>
            {
                var part = GameObject.CreatePrimitive(shape);
                Object.DestroyImmediate(part.GetComponent<Collider>());
                part.name = Tag + name;
                part.transform.SetPositionAndRotation(bone.position + at, Quaternion.Euler(pitch, 0, roll));
                part.transform.localScale = scale;
                part.GetComponent<Renderer>().sharedMaterial = material;
                part.transform.SetParent(bone, true);
            }, Bone);
            model.transform.localScale = size;
            PrefabUtility.SaveAsPrefabAsset(model, path);
            Object.DestroyImmediate(model);
        }
    }
}
