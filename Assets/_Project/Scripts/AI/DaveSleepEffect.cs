// AI-assisted: written with Codex: the Z particles of a sleeping Dave; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.Core;

namespace WhereIsDave.AI
{
    [RequireComponent(typeof(DaveBrain))]
    public sealed class DaveSleepEffect : MonoBehaviour
    {
        DaveBrain cat;
        ParticleSystem sleep;

        void Start()
        {
            cat = GetComponent<DaveBrain>();
            var settings = Resources.Load<AtmosphereSettings>("SO_Atmosphere");
            if (settings) sleep = AtmosphereParticles.Create(transform, "Sleep Z particles", settings.sleep, false);
        }

        void LateUpdate()
        {
            if (!sleep) return;
            bool sleeping = cat.IsSleeping;
            if (sleeping && !sleep.isPlaying) sleep.Play();
            else if (!sleeping && sleep.isPlaying) sleep.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
