// AI-assisted: written with Codex: the developer panel on F1. See Docs/prompt_log.md.

using System;
using Cursor = UnityEngine.Cursor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using WhereIsDave.AI;
using WhereIsDave.Investigation;
using WhereIsDave.Player;
using WhereIsDave.Core;

namespace WhereIsDave.Dev
{
    public sealed partial class DevPanel : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            if (!Debug.isDebugBuild) return;
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }

        static void Install(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Neighborhood" && scene.name != "DevGym" && scene.name != ParkLayout.SceneName) return;
            var host = new GameObject("Dev Panel (F1)");
            SceneManager.MoveGameObjectToScene(host, scene);
            host.AddComponent<DevPanel>();
        }

        GameManager game;
        PlayerController player;
        DaveBrain dave;
        Player.PlayerSettings tuning;
        PanelSettings settings;
        VisualElement root, frame, nav;
        ScrollView content;
        Label status, fps, info;
        Vector3 spawn;
        Quaternion facing;
        bool open, wasEnabled, showFps = true;
        float average = .016f;
        int page;
        readonly string[] tabs = { "General","Player","Dave","Time","Game","World","AI","NPC","Clues","LLM" };

        void Start()
        {
            foreach (var obj in gameObject.scene.GetRootGameObjects())
            {
                game ??= obj.GetComponentInChildren<GameManager>();
                player ??= obj.GetComponentInChildren<PlayerController>();
                dave ??= obj.GetComponentInChildren<DaveBrain>();
            }
            if (!game || !player || !dave) { enabled = false; return; }
            spawn = player.transform.position;
            facing = player.transform.rotation;
        }

        void Build()
        {
            settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet = Resources.Load<ThemeStyleSheet>("GymTheme");
            var doc = gameObject.AddComponent<UIDocument>();
            doc.panelSettings = settings;
            root = doc.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.styleSheets.Add(Resources.Load<StyleSheet>("GymPanel"));
            telemetry = Text(root, "", "telemetry");
            telemetry.pickingMode = PickingMode.Ignore;
            frame = Box(root, "panel");
            var top = Box(frame, "bar");
            Text(top,"WHERE'S DAVE?   /   DEV PANEL","title");
            fps = Text(top,"","accent");
            ActionButton(top,"X",Toggle);
            var main = Box(frame,"main");
            nav = new ScrollView();
            nav.AddToClassList("nav");
            main.Add(nav);
            for (int i = 0; i < tabs.Length; ++i)
            {
                int index = i;
                ActionButton(nav,tabs[i],()=>Select(index));
            }
            content = new ScrollView();
            content.AddToClassList("body");
            main.Add(content);
            var bottom = Box(frame,"bar");
            status = Text(bottom,"","accent");
            Text(bottom,"F1  /  Close","hint");

        }

        static VisualElement Box(VisualElement parent,string css)
        {
            var v = new VisualElement();
            v.AddToClassList(css);
            parent.Add(v);
            return v;
        }
        static Label Text(VisualElement parent,string value,string css)
        {
            var label = new Label(value);
            label.AddToClassList(css);
            parent.Add(label);
            return label;
        }
        static void ActionButton(VisualElement parent,string title,Action action)
        {
            parent.Add(new Button(action){text=title});
        }
        void Range(string name,float min,float max,float value,Action<float> change)
        {
            var slider = new Slider(min,max){value=value};
            var caption = Text(content,"","hint");
            void Display(float v) => caption.text = $"{name}     {v:0.##}";
            Display(value);
            slider.RegisterValueChangedCallback(e=>{change(e.newValue); Display(e.newValue);});
            content.Add(slider);
        }

        void Select(int index)
        {
            page = index;
            for(int i=0;i<tabs.Length;i++) nav.contentContainer[i].EnableInClassList("selected",i==page);
            content.Clear();
            content.scrollOffset = Vector2.zero;
            Text(content,tabs[index].ToUpperInvariant(),"heading");
            info = Text(content,"","hint");
            if (page==0 || page==3)
            {
                Range("Simulation speed",.25f,4,game.State==GameState.Playing ? Time.timeScale : 1f,v=>{
                    if(game.State==GameState.Playing) Time.timeScale=v;
                });
                var row = Box(content,"row");
                ActionButton(row,"Pause",()=>{game.Pause(); Select(page);});
                ActionButton(row,"Resume",()=>{game.Resume(); Select(page);});
                ActionButton(row,"Restart",game.RestartDay);
                if(page==3)
                {
                    ActionButton(content,"Advance 60 s",()=>game.Clock.Advance(60));
                    ActionButton(content,"Sunset",()=>game.Clock.Advance(game.Clock.Remaining));
                }
                else
                {
                    var topOptions = Box(content,"row");
                    var toggle = new Toggle("Show FPS"){value=showFps};
                    toggle.RegisterValueChangedCallback(e=>showFps=e.newValue);
                    topOptions.Add(toggle);
                    Tools();
                    Text(content,"QUICK ACTIONS","heading");
                }
            }
            if(page==1)
            {
                if (!tuning)
                {
                    tuning=Instantiate(player.Settings);
                    player.Configure(tuning,player.GetComponent<PlayerInputReader>(),Camera.main.transform);
                }
                Range("Walk speed",1,10,tuning.walkSpeed,v=>tuning.walkSpeed=v);
                Range("Run speed",1,16,tuning.runSpeed,v=>tuning.runSpeed=v);
                Range("Jump height",.1f,4,tuning.jumpHeight,v=>tuning.jumpHeight=v);
            }
            if(page<=2)
            {
                var row=Box(content,"row");
                ActionButton(row,"Go to Dave",()=>Move(dave.transform.position+Vector3.back*1.5f));
                ActionButton(row,"Reset player",()=>{Move(spawn); player.transform.rotation=facing;});
            }
            if(page==2)
            {
                Option(content,"Dave route",showRoute,DrawRoute);
                Option(content,"Distance",showDistance,v=>showDistance=v);
                ActionButton(content,"Call Dave (test)",()=>dave.StartGoToBowl(player.transform.position));
                ActionButton(content,"Hide (test)",dave.StartHide);
                if(!string.IsNullOrEmpty(dave.LastRecovery))Text(content,dave.LastRecovery,"accent");
                var recovery=player.GetComponent<RecoveryLoop>();
                if(recovery)Text(content,"Awareness: "+recovery.Senses.Level+" / "+recovery.Senses.Awareness.ToString("0.00"),"accent");
            }
            if(page==4)
            {
                ActionButton(content,"Wrong guess",game.RegisterWrongGuess);
                ActionButton(content,"Win",game.Win);
                ActionButton(content,"Lose at sunset",()=>game.Clock.Advance(game.Clock.Remaining));
                ActionButton(content,"Restart",game.RestartDay);
            }
            if(page==5)
            {
                string[] stations={"Movement","Clues","Dave","NPC","LLM"};
                foreach(var stop in StopMarker.Active)
                {
                    if(stop.gameObject.scene!=gameObject.scene || !stop.Definition) continue;
                    int n=stop.Definition.mapNumber;
                    string name=gameObject.scene.name=="DevGym"?stations[n-1]:stop.Definition.displayName;
                    ActionButton(content,$"0{n}    {name}",()=>Move(stop.Position));
                }
            }
            if(page==6)
            {
                Option(Box(content,"row"),"Dave route",showRoute,DrawRoute);
                Option(Box(content,"row"),"NavMesh",showMesh,DrawMesh);
                Text(content,"NEEDS AND LAST DECISION","heading");
                aiReadout=Text(content,"","hint");
                ActionButton(content,"Go to Dave",()=>Move(dave.transform.position+Vector3.back*1.5f));
            }
            else if(page==8) ClueTools();
            else if(page==7)
            {
                foreach(var w in FindObjectsByType<NpcWitness>(FindObjectsSortMode.None))
                {
                    var entries=w.Memory.Entries;
                    ActionButton(content,"Visit "+w.Prompt,()=>Move(w.transform.position+w.transform.forward*1.25f));
                    Text(content,entries.Count==0?"No sightings":entries.Count+" sightings / "+entries[^1],"accent");
                }
            }
            else if(page==9)
            {
                var talk=player.GetComponent<WitnessTalk>();
                if(talk)
                {
                    Text(content,talk.Status,"accent");
                    Text(content,"Local requests left: "+talk.budget,"accent");
                    Option(content,"Offline templates",talk.Offline,talk.SetOffline);
                }
            }
        }

        void Move(Vector3 point)
        {
            var cc=player.GetComponent<CharacterController>();
            cc.enabled=false;
            player.transform.position=point+Vector3.up*.15f;
            cc.enabled=true;
        }

        public void Toggle()
        {
            if(root==null) Build();
            open=!open;
            frame.style.display=open?DisplayStyle.Flex:DisplayStyle.None;
            if(open)
            {
                if(!flying) wasEnabled=player.enabled;
                player.enabled=false;
                Select(page);
            }
            else player.enabled=wasEnabled && !flying;
            UpdateCursor();
        }

        void UpdateCursor()
        {
            bool unlocked=open || game.State!=GameState.Playing;
            Cursor.lockState=unlocked?CursorLockMode.None:CursorLockMode.Locked;
            Cursor.visible=unlocked;
        }

        void Update()
        {
            if(Keyboard.current?.f1Key.wasPressedThisFrame==true) Toggle();
        }

        Label aiReadout;
        float refreshAt;
        void LateUpdate()
        {
            InspectWorld();
            if(!open) return;
            if(Cursor.lockState!=CursorLockMode.None || !Cursor.visible) UpdateCursor();
            float scale=Mathf.Clamp(Mathf.Min(Screen.width/840f,(Screen.height-190)/510f),.35f,1.15f);
            if (!Mathf.Approximately(settings.scale,scale)) settings.scale=scale;
            frame.style.top=Mathf.Max(Mathf.Min(190,Screen.height*.5f),(Screen.height-580*scale)/2)/scale;
            frame.style.bottom=12/scale;
            average=Mathf.Lerp(average,Time.unscaledDeltaTime,.1f);
            fps.text=showFps?$"{1/Mathf.Max(.001f,average):0} FPS":"";
            status.text=$"{gameObject.scene.name}    /    {game.State}    /    {game.Clock.Remaining:0}s";
            if(page==6 && aiReadout!=null && Time.unscaledTime>=refreshAt)
            {
                refreshAt=Time.unscaledTime+.2f;
                var utility=dave.Utility;
                var needs=utility.Needs;
                string report=$"Hunger {needs.hunger:P0}      Sleep {needs.sleep:P0}      Curiosity {needs.curiosity:P0}      Social {needs.sociability:P0}\n";
                report+=utility.Scores.Count==0 ? "Evaluating" : utility.UsedFallback ? "Low scores / random choice" : "Highest score";
                foreach(var pair in utility.Scores)
                    report+=$"\n{(pair.Key==dave.TargetStop ? "> " : "   ")}{pair.Key.Definition.displayName}     {pair.Value:0.000}";
                var learning = utility.Adaptation;
                if (learning != null)
                {
                    var camp = learning.ActiveCamp(Time.time);
                    report += $"\nLearning: {learning.SuccessfulChases} successful pursuits / {learning.SuccessfulBowls} successful bowls";
                    report += $"\nExtra escapes: {learning.BonusEscapes}  /  Camp avoidance: {(camp ? camp.name : "None")}";
                }
                aiReadout.text=report;
            }
            info.text=page==2 || page==6 ? $"Dave   {Distance:0.0} m    /    {dave.State}    /    {dave.TargetStop?.name ?? "Idle"}" :
                $"XYZ  {player.transform.position:F1}    /    Guesses  {game.WrongGuesses}/{game.MaxWrongGuesses}    /    {Time.timeScale:0.##}x";
        }

        void OnDestroy()
        {
            if(wire) Destroy(wire);
            if(meshInk) Destroy(meshInk);
            if(routeInk) Destroy(routeInk);
            if(tuning) Destroy(tuning);
            if(settings) Destroy(settings);
        }
    }
}
