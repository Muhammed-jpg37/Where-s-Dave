// AI-assisted: written with Codex: title, credits, pause, settings and ending menus; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using UnityEngine;
using UnityEngine.SceneManagement;
using WhereIsDave.Core;
using WhereIsDave.Investigation;

namespace WhereIsDave.UI
{
    public sealed class GameMenus : MonoBehaviour
    {
        GameManager game;
        Interactor actor;
        Texture2D artwork;
        bool title,settingsOpen,creditsOpen,confirmExit,quitting,changingScene;
        Vector2 creditsScroll;
        float volume,music,effects,lookScale;
        bool fullScreen;
        static readonly Color Shade=new(.06f,.13f,.11f,.75f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            SceneManager.sceneLoaded-=Install;
            SceneManager.sceneLoaded+=Install;
        }

        static void Install(Scene scene,LoadSceneMode mode)
        {
            bool main=scene.name==ProjectInfo.SceneMainMenu;
            var manager=GameManager.Current;
            if(!main && (!manager || manager.gameObject.scene!=scene))return;
            var menu=new GameObject("Game Menus").AddComponent<GameMenus>();
            SceneManager.MoveGameObjectToScene(menu.gameObject,scene);
            menu.game=main?null:manager;
            menu.title=main;
            if(menu.title)
            {
                menu.artwork=Resources.Load<Texture2D>("Menu/ParkArtwork");
                Cursor.lockState=CursorLockMode.None;
                Cursor.visible=true;
            }
            else manager.StateChanged+=menu.StateChanged;
        }

        void OnDestroy()
        {
            if(game)game.StateChanged-=StateChanged;
        }

        void StateChanged(GameState before,GameState after)
        {
            settingsOpen=false;
            confirmExit=false;
        }

        public void StartSearch()=>Navigate(ParkLayout.SceneName);
        public void ReturnToMenu()=>Navigate(ProjectInfo.SceneMainMenu);

        void Navigate(string scene)
        {
            if(changingScene)return;
            changingScene=true;
            SceneManager.LoadScene(scene);
        }

        public void OpenSettings()
        {
            volume=GamePreferences.Volume;
            music=GamePreferences.Music;
            effects=GamePreferences.Effects;
            lookScale=GamePreferences.LookScale;
            fullScreen=GamePreferences.FullScreen;
            settingsOpen=true;
        }

