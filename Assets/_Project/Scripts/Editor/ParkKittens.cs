// AI-assisted: written with Claude (Opus 5.5): editor script that builds the kittens' basket. See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.Investigation;

namespace WhereIsDave.EditorTools
{
    /// <summary>The basket with three sleeping kittens in the back corner of the greenhouse (GDD 6). Called by ParkDecor.</summary>
    static class ParkKittens
    {
        static readonly Vector3 Place = new(43.7f, 0, 32.6f);

        public static void Build(Transform level, Material wood, Material orange, Material cream, Material dark, Material pink, Material blanket)
        {
            var old = level.Find("Kitten nest");
            if (old) Object.DestroyImmediate(old.gameObject);
            var nest = new GameObject("Kitten nest", typeof(MeshFilter), typeof(MeshRenderer)).transform;
            nest.SetParent(level, false);
            nest.SetPositionAndRotation(Place, Quaternion.Euler(0, 200, 0));
            var basket = new LowPolyShape();
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 16; i++)
                {
                    float a = (i + row * .5f) * Mathf.PI * 2 / 16, r = .46f + row * .025f;
                    basket.Box(wood, new(Mathf.Cos(a) * r * 1.2f, .06f + row * .075f, Mathf.Sin(a) * r), new(.07f, .07f, .24f), new(0, -a * Mathf.Rad2Deg, 0));
                }
            basket.Blob(blanket, new(0, .06f, 0), new(1.12f, .2f, .94f));
            nest.GetComponent<MeshFilter>().sharedMesh = basket.Save("Basket");
            nest.GetComponent<MeshRenderer>().sharedMaterials = basket.Materials;

            // Curled up asleep: back, haunch, head on the paws, tail around the body
            var kitten = new LowPolyShape().Blob(orange, new(0, .085f, 0), new(.27f, .17f, .22f)).Blob(orange, new(-.05f, .08f, -.03f), new(.19f, .17f, .2f))
                .Blob(cream, new(.09f, .035f, .09f), new(.14f, .05f, .05f)).Blob(orange, new(.1f, .1f, .07f), new(.135f, .115f, .125f)).Blob(cream, new(.12f, .075f, .125f), new(.06f, .04f, .04f))
                .Box(pink, new(.123f, .088f, .145f), new(.014f, .009f, .009f));
            foreach (int side in new[] { -1, 1 })
                kitten.Box(orange, new(.1f + .042f * side, .158f, .065f), new(.042f, .042f, .02f), new(0, 0, 45))
                    .Box(dark, new(.112f + .032f * side, .106f, .131f), new(.026f, .006f, .006f), new(0, 0, -12 * side));
            for (int i = 0; i < 7; i++)
            {
                float a = (200 - i * 22) * Mathf.Deg2Rad;
                kitten.Blob(i == 6 ? cream : orange, new(Mathf.Cos(a) * .135f, .035f, Mathf.Sin(a) * .115f), Vector3.one * (.062f - i * .002f));
            }
            for (int i = 0; i < 3; i++) kitten.Box(dark, new(-.06f + i * .04f, .166f - i * i * .001f, -.005f), new(.012f, .008f, .1f));
            var mesh = kitten.Save("Kitten");
            var places = new[] { new Vector3(-.23f, .13f, .1f), new Vector3(.2f, .13f, .14f), new Vector3(0, .13f, -.2f) };
            var turns = new[] { 15f, -40f, 8f };
            var all = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                all[i] = new GameObject("Kitten", typeof(MeshFilter), typeof(MeshRenderer)).transform;
                all[i].SetParent(nest, false);
                all[i].localPosition = places[i];
                all[i].localRotation = Quaternion.Euler(0, turns[i], 0);
                all[i].GetComponent<MeshFilter>().sharedMesh = mesh;
                all[i].GetComponent<MeshRenderer>().sharedMaterials = kitten.Materials;
            }
            var touch = nest.gameObject.AddComponent<SphereCollider>();
            touch.isTrigger = true;
            touch.radius = .7f;
            nest.gameObject.AddComponent<KittenNest>().Configure(all);
        }
    }
}
