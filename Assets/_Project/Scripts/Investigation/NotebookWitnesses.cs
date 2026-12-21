// AI-assisted: written with Claude (Opus 5.5): the witnesses page with contradictions side by side. See Docs/prompt_log.md.
using System.Linq;
using UnityEngine;
using WhereIsDave.Core;
using WhereIsDave.UI;

namespace WhereIsDave.Investigation
{
    /// <summary>
    /// The notebook's Witnesses page: statements that do not fit together stand side by side on top,
    /// all statements follow grouped by stop. The page never says who is right (GDD 3).
    /// </summary>
    public sealed class NotebookWitnesses
    {
        const float CardHeight=92, HeadHeight=32, LineHeight=44;
        WitnessSettings settings;

        public void Draw(Rect view,Notebook book,ref Vector2 scroll)
        {
            if(!settings) settings=Resources.Load<WitnessSettings>("SO_WitnessSettings");
            var title=FieldUI.Label(17,FieldUI.Ink,true);
            var body=FieldUI.Label(15,FieldUI.Ink);
            var conflicts=book.Conflicts(settings?settings.conflictSeconds:30);
            var groups=book.Statements.Reverse().GroupBy(s=>(s.day,s.stop)).ToList();
            float width=view.width-20;
            float total=36+(conflicts.Count>0?HeadHeight+conflicts.Count*(CardHeight+8)+6:0)
                +groups.Sum(g=>HeadHeight+g.Count()*LineHeight+8);
            scroll=GUI.BeginScrollView(view,scroll,new Rect(0,0,width,Mathf.Max(view.height-1,total)));
            float y=0;
            GUI.Label(new(4,y+2,width-8,30),book.Profiles.Count==0?"Talk to a neighbor to record a sighting.":"Met:  "+string.Join("  ·  ",book.Profiles),body);
            y+=36;
            if(conflicts.Count>0)
            {
                GUI.Label(new(4,y,width-8,HeadHeight-4),"These do not fit together",FieldUI.Label(17,new Color(.62f,.20f,.12f),true));
                y+=HeadHeight;
                float half=(width-10)/2;
                foreach(var (first,second) in conflicts)
                {
                    Card(new(0,y,half,CardHeight),book.Statements[first]);
                    Card(new(half+10,y,half,CardHeight),book.Statements[second]);
                    y+=CardHeight+8;
                }
                y+=6;
            }
            foreach(var group in groups)
            {
                FieldUI.Fill(new(0,y,width,HeadHeight-4),new Color(.90f,.90f,.78f));
                string place=group.Key.stop==WitnessMemory.Street?"In the street":group.Key.stop;
                GUI.Label(new(8,y+2,width-16,HeadHeight-6),place+"   /   Day "+group.Key.day,title);
                y+=HeadHeight;
                foreach(var entry in group)
                {
                    GUI.Label(new(8,y,width-16,LineHeight),entry.witness+":  "+entry.text,body);
                    y+=LineHeight;
                }
                y+=8;
            }
            GUI.EndScrollView();
        }

        static void Card(Rect area,(string witness,string stop,string text,float time,int day,float seen) entry)
        {
            FieldUI.Fill(area,FieldUI.Edge);
            FieldUI.Fill(new(area.x+1,area.y+1,area.width-2,area.height-2),Color.white);
            GUI.Label(new(area.x+10,area.y+6,area.width-20,26),DayTime.Label(entry.seen)+"   "+entry.witness,FieldUI.Label(16,FieldUI.Green,true));
            GUI.Label(new(area.x+10,area.y+32,area.width-20,area.height-36),entry.text,FieldUI.Label(15,FieldUI.Ink));
        }
    }
}
