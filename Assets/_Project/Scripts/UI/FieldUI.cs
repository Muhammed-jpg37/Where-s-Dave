// AI-assisted: Codex. See Docs/prompt_log.md.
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
            style.normal.textColor=color;
            return style;
        }
        public static GUIStyle ToggleStyle()
        {
            var style=new GUIStyle(GUI.skin.toggle){fontSize=18,fontStyle=FontStyle.Bold};
            foreach(var state in new[]{style.normal,style.hover,style.active,style.focused,
                style.onNormal,style.onHover,style.onActive,style.onFocused})state.textColor=Ink;
            return style;
        }
        public static string TimeLabel(float time)
        {
            int seconds=Mathf.Max(0,Mathf.CeilToInt(time));
            return $"{seconds/60:00}:{seconds%60:00}";
        }
        public static void Hud(GameManager game,int clues,int total,int bowls)
        {
            int width=Mathf.Min(214,Screen.width/3);
            float top=Debug.isDebugBuild?104:16;
            var ink=Label(16,Ink,true);
            var left=new Rect(16,top,width,66);
            var right=new Rect(Screen.width-width-16,top,width,66);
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
            GUI.Label(new(right.x+12,top+7,width-24,26),"SUNSET   "+TimeLabel(game.Clock.Remaining),ink);
            Fill(new(right.x+12,top+45,width-24,5),new Color(.76f,.69f,.59f));
            Fill(new(right.x+12,top+45,(width-24)*(1-game.Clock.Normalized),5),
                game.Clock.Remaining<=60?new Color(.66f,.21f,.13f):Green);
            var footer=new Rect(Screen.width-width-16,Screen.height-53,width,37);
            Fill(footer,Paper);
            GUI.Label(new(footer.x+12,footer.y+6,width-24,26),$"TAB   Field notes   {clues}/{total}",ink);
        }
    }
}
