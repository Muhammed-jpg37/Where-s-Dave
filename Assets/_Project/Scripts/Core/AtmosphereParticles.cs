// AI-assisted: written with Codex: clue sparkle and other small particle effects. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    public static class AtmosphereParticles
    {
        public static ParticleSystem Create(Transform parent, string name, AtmosphereSettings.ParticleLook look, bool play)
        {
            if (look == null || !look.material) return null;
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = look.offset;
            obj.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            var particles = obj.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.loop = true;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            main.playOnAwake = play;
            main.startLifetime = look.lifetime;
            main.startSpeed = look.speed;
            main.startSize = look.size;
            main.startColor = look.color;
            main.maxParticles = look.maxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var shape = particles.shape;
            shape.enabled = false;
            var emission = particles.emission;
            emission.rateOverTime = look.rate;
            var fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] {new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1)},
                new[] {new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .18f), new GradientAlphaKey(1, .65f), new GradientAlphaKey(0, 1)});
            fade.color = gradient;
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = look.material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            if (play) particles.Play();
            return particles;
        }
    }
}
