// AI-assisted: written with Codex: shared look of all windows, and the HUD; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.Core;

namespace WhereIsDave.UI
{
    public static class FieldUI
    {
        public static readonly Color Paper=new(.99f,.95f,.85f);
        public static readonly Color Ink=new(.22f,.14f,.10f);
        public static readonly Color Green=new(.11f,.28f,.24f);
        public static readonly Color Gold=new(.98f,.73f,.32f);
        public static void Fill(Rect area,Color color)
        {
            var previous=GUI.color;
            GUI.color=color;
            GUI.DrawTexture(area,Texture2D.whiteTexture);
            GUI.color=previous;
        }
        public static GUIStyle Label(int size,Color color,bool bold=false)
        {
            var style=new GUIStyle(GUI.skin.label)
            {
                fontSize=size, wordWrap=true, fontStyle=bold?FontStyle.Bold:FontStyle.Normal
            };
            // The skin's hover colour is white: text faded under the mouse pointer.
            foreach(var state in new[]{style.normal,style.hover,style.active,style.focused})state.textColor=color;
            return style;
        }
        public static GUIStyle ToggleStyle()
        {
            var style=new GUIStyle(GUI.skin.toggle){fontSize=18,fontStyle=FontStyle.Bold};
            foreach(var state in new[]{style.normal,style.hover,style.active,style.focused,
                style.onNormal,style.onHover,style.onActive,style.onFocused})state.textColor=Ink;
            return style;
        }
        /// <summary>Restores the GUI scale at the end of a using block.</summary>
        public readonly struct ScaledArea : System.IDisposable
        {
            readonly Matrix4x4 before;
            public ScaledArea(Matrix4x4 matrix) => before=matrix;
            public void Dispose() => GUI.matrix=before;
        }
        /// <summary>1 at 1280 x 720; grows with the window so text stays readable in 4K.</summary>
        public static float Scale => Mathf.Clamp(Mathf.Min(Screen.width/1280f,Screen.height/680f),.7f,4f);
        /// <summary>Draw in a virtual screen of w x h points: using var area=FieldUI.Scaled(out w,out h);</summary>
        public static ScaledArea Scaled(out float w,out float h)
        {
            var area=new ScaledArea(GUI.matrix);
            float scale=Scale;
            w=Screen.width/scale;
            h=Screen.height/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1))*GUI.matrix;
            return area;
        }
        /// <summary>The HUD moves down while the developer overlay (F1) is open.</summary>
        public static float HudTop => GameDebugOverlay.Visible?104/Scale+8:16;

        /// <summary>A small sign over something in the world, in points of the scaled screen.</summary>
        public static void WorldTag(Camera view,Vector3 point,float lift,string text,Color back,bool bold=false)
        {
            var pos=view.WorldToScreenPoint(point);
            if(pos.z<=0)return;
            using var screen=Scaled(out _,out _);
            float scale=Scale;
            var area=new Rect(pos.x/scale-48,(Screen.height-pos.y)/scale-lift,96,24);
            Fill(area,back);
            var style=Label(14,Ink,bold);
            style.alignment=TextAnchor.MiddleCenter;
            GUI.Label(area,text,style);
        }

        public static readonly Color Edge=new(.76f,.69f,.58f);
        public static bool Button(Rect rect,string label,bool primary=false,int size=15)
        {
            bool hover=GUI.enabled && rect.Contains(Event.current.mousePosition);
            Color fill=primary?hover?new Color(.16f,.40f,.32f):Green:hover?new Color(.94f,.85f,.68f):Paper;
            Color ink=primary?Color.white:Ink;
            if(!GUI.enabled)ink.a=.45f;
            Fill(rect,primary?fill:Edge);
            if(!primary)Fill(new(rect.x+1,rect.y+1,rect.width-2,rect.height-2),fill);
            var style=new GUIStyle(GUIStyle.none){alignment=TextAnchor.MiddleCenter,fontSize=size,fontStyle=FontStyle.Bold,wordWrap=true};
            foreach(var state in new[]{style.normal,style.hover,style.active,style.focused})state.textColor=ink;
            bool clicked=GUI.Button(rect,label,style);
            if(clicked)ParkAudio.Current?.Play(AudioCue.Click,.55f);
            return clicked;
        }
        public static string TextField(Rect rect,string text,int limit)
        {
            Fill(rect,Edge);
            Fill(new(rect.x+1,rect.y+1,rect.width-2,rect.height-2),Color.white);
            var style=new GUIStyle(GUIStyle.none){alignment=TextAnchor.MiddleLeft,fontSize=16,clipping=TextClipping.Clip,padding=new RectOffset(10,10,0,0)};
            foreach(var state in new[]{style.normal,style.hover,style.active,style.focused})state.textColor=Ink;
            var cursor=GUI.skin.settings.cursorColor;
            GUI.skin.settings.cursorColor=Ink;
            text=GUI.TextField(rect,text,limit,style);
            GUI.skin.settings.cursorColor=cursor;
            return text;
        }

        public static void Hud(GameManager game,int clues,int total,int bowls,float screenWidth,float screenHeight)
        {
            int width=214;
            float top=HudTop;
            var ink=Label(16,Ink,true);
            var left=new Rect(16,top,width,66);
            var right=new Rect(screenWidth-width-16,top,width,66);
            Fill(left,Paper);
            Fill(right,Paper);
            GUI.Label(new(left.x+12,top+7,width-24,26),"GUESSES LEFT",ink);
            for(int i=0;i<game.MaxWrongGuesses;i++)
            {
                float x=left.x+15+i*24,y=top+42;
                var color=i<game.MaxWrongGuesses-game.WrongGuesses?Green:new Color(.69f,.62f,.55f);
                Fill(new(x+4,y,10,8),color);
                Fill(new(x,y-4,4,4),color);
                Fill(new(x+6,y-8,4,4),color);
                Fill(new(x+13,y-4,4,4),color);
            }
            if(bowls>=0)
            {
                var plate=new Rect(16,top+74,width,37);
                Fill(plate,Paper);
                GUI.Label(new(plate.x+12,plate.y+6,width-24,26),"F   Food bowls   "+bowls,ink);
            }
            GUI.Label(new(right.x+12,top+7,width-24,26),DayTime.Label(game.Clock.Timer?.Elapsed??0)+"   Sunset "+DayTime.Sunset,ink);
            Fill(new(right.x+12,top+45,width-24,5),new Color(.76f,.69f,.59f));
            Fill(new(right.x+12,top+45,(width-24)*(1-game.Clock.Normalized),5),
                game.Clock.IsFinalPhase?new Color(.66f,.21f,.13f):Green);
            // Wider than the other plates: "10/12" must fit on the line.
            var footer=new Rect(screenWidth-width-40,screenHeight-53,width+24,37);
            Fill(footer,Paper);
            GUI.Label(new(footer.x+12,footer.y+6,width,26),$"TAB   Field notes   {clues}/{total}",ink);
        }
    }
}
