// AI-assisted: written with Claude (Opus 5.5): the map page of the notebook. See Docs/prompt_log.md.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WhereIsDave.AI;
using WhereIsDave.Core;
using WhereIsDave.UI;

namespace WhereIsDave.Investigation
{
    /// <summary>
    /// The notebook's Map page: the park drawing with the player, the latest trail and the number of
    /// notes at every stop. Clicking a stop lists its clues and statements; standing at it allows a guess.
    /// </summary>
    public sealed class NotebookMap
    {
        const float ArtRatio=1.5f, MapShare=.62f, Row=34;
        static readonly Color Stop=new(.70f,.29f,.12f), Trail=new(.93f,.45f,.10f), You=new(.17f,.36f,.72f);
        StopMarker selected;
        Vector2 scroll;
        Texture2D art;
        MapProjection projection;
        WitnessSettings settings;

        /// <summary>Returns the stop the player guessed this frame, or null.</summary>
        public StopMarker Draw(Rect view,Interactor actor,RecoveryLoop recovery)
        {
            var stops=StopMarker.Active.Where(s=>s && s.Definition).OrderBy(s=>s.Definition.mapNumber).ToArray();
            if(stops.Length==0)
            {
                GUI.Label(view,"No mapped stops in this scene.",FieldUI.Label(16,FieldUI.Ink));
                return null;
            }
            if(!settings) settings=Resources.Load<WitnessSettings>("SO_WitnessSettings");
            var here=recovery?stops.Where(recovery.CanGuess).OrderBy(s=>(s.Position-actor.transform.position).sqrMagnitude).FirstOrDefault():null;
            if(!selected) selected=here?here:stops[0];
            var notes=stops.ToDictionary(s=>s,s=>Notes(s,stops,actor.Book));

            float mapWidth=view.width*MapShare;
            var map=new Rect(view.x,view.y,mapWidth,mapWidth/ArtRatio);
            DrawArt(map,stops,notes,actor);

            // Stop list on the right, the chosen stop's notes below the drawing.
            float left=map.xMax+12,side=view.xMax-left;
            for(int i=0;i<stops.Length;i++)
            {
                var stop=stops[i];
                if(FieldUI.Button(new(left,view.y+i*Row,side,Row-4),stop.Definition.mapNumber+"   "+stop.Definition.displayName,stop==selected,14))Select(stop);
            }
            float legend=view.y+stops.Length*Row+8;
            var small=FieldUI.Label(13,FieldUI.Ink);
            Dot(new(left+8,legend+10),12,You);
            GUI.Label(new(left+22,legend,side-22,22),"You",small);
            Dot(new(left+8,legend+32),12,Trail);
            GUI.Label(new(left+22,legend+22,side-22,22),"Latest trail",small);
            GUI.Label(new(left,legend+46,side,40),"A number on a stop counts your notes about it.",small);

            DrawNotes(new(view.x,map.yMax+8,view.width-side-12,view.yMax-map.yMax-8),notes[selected]);
            var action=new Rect(left,view.yMax-60,side,56);
            if(here)
            {
                if(FieldUI.Button(action,"Dave is here\n"+here.Definition.displayName,true)) return here;
            }
            else GUI.Label(action,"Go to a stop to make a guess.",FieldUI.Label(15,FieldUI.Ink,true));
            return null;
        }

        void Select(StopMarker stop){selected=stop;scroll=Vector2.zero;}