        void OnGUI()
        {
            if(changingScene || (!title && (!game || game.State==GameState.Playing)))return;
            GUI.depth=-30;
            float scale=Mathf.Clamp(Mathf.Min(Screen.width/960f,Screen.height/670f),.55f,4f);
            var previous=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1))*previous;
            float w=Screen.width/scale,h=Screen.height/scale;
            if(title)DrawTitle(w,h);
            else DrawGamePanel(w,h);
            GUI.matrix=previous;
        }

        public void OpenCredits()
        {
            creditsScroll=Vector2.zero;
            creditsOpen=true;
        }

        void DrawCredits(float width,float height)
        {
            FieldUI.Fill(new(0,0,width,height),FieldUI.Paper);
            float w=Mathf.Min(760,width-48),x=(width-w)/2;
            GUI.Label(new(x,20,w-130,50),"Credits",FieldUI.Label(37,FieldUI.Green,true));
            if(Button(new(x+w-120,24,120,42),"Back",true))creditsOpen=false;
            var text=new GUIContent(StoryLines.Current.credits);
            var style=FieldUI.Label(17,FieldUI.Ink);
            var view=new Rect(x,82,w,height-98);
            creditsScroll=GUI.BeginScrollView(view,creditsScroll,new Rect(0,0,w-22,style.CalcHeight(text,w-22)));
            GUI.Label(new(0,0,w-22,style.CalcHeight(text,w-22)),text,style);
            GUI.EndScrollView();
        }

        void AskToLeave(bool quit)
        {
            quitting=quit;
            confirmExit=true;
        }

        void DrawTitle(float width,float height)
        {
            if(creditsOpen){DrawCredits(width,height);return;}
            FieldUI.Fill(new(0,0,width,height),FieldUI.Paper);
            float panel=Mathf.Min(420,width*.49f);
            if(artwork)
            {
                var area=new Rect(panel,0,width-panel,height);
                GUI.BeginGroup(area);
                // Keep the central park in view and leave the sketch's title outside the crop.
                GUI.DrawTextureWithTexCoords(new(0,0,area.width,area.height),artwork,new Rect(.25f,.04f,.67f,.77f));
                GUI.EndGroup();
            }
            else FieldUI.Fill(new(panel,0,width-panel,height),FieldUI.Green);
            FieldUI.Fill(new(panel-3,0,3,height),FieldUI.Gold);
            float margin=Mathf.Min(42,panel*.11f);
            float top=Mathf.Max(14,(height-450)/2);
            GUI.enabled=!confirmExit;
            GUI.BeginGroup(new Rect(margin,top,panel-margin*2,height-top-14));
            float content=panel-margin*2;
            if(settingsOpen)DrawSettings(content,0);
            else
            {
                GUI.Label(new(0,0,content,126),"Where’s\nDave?",FieldUI.Label(Mathf.RoundToInt(Mathf.Min(57,content*.2f)),FieldUI.Green,true));
                GUI.Label(new(2,142,content,60),"Find Dave before sunset and bring him home to Kaelen.",FieldUI.Label(19,FieldUI.Ink));
                if(Button(new(0,219,content,54),"Play",true))StartSearch();
                float half=(content-12)*.5f;
                if(Button(new(0,285,half,46),"Settings"))OpenSettings();
                if(Button(new(half+12,285,half,46),"Credits"))OpenCredits();
                if(Button(new(0,342,content,46),"Quit"))AskToLeave(true);
                GUI.Label(new(2,402,content,46),"WASD Move     Shift Run     Space Jump     E Interact\nF Food bowl     Tab Field notes     Esc Pause",FieldUI.Label(13,FieldUI.Ink));
            }
            GUI.EndGroup();
            GUI.enabled=true;
            if(confirmExit)DrawConfirm(width,height);
        }

        void DrawGamePanel(float width,float height)
        {
            bool paused=game.State==GameState.Paused;
            bool won=game.State==GameState.Won;
            FieldUI.Fill(new(0,0,width,height),won?new Color(Shade.r,Shade.g,Shade.b,.12f):Shade);
            float panel=Mathf.Min(won && !settingsOpen?760:settingsOpen?510:484,width-32);
            float tall=settingsOpen?370:won?312:338;
            // The ending leaves the upper part of the picture free for Dave and Kaelen.
            var box=new Rect((width-panel)/2,won?height-tall-14:(height-tall)/2,panel,tall);
            FieldUI.Fill(box,FieldUI.Paper);
            FieldUI.Fill(new(box.x,box.y,panel,5),FieldUI.Gold);
            GUI.enabled=!confirmExit;
            GUI.BeginGroup(new Rect(box.x+28,box.y+27,panel-56,tall-43));
            float content=panel-56;
            if(settingsOpen)DrawSettings(content,0);
            else if(paused)
            {
                GUI.Label(new(0,0,content,54),"Paused",FieldUI.Label(38,FieldUI.Green,true));
                GUI.Label(new(0,61,content,30),"It is "+DayTime.Label(game.Clock.Timer?.Elapsed??0)+". The sun sets at "+DayTime.Sunset+".",FieldUI.Label(17,FieldUI.Ink));
                if(Button(new(0,103,content,52),"Resume",true))game.Resume();
                if(Button(new(0,166,content,44),"Settings"))OpenSettings();
                float half=(content-12)*.5f;
                if(Button(new(0,221,half,44),"Main menu"))AskToLeave(false);
                if(Button(new(half+12,221,half,44),"Quit game"))AskToLeave(true);
            }
            else
            {
                if(!actor)actor=FindAnyObjectByType<Interactor>();
                string headline=won?"Dave is home!":game.LoseReason==LoseReason.WrongGuesses?"Out of guesses":"The sun has set";
                string detail=won?StoryLines.Current.won:game.LoseReason==LoseReason.WrongGuesses?StoryLines.Current.guesses:StoryLines.Current.sunset;
                GUI.Label(new(0,won?-10:0,content,53),headline,FieldUI.Label(won?32:37,FieldUI.Green,true));
                GUI.Label(new(0,won?44:56,content,won?150:88),detail,FieldUI.Label(won?16:17,FieldUI.Ink));
                if(actor)GUI.Label(new(0,won?192:148,content,30),
                    $"Day {actor.Book.Day}   /   {Count(actor.Book.Clues.Count,"clue")}   /   {Count(actor.Book.Statements.Count,"statement")}",
                    FieldUI.Label(14,FieldUI.Ink,true));
                float half=(content-12)*.5f,row=won?222:190;
                if(Button(new(0,row,won?half:content,46),won?"Play another day":"Try another day",true))game.RestartDay();
                if(Button(won?new(half+12,row,half,46):new(0,row+56,content,42),"Main menu"))AskToLeave(false);
            }
            GUI.EndGroup();
            GUI.enabled=true;
            if(confirmExit)DrawConfirm(width,height);
        }

        static float Slider(Rect area,string label,float value,float min,float max)
        {
            GUI.Label(new(area.x,area.y,area.width,26),label,FieldUI.Label(17,FieldUI.Ink,true));
            return GUI.HorizontalSlider(new(area.x+2,area.y+28,area.width-4,18),value,min,max);
        }

        void DrawSettings(float width,float y)
        {
            string lookLabel=lookScale.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture);
            GUI.Label(new(0,y,width,50),"Settings",FieldUI.Label(37,FieldUI.Green,true));
            volume=Slider(new(0,y+52,width,46),$"Master volume   {Mathf.RoundToInt(volume*100)}%",volume,0,1);
            float column=(width-20)*.5f;
            music=Slider(new(0,y+102,column,46),$"Music   {Mathf.RoundToInt(music*100)}%",music,0,1);
            effects=Slider(new(column+20,y+102,column,46),$"Effects   {Mathf.RoundToInt(effects*100)}%",effects,0,1);
            lookScale=Slider(new(0,y+152,width,46),$"Camera sensitivity   {lookLabel}×",lookScale,GamePreferences.MinLook,GamePreferences.MaxLook);
            fullScreen=GUI.Toggle(new(1,y+206,width-2,30),fullScreen," Fullscreen",FieldUI.ToggleStyle());
            if(Application.isEditor)GUI.Label(new(0,y+232,width,23),"Fullscreen applies in the standalone game.",FieldUI.Label(12,FieldUI.Ink));
            float half=(width-12)*.5f;
            if(Button(new(0,y+270,half,43),"Back"))settingsOpen=false;
            if(Button(new(half+12,y+270,half,43),"Apply",true))
            {
                GamePreferences.Apply(volume,music,effects,lookScale,fullScreen);
                settingsOpen=false;
            }
        }

        void DrawConfirm(float width,float height)
        {
            FieldUI.Fill(new(0,0,width,height),Shade);
            float w=Mathf.Min(width-36,436);
            var r=new Rect((width-w)/2,(height-184)/2,w,184);
            FieldUI.Fill(r,FieldUI.Paper);
            GUI.Label(new(r.x+20,r.y+15,w-40,44),quitting?"Quit Where’s Dave?":"Return to main menu?",
                FieldUI.Label(25,FieldUI.Green,true));
            if(!title)GUI.Label(new(r.x+20,r.y+63,w-40,44),"Leaving ends this search and clears its field notes.",FieldUI.Label(16,FieldUI.Ink));
            float buttonWidth=(w-52)*.5f;
            if(Button(new(r.x+20,r.y+120,buttonWidth,43),"Cancel"))confirmExit=false;
            if(Button(new(r.x+32+buttonWidth,r.y+120,buttonWidth,43),quitting?"Quit":"Leave",true))
            {
                if(quitting)Application.Quit();
                else ReturnToMenu();
            }
        }

        static string Count(int n,string word)=>n+" "+word+(n==1?"":"s");
        static bool Button(Rect rect,string label,bool primary=false)=>FieldUI.Button(rect,label,primary,18);
    }
}
