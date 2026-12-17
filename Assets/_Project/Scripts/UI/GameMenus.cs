// AI-assisted: Codex. See Docs/prompt_log.md.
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
        bool title,settingsOpen,confirmExit,changingScene;
        float volume,lookScale;
        bool fullScreen;
        static readonly Color Shade=new(.06f,.13f,.11f,.75f);
        static readonly Color Edge=new(.76f,.69f,.58f);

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
            lookScale=GamePreferences.LookScale;
            fullScreen=GamePreferences.FullScreen;
            settingsOpen=true;
        }

        void OnGUI()
        {
            if(changingScene || (!title && (!game || game.State==GameState.Playing)))return;
            GUI.depth=-30;
            float scale=Mathf.Clamp(Mathf.Min(Screen.width/960f,Screen.height/670f),.55f,1.45f);
            var previous=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1))*previous;
            float w=Screen.width/scale,h=Screen.height/scale;
            if(title)DrawTitle(w,h);
            else DrawGamePanel(w,h);
            GUI.matrix=previous;
        }

        void DrawTitle(float width,float height)
        {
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
                if(Button(new(0,285,content,46),"Settings"))OpenSettings();
                if(Button(new(0,342,content,46),"Quit"))confirmExit=true;
                GUI.Label(new(2,409,content,38),"WASD  Move    E  Interact    Tab  Field notes",FieldUI.Label(13,FieldUI.Ink));
            }
            GUI.EndGroup();
            GUI.enabled=true;
            if(confirmExit)DrawConfirm(width,height,true);
        }

        void DrawGamePanel(float width,float height)
        {
            bool paused=game.State==GameState.Paused;
            bool won=game.State==GameState.Won;
            FieldUI.Fill(new(0,0,width,height),Shade);
            float panel=Mathf.Min(settingsOpen?510:484,width-32);
            float tall=settingsOpen?370:320;
            var box=new Rect((width-panel)/2,(height-tall)/2,panel,tall);
            FieldUI.Fill(box,FieldUI.Paper);
            FieldUI.Fill(new(box.x,box.y,panel,5),FieldUI.Gold);
            GUI.enabled=!confirmExit;
            GUI.BeginGroup(new Rect(box.x+28,box.y+27,panel-56,tall-43));
            float content=panel-56;
            if(settingsOpen)DrawSettings(content,0);
            else if(paused)
            {
                GUI.Label(new(0,0,content,54),"Paused",FieldUI.Label(38,FieldUI.Green,true));
                GUI.Label(new(0,61,content,30),FieldUI.TimeLabel(game.Clock.Remaining)+" until sunset",FieldUI.Label(17,FieldUI.Ink));
                if(Button(new(0,103,content,52),"Resume",true))game.Resume();
                if(Button(new(0,166,content,44),"Settings"))OpenSettings();
                if(Button(new(0,221,content,44),"Main menu"))confirmExit=true;
            }
            else
            {
                if(!actor)actor=FindAnyObjectByType<Interactor>();
                string headline=won?"Dave is home!":game.LoseReason==LoseReason.WrongGuesses?"Out of guesses":"The sun has set";
                string detail=won?"You brought Dave back to Kaelen.":"Try again tomorrow. Your clues and witness notes will be here.";
                GUI.Label(new(0,0,content,53),headline,FieldUI.Label(37,FieldUI.Green,true));
                GUI.Label(new(0,61,content,62),detail,FieldUI.Label(18,FieldUI.Ink));
                if(actor)GUI.Label(new(0,127,content,30),
                    $"Day {actor.Book.Day}   /   {actor.Book.Clues.Count} clues   /   {actor.Book.Statements.Count} statements",
                    FieldUI.Label(14,FieldUI.Ink,true));
                if(Button(new(0,169,content,48),"Try another day",true))game.RestartDay();
                if(Button(new(0,228,content,42),"Main menu"))confirmExit=true;
            }
            GUI.EndGroup();
            GUI.enabled=true;
            if(confirmExit)DrawConfirm(width,height,false);
        }

        void DrawSettings(float width,float y)
        {
            string volumeLabel=Mathf.RoundToInt(volume*100)+"%";
            string lookLabel=lookScale.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture);
            GUI.Label(new(0,y,width,50),"Settings",FieldUI.Label(37,FieldUI.Green,true));
            GUI.Label(new(0,y+60,width,28),$"Master volume   {volumeLabel}",FieldUI.Label(18,FieldUI.Ink,true));
            volume=GUI.HorizontalSlider(new(2,y+92,width-4,28),volume,0,1);
            GUI.Label(new(0,y+133,width,28),$"Camera sensitivity   {lookLabel}×",FieldUI.Label(18,FieldUI.Ink,true));
            lookScale=GUI.HorizontalSlider(new(2,y+165,width-4,28),lookScale,GamePreferences.MinLook,GamePreferences.MaxLook);
            fullScreen=GUI.Toggle(new(1,y+204,width-2,30),fullScreen," Fullscreen",FieldUI.ToggleStyle());
            if(Application.isEditor)GUI.Label(new(0,y+232,width,23),"Fullscreen applies in the standalone game.",FieldUI.Label(12,FieldUI.Ink));
            float half=(width-12)*.5f;
            if(Button(new(0,y+270,half,43),"Back"))settingsOpen=false;
            if(Button(new(half+12,y+270,half,43),"Apply",true))
            {
                GamePreferences.Apply(volume,lookScale,fullScreen);
                settingsOpen=false;
            }
        }

        void DrawConfirm(float width,float height,bool quit)
        {
            FieldUI.Fill(new(0,0,width,height),Shade);
            float w=Mathf.Min(width-36,436);
            var r=new Rect((width-w)/2,(height-184)/2,w,184);
            FieldUI.Fill(r,FieldUI.Paper);
            GUI.Label(new(r.x+20,r.y+15,w-40,44),quit?"Quit Where’s Dave?":"Return to main menu?",
                FieldUI.Label(25,FieldUI.Green,true));
            if(!quit)GUI.Label(new(r.x+20,r.y+63,w-40,44),"Leaving ends this search and clears its field notes.",FieldUI.Label(16,FieldUI.Ink));
            float buttonWidth=(w-52)*.5f;
            if(Button(new(r.x+20,r.y+120,buttonWidth,43),"Cancel"))confirmExit=false;
            if(Button(new(r.x+32+buttonWidth,r.y+120,buttonWidth,43),quit?"Quit":"Leave",true))
            {
                if(quit)Application.Quit();
                else ReturnToMenu();
            }
        }

        static bool Button(Rect rect,string label,bool primary=false)
        {
            var pointer=Event.current.mousePosition;
            var bg=primary?FieldUI.Green:FieldUI.Paper;
            if(rect.Contains(pointer))bg=primary?new Color(.16f,.40f,.32f):new Color(.94f,.85f,.68f);
            FieldUI.Fill(rect,bg);
            if(!primary)FieldUI.Fill(new(rect.x,rect.yMax-1,rect.width,1),Edge);
            var style=new GUIStyle(GUIStyle.none)
            {
                alignment=TextAnchor.MiddleCenter,
                fontSize=18,
                fontStyle=FontStyle.Bold
            };
            Color ink=primary?Color.white:FieldUI.Ink;
            style.normal.textColor=ink;
            style.hover.textColor=ink;
            style.active.textColor=ink;
            style.focused.textColor=ink;
            bool clicked=GUI.Button(rect,label,style);
            if(clicked)ParkAudio.Current?.Play(AudioCue.Click,.55f);
            return clicked;
        }
    }
}