        void DrawArt(Rect map,StopMarker[] stops,Dictionary<StopMarker,List<string>> notes,Interactor actor)
        {
            if(actor.gameObject.scene.name==ParkLayout.SceneName && !art) art=Resources.Load<Texture2D>("Menu/ParkArtwork");
            projection??=new MapProjection(stops.Select(s=>(Flat(s.Position),art?s.Definition.mapArt:Sketch(s,stops))).ToList());
            FieldUI.Fill(map,new Color(.86f,.89f,.78f));
            GUI.BeginGroup(map);
            if(art)
            {
                GUI.DrawTexture(new(0,0,map.width,map.height),art,ScaleMode.StretchToFill);
                FieldUI.Fill(new(4,4,map.width*.27f,map.height*.13f),new Color(.99f,.95f,.86f));
            }
            GUI.Label(new(10,6,150,26),"N  ^",FieldUI.Label(16,FieldUI.Ink,true));
            Vector2 At(Vector3 world){var p=projection.ToArt(world);return new Vector2(Mathf.Clamp(p.x,.02f,.98f)*map.width,Mathf.Clamp(p.y,.03f,.97f)*map.height);}
            foreach(var stop in stops)
            {
                var p=At(stop.Position);
                if(stop==selected) Dot(p,34,FieldUI.Gold);
                Dot(p,24,Stop);
                Centred(p,24,stop.Definition.mapNumber.ToString(),15);
                int count=notes[stop].Count;
                if(count>0)
                {
                    var badge=p+new Vector2(17,-14);
                    Dot(badge,20,FieldUI.Green);
                    Centred(badge,20,count.ToString(),12);
                }
                if(GUI.Button(new(p.x-20,p.y-20,40,40),GUIContent.none,GUIStyle.none))
                {
                    Select(stop);
                    ParkAudio.Current?.Play(AudioCue.Click,.55f);
                }
            }
            if(actor.Book.LastTrack is { } track) Dot(At(track.point),13,Trail);
            Dot(At(actor.transform.position),15,You);
            GUI.EndGroup();
        }

        void DrawNotes(Rect view,List<string> lines)
        {
            var heading=FieldUI.Label(16,FieldUI.Green,true);
            var body=FieldUI.Label(14,FieldUI.Ink);
            GUI.Label(new(view.x+2,view.y,view.width,24),selected.Definition.displayName,heading);
            var list=new Rect(view.x,view.y+25,view.width,view.height-25);
            float width=list.width-20;
            if(lines.Count==0){GUI.Label(new(list.x+2,list.y,width,40),"No notes about this place yet.",body);return;}
            var heights=lines.Select(l=>body.CalcHeight(new GUIContent(l),width)+3).ToList();
            scroll=GUI.BeginScrollView(list,scroll,new Rect(0,0,width,heights.Sum()));
            float y=0;
            for(int i=0;i<lines.Count;i++){GUI.Label(new(2,y,width,heights[i]),lines[i],body);y+=heights[i];}
            GUI.EndScrollView();
        }

        /// <summary>Everything the notebook knows about one stop, newest first, clues last.</summary>
        List<string> Notes(StopMarker stop,StopMarker[] stops,Notebook book)
        {
            float range=settings?settings.clueStopRange:16;
            var list=book.Statements.Where(s=>s.stop==stop.Definition.displayName).Reverse()
                .Select(s=>(s.day==book.Day?"":"Day "+s.day+", ")+s.witness+":  "+s.text).ToList();
            foreach(var entry in book.Clues)
            {
                var nearest=stops.OrderBy(s=>(s.Position-entry.position).sqrMagnitude).First();
                if(nearest==stop && (stop.Position-entry.position).magnitude<=range) list.Add("Clue, "+entry.clue.title+":  "+entry.clue.observation);
            }
            return list;
        }

        static Vector2 Flat(Vector3 v)=>new(v.x,v.z);
        /// <summary>Scenes without a drawing get a plain sketch from the stop positions.</summary>
        static Vector2 Sketch(StopMarker stop,StopMarker[] all)=>new(
            .08f+.84f*Mathf.InverseLerp(all.Min(s=>s.Position.x),all.Max(s=>s.Position.x),stop.Position.x),
            .92f-.80f*Mathf.InverseLerp(all.Min(s=>s.Position.z),all.Max(s=>s.Position.z),stop.Position.z));

        static void Dot(Vector2 centre,float size,Color color)
        {
            var area=new Rect(centre.x-size/2-1.5f,centre.y-size/2-1.5f,size+3,size+3);
            GUI.DrawTexture(area,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Color.white,0,size);
            area=new Rect(centre.x-size/2,centre.y-size/2,size,size);
            GUI.DrawTexture(area,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,size/2);
        }

        static void Centred(Vector2 centre,float size,string text,int font)
        {
            var style=FieldUI.Label(font,Color.white,true);
            style.alignment=TextAnchor.MiddleCenter;
            style.padding=new RectOffset();
            GUI.Label(new(centre.x-size,centre.y-size/2,size*2,size),text,style);
        }
    }
}
