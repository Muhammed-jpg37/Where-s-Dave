// AI-assisted: written with Codex. See Docs/prompt_log.md.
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
            bool sleeping = cat.State == DaveState.RecoverySleep ||
                (cat.State == DaveState.Activity && cat.CurrentStop && cat.CurrentStop.Definition.activity == DaveActivity.Sleep);
            if (sleeping && !sleep.isPlaying) sleep.Play();
            else if (!sleeping && sleep.isPlaying) sleep.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
