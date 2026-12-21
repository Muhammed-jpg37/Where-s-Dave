// AI-assisted: written with Codex: positions of houses, clues and neighbors in the park; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    public static class ParkLayout
    {
        public const string SceneName="ParkNeighborhoodPrototype";
        public static readonly Vector3 Start=new(-49.1f,0,-9.5f);
        public static readonly Vector3 Home=new(-48.4f,0,-2.6f);
        /// <summary>Direction from Kaelen's door to the street.</summary>
        public static readonly Vector3 HomeFront=Vector3.back;
        /// <summary>Where Kaelen waits, beside her door.</summary>
        public static readonly Vector3 Kaelen=new(-46.5f,0,-4f);
        public static readonly Vector3[] Clues={
            new(-50,.18f,-3.6f), new(4,.18f,-8), new(-25,.18f,-29), new(-36,.18f,-35),
            new(26,.18f,-29), new(34,.18f,-36), new(-39,.18f,19), new(-34,.18f,21),
            new(37,.18f,25), new(41,.18f,26), new(41,.18f,31), new(46,.18f,32)
        };
        public static readonly Vector3[] HideSpots={new(-21,0,-9),new(20,0,10),new(-23,0,-29),
            new(37.2f,0,-34),new(-44.8f,0,22),new(45,0,24),new(13,0,7)};
        /// <summary>Half axes of the oval street and the oval park path, both around RingCenter.</summary>
        public static readonly Vector2 StreetRing=new(38,26), PathRing=new(24,15.5f), RingCenter=new(0,1);
        public static bool OnRing(Vector3 p,Vector2 ring,float band)
            =>Mathf.Abs(new Vector2((p.x-RingCenter.x)/ring.x,(p.z-RingCenter.y)/ring.y).magnitude-1)<band;
        public static readonly Vector3[] ShortcutCenters={new(-19,0,-8),new(20,0,8),new(36,0,23)};
    }
}
