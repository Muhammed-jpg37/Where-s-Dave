// AI-assisted: written with Claude (Opus 5.5): editor script that builds Kaelen's model. See Docs/prompt_log.md.
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace WhereIsDave.EditorTools
{
    /// <summary>
    /// Builds Resources/DaveWitnesses/Kaelen from the CC0 "Formal" character: rounder body, grey bun,
    /// big glasses and a flowered apron (GDD 6). Run it again after changing a value here.
    /// </summary>
    public static class KaelenBuilder
    {
        const string ModelPath = "Assets/ThirdParty/Quaternius/ModularCharacters/Kaelen.gltf";
        const string PrefabPath = "Assets/_Project/Resources/DaveWitnesses/Kaelen.prefab";
        const string ControllerPath = "Assets/_Project/Art/AC_Kaelen.controller";
        const string MaterialFolder = "Assets/_Project/Art/Materials";

        [MenuItem("Tools/Where's Dave/Build Kaelen")]
        public static void Build()
        {
            var clip = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<AnimationClip>().Single(c => c.name == "Idle_Neutral");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (!controller) controller = AnimatorController.CreateAnimatorControllerAtPathWithClip(ControllerPath, clip);

            var dress = Material("M_Kaelen_Dress", new Color(.62f, .24f, .36f));
            var hair = Material("M_Kaelen_Hair", new Color(.72f, .70f, .69f));
            var apron = Material("M_Kaelen_Apron", new Color(1f, .95f, .86f));
            var frame = Material("M_Kaelen_Glasses", new Color(.20f, .13f, .10f));
            var petal = Material("M_Kaelen_Flower", new Color(.95f, .60f, .29f));

            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath));
            model.name = "Kaelen";
            (model.GetComponent<Animator>() ?? model.AddComponent<Animator>()).runtimeAnimatorController = controller;
            foreach (var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                bool head = renderer.name.EndsWith("Head");
                renderer.sharedMaterials = renderer.sharedMaterials.Select(m =>
                    m.name == "LimeGreen" || m.name == "Gold" ? dress : head && m.name != "Skin" ? hair : m).ToArray();
            }

            clip.SampleAnimation(model, 0f);
            Transform Bone(string name) => model.GetComponentsInChildren<Transform>().First(t => t.name == name);
            void Part(string name, PrimitiveType shape, Transform bone, Vector3 at, Vector3 size, Material material, float roll = 0f, float pitch = 0f)
            {
                var part = GameObject.CreatePrimitive(shape);
                Object.DestroyImmediate(part.GetComponent<Collider>());
                part.name = name;
                part.transform.position = bone.position + at;
                part.transform.rotation = Quaternion.Euler(pitch, 0f, roll);
                part.transform.localScale = size;
                part.GetComponent<Renderer>().sharedMaterial = material;
                part.transform.SetParent(bone, true);
            }

            var skull = Bone("Head");
            Part("Bun", PrimitiveType.Sphere, skull, new Vector3(0f, .235f, -.05f), Vector3.one * .13f, hair);
            foreach (int side in new[] { -1, 1 })
            {
                var eye = new Vector3(.043f * side, .092f, .135f);
                for (int i = 0; i < 10; i++)
                {
                    float angle = i * 36f, radians = angle * Mathf.Deg2Rad;
                    Part("Glasses", PrimitiveType.Cube, skull, eye + new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f) * .035f,
                        new Vector3(.008f, .024f, .008f), frame, angle);
                }
                Part("Glasses", PrimitiveType.Cube, skull, new Vector3(.082f * side, .095f, .08f), new Vector3(.006f, .008f, .11f), frame);
            }
            Part("Glasses", PrimitiveType.Cube, skull, new Vector3(0f, .097f, .135f), new Vector3(.02f, .007f, .007f), frame);

            var hips = Bone("Hips");
            Part("Apron", PrimitiveType.Cube, hips, new Vector3(0f, -.10f, .150f), new Vector3(.25f, .34f, .012f), apron, 0f, -22f);
            Part("Apron band", PrimitiveType.Cube, hips, new Vector3(0f, .065f, .012f), new Vector3(.255f, .035f, .20f), apron);
            Part("Apron bib", PrimitiveType.Cube, Bone("Chest"), new Vector3(0f, -.10f, .125f), new Vector3(.17f, .24f, .03f), apron, 0f, 6f);
            foreach (var spot in new[] { new Vector2(-.08f, .01f), new Vector2(.07f, -.03f), new Vector2(-.02f, -.09f), new Vector2(-.09f, -.17f), new Vector2(.08f, -.16f), new Vector2(.0f, -.22f) })
                Part("Flower", PrimitiveType.Sphere, hips, new Vector3(spot.x, spot.y, .158f - (spot.y + .10f) * .40f), new Vector3(.034f, .034f, .012f), petal, 0f, -22f);

            model.transform.localScale = new Vector3(1.16f, .95f, 1.22f);
            PrefabUtility.SaveAsPrefabAsset(model, PrefabPath);
            Object.DestroyImmediate(model);
            AssetDatabase.SaveAssets();
        }

        static Material Material(string name, Color color)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", .15f);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
