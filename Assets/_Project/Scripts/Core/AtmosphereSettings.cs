// AI-assisted: written with Codex: settings asset of light colors and effects. See Docs/prompt_log.md.
using System;
using UnityEngine;

namespace WhereIsDave.Core
{
    [CreateAssetMenu(fileName = "SO_Atmosphere", menuName = "Where's Dave/Atmosphere")]
    public sealed class AtmosphereSettings : ScriptableObject
    {
        [Serializable]
        public class ParticleLook
        {
            public Material material;
            public Color color = Color.white;
            public Vector3 offset;
            [Min(0)] public float rate = 2f;
            [Min(.1f)] public float lifetime = 1f;
            [Min(0)] public float speed = .2f;
            [Min(.01f)] public float size = .12f;
            [Min(1)] public int maxParticles = 12;
        }

        public ParticleLook clue = new()
        {
            color = new Color(1f, .82f, .37f), offset = Vector3.up * .18f,
            rate = 3f, lifetime = .9f, speed = .18f, size = .12f
        };
        public ParticleLook sleep = new()
        {
            color = new Color(.9f, .96f, 1f), offset = new Vector3(0, .46f, .12f),
            rate = 1.4f, lifetime = 1.8f, speed = .32f, size = .16f
        };
        public Color greenhouseColor = new(1f, .67f, .34f);
        [Min(0)] public float greenhouseMorningIntensity = .15f;
        [Min(0)] public float greenhouseEveningIntensity = 3.5f;
        [Min(0)] public float greenhouseRange = 8f;
        [Min(0)] public float greenhouseEveningEmission = .55f;
        [Range(0, 1)] public float greenhouseGlowStart = .6f;
    }
}
