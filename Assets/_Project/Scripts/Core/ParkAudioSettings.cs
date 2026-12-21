// AI-assisted: written with Claude (Opus 5.5): settings asset of the sound levels. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    /// <summary>Loudness and timing of the park's sounds. Asset: SO_ParkAudio.</summary>
    [CreateAssetMenu(menuName = "Where's Dave/Park audio")]
    public sealed class ParkAudioSettings : ScriptableObject
    {
        [Header("Music (0-1)")]
        [Range(0, 1)] public float menuMusic = .34f;
        [Range(0, 1)] public float dayMusic = .29f, pausedMusic = .095f;
        [Tooltip("Volume change per second when tracks fade into each other.")]
        [Min(.01f)] public float musicFade = .36f;
        [Tooltip("The evening track starts after this part of the day.")]
        [Range(0, 1)] public float eveningFrom = .5f;

        [Header("Park")]
        [Range(0, 1)] public float ambience = .22f;
        [Min(.01f)] public float ambienceFade = .55f;
        [Range(0, 1)] public float daveVoice = .8f, purr = .5f, footstep = .26f;
        [Tooltip("Dave's sounds are full up to the first and silent after the second distance (m).")]
        public Vector2 daveHearing = new Vector2(1.5f, 16);
        public Vector2 purrHearing = new Vector2(1f, 7);

        [Header("Footsteps")]
        [Min(.1f)] public float stepLength = 1.35f;
        [Min(0)] public float stepMinSpeed = .45f;
        [Tooltip("Half width of the street and of the park path, as a share of their ring.")]
        [Range(0, 1)] public float streetBand = .10f, pathBand = .075f;
    }
}
