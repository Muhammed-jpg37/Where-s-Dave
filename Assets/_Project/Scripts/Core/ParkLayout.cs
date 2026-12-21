// AI-assisted: Codex. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Core
{
    public static class ParkLayout
    {
        public const string SceneName="ParkNeighborhoodPrototype";
        public static readonly Vector3 Start=new(-50,0,-15);
        public static readonly Vector3 Home=new(-51,0,1);
        /// <summary>Where Kaelen waits, beside her door.</summary>
        public static readonly Vector3 Kaelen=new(-52.4f,0,-1.6f);
        public static readonly Vector3[] Clues={
            new(-51,.18f,1), new(4,.18f,-8), new(-25,.18f,-29), new(-36,.18f,-35),
            new(26,.18f,-29), new(34,.18f,-36), new(-39,.18f,19), new(-34,.18f,21),
            new(37,.18f,25), new(41,.18f,26), new(41,.18f,31), new(46,.18f,32)
        };
        public static readonly Vector3[] HideSpots={new(-21,0,-9),new(20,0,10),new(-23,0,-29),
            new(37.2f,0,-34),new(-44.8f,0,22),new(45,0,24),new(13,0,7)};
        public static readonly Vector3[] ShortcutCenters={new(-19,0,-8),new(20,0,8),new(36,0,23)};
    }
}
