// AI-assisted: written with Claude (Opus 5.5): turns world positions into positions on the drawn map. See Docs/prompt_log.md.
using System.Collections.Generic;
using UnityEngine;

namespace WhereIsDave.Investigation
{
    /// <summary>
    /// Turns a world position into a place on the hand-drawn map. The drawing is not to scale, so the
    /// best straight fit through the five stops is corrected near each stop, where it is exact.
    /// </summary>
    public sealed class MapProjection
    {
        readonly List<(Vector2 world,Vector2 rest)> anchors=new();
        Vector3 rowX,rowY;

        public MapProjection(IReadOnlyList<(Vector2 world,Vector2 art)> points)
        {
            // Least squares: art = a*x + b*z + c for both axes of the drawing.
            var sum=Matrix4x4.zero;
            sum.m33=1;
            Vector3 toX=Vector3.zero,toY=Vector3.zero;
            foreach(var (world,art) in points)
            {
                var p=new Vector3(world.x,world.y,1);
                for(int r=0;r<3;r++)for(int c=0;c<3;c++)sum[r,c]+=p[r]*p[c];
                toX+=p*art.x;
                toY+=p*art.y;
            }
            var inverse=sum.inverse;
            rowX=inverse.MultiplyVector(toX);
            rowY=inverse.MultiplyVector(toY);
            foreach(var (world,art) in points)anchors.Add((world,art-Straight(world)));
        }

        Vector2 Straight(Vector2 world)
        {
            var p=new Vector3(world.x,world.y,1);
            return new Vector2(Vector3.Dot(rowX,p),Vector3.Dot(rowY,p));
        }

        public Vector2 ToArt(Vector3 position)
        {
            var world=new Vector2(position.x,position.z);
            Vector2 shift=Vector2.zero;
            float weights=0;
            foreach(var (anchor,rest) in anchors)
            {
                float weight=1/((world-anchor).sqrMagnitude+.01f);
                shift+=rest*weight;
                weights+=weight;
            }
            return Straight(world)+shift/weights;
        }
    }
}
