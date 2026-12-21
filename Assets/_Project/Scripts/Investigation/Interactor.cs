// AI-assisted: written with Codex: the E key, prompts, HUD calls and the notebook window; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using WhereIsDave.Player;
using WhereIsDave.Core;
using WhereIsDave.UI;
using WhereIsDave.AI;
using UnityEngine.InputSystem;

namespace WhereIsDave.Investigation
{
    public sealed class Interactor : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            SceneManager.sceneLoaded -= Install;
            SceneManager.sceneLoaded += Install;
        }
        static void Install(Scene scene, LoadSceneMode mode)
        {
            if (scene.name!="Neighborhood" && scene.name!="DevGym" && scene.name!=ParkLayout.SceneName && scene.name!="TestRange") return;
            foreach (var root in scene.GetRootGameObjects())
            {
                var player=root.GetComponentInChildren<PlayerController>();
                if (player && !player.GetComponent<Interactor>()) player.gameObject.AddComponent<Interactor>();
            }
        }

        public Notebook Book { get; private set; } = new();
        public ClueObject[] Items { get; private set; }
        public float Range { get; set; }
        public bool ShowRadius { get; set; }
        public float Elapsed => game && game.Clock.Timer!=null ? game.Clock.Timer.Elapsed : Time.timeSinceLevelLoad;
        public event Action<IInteractable> TargetChanged;
        PlayerInputReader input;
        PlayerController player;
        GameManager game;
        RecoveryLoop recovery;
        IInteractable target;
        Collider[] hits=new Collider[32];
        bool journal;
        int page;
        Vector2 scroll;
        readonly NotebookMap map=new();
        readonly NotebookWitnesses witnessPage=new();
        LineRenderer ring;
        Material ink;
        float noticeUntil;
        string notice;
        bool CanUse => input && !input.InDialogue && player && player.enabled && (!game || game.State==GameState.Playing);

        void Start()
        {
            player=GetComponent<PlayerController>();
            input=GetComponent<PlayerInputReader>();
            game=GameManager.Current;
            if(game)Book=game.TakeRestartNotebook()??Book;
            Range=player.Settings.interactionRange;
            var defs=Resources.LoadAll<ClueDefinition>("DaveClues").OrderBy(c=>c.id).ToArray();
            Items=new ClueObject[defs.Length];
            for (int i=0;i<defs.Length;i++)
            {
                var c=defs[i];
                Vector3 point=new Vector3(c.mapPosition.x,.18f,c.mapPosition.y);
                string place=c.location;
                if(gameObject.scene.name=="DevGym")
                {
                    point=new Vector3(-10+(i%4)*2,.2f,3-(i/4)*2);
                    place="DevGym / Clues";
                }
                else if(gameObject.scene.name==ParkLayout.SceneName && int.TryParse(c.id,out int number)
                    && number>0 && number<=ParkLayout.Clues.Length)
                {
                    point=ParkLayout.Clues[number-1];
                }
                else if(gameObject.scene.name=="TestRange")
                {
                    point=transform.position+transform.forward*(2+i/4*2)+transform.right*(i%4-1)*2;
                    point.y=.2f;
                    place="TestRange";
                }
                var obj=Instantiate(c.model,point,Quaternion.identity);
                SceneManager.MoveGameObjectToScene(obj,gameObject.scene);
                obj.name=c.id+"  "+c.title;
                Items[i]=obj.AddComponent<ClueObject>();
                Items[i].Initialize(c,place);
                if(Book.Has(c))obj.SetActive(false);
            }
            if(game && gameObject.scene.name!="TestRange")
            {
                NpcWitness.Install(this);
                gameObject.AddComponent<KaelenHints>().Bind(game,Book);
                var cat=FindAnyObjectByType<DaveBrain>();
                if(cat)
                {
                    recovery=gameObject.AddComponent<RecoveryLoop>();
                    recovery.Bind(cat,game,player,Book);
                    input.BowlPressed+=PlaceBowl;
                    if(gameObject.scene.name==ParkLayout.SceneName)
                    {
                        gameObject.AddComponent<Reunion>().Bind(game,cat);
                        if(Book.Day==1)
                        {
                            gameObject.AddComponent<TutorialTips>().Bind(this,recovery,cat);
                            if(StoryIntro.Enabled)gameObject.AddComponent<StoryIntro>().Open(game,input);
                        }
                    }
                }
            }
            input.InteractPressed+=Interact;
            input.NotebookPressed+=ToggleBook;
        }

        void OnDestroy()
        {
            if(input) { input.InteractPressed-=Interact; input.NotebookPressed-=ToggleBook; input.BowlPressed-=PlaceBowl; }
            if(ink) Destroy(ink);
        }

        void ToggleBook()
        {
            if(!CanUse) return;
            SetJournal(!journal);
        }

        void SetJournal(bool value)
        {
            if(journal==value) return;
            journal=value;
            if(value)ParkAudio.Current?.Play(AudioCue.Paper,.7f);
            input.InNotebook=value;
            page=0;
            scroll=Vector2.zero;
            if(value || CanUse)
            {
                Cursor.lockState=value?CursorLockMode.None:CursorLockMode.Locked;
                Cursor.visible=value;
            }
        }

        IInteractable Nearest()
        {
            if(!CanUse || journal) return null;
            Vector3 origin=transform.position;
            int n;
            while((n=Physics.OverlapSphereNonAlloc(origin,Range,hits,~0,QueryTriggerInteraction.Collide))==hits.Length)
                Array.Resize(ref hits,hits.Length*2);
            IInteractable best=null;
            float limit=Range*Range;
            for(int i=0;i<n;i++)
            {
                var candidate=hits[i].GetComponent<IInteractable>();
                if(candidate==null || hits[i].gameObject.scene!=gameObject.scene) continue;
                float dist=(candidate.Point-origin).sqrMagnitude;
                // A passing trail must never block a fixed clue.
                if(best is ClueObject && candidate is not ClueObject) continue;
                if(candidate is ClueObject && best is not ClueObject) limit=Range*Range;
                if(best is NpcWitness && candidate is not ClueObject && candidate is not NpcWitness) continue;
                if(candidate is NpcWitness && best is not NpcWitness) limit=Range*Range;
                if(dist>limit) continue;
                if(Physics.Linecast(origin+Vector3.up, candidate.Point, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
                limit=dist;
                best=candidate;
            }
            return best;
        }

        void Update()
        {
            if(journal && Keyboard.current?.qKey.wasPressedThisFrame==true) SelectPage((page+1)%4);
            var next=Nearest();
            if(next!=target) { target=next; TargetChanged?.Invoke(next); }
            if(journal && !CanUse) SetJournal(false);
            if(ShowRadius) RenderRange();
            else if(ring) ring.enabled=false;
        }

        void PlaceBowl()
        {
            if(CanUse && !journal && recovery) recovery.PlaceBowl();
        }

        void Interact()
        {
            if(CanUse && !journal && recovery && recovery.Invite())return;
            TryInspect();
        }
        public bool TryInspect()
        {
            var item=Nearest();
            if(item==null || !item.Inspect(this)) return false;
            if(item is NpcWitness or KittenNest) { noticeUntil=0; return true; }
            bool earned=item is ClueObject && recovery && recovery.BowlsPerFind>0;
            notice="+  "+item.Prompt+(earned?"     /     +"+recovery.BowlsPerFind+" bowl":"")+"     /     TAB";
            noticeUntil=Time.unscaledTime+2;
            ParkAudio.Current?.Play(AudioCue.Clue,.6f);
            if(item is ClueObject clue && clue.Definition.bell)ParkAudio.Current?.Play(AudioCue.Collar,.56f);
            return true;
        }

        void RenderRange()
        {
            if(!ring)
            {
                var child=new GameObject("Inspection radius");
                child.transform.SetParent(transform,false);
                ring=child.AddComponent<LineRenderer>();
                ring.sharedMaterial=ink=new Material(Shader.Find("Universal Render Pipeline/Lit"));
                ink.color=Color.cyan;
                ring.loop=true;
                ring.widthMultiplier=.045f;
                ring.positionCount=64;
            }
            ring.enabled=true;
            for(int i=0;i<ring.positionCount;i++)
            {
                float a=i*2*Mathf.PI/ring.positionCount;
                ring.SetPosition(i,transform.position+new Vector3(Mathf.Cos(a)*Range,.08f,Mathf.Sin(a)*Range));
            }
        }

        public void ResetClues()
        {
            Book.Clear();
            foreach(var item in Items) item.ResetPlacement();
            Physics.SyncTransforms();
            noticeUntil=0;
        }

        void OnGUI()
        {
            if(Items==null || !player.enabled) return;
            if(game && game.State!=GameState.Playing)return;
            using var screen=FieldUI.Scaled(out viewWidth,out viewHeight);
            if(journal){ DrawNotebook(viewWidth,viewHeight); return; }
            if(game && game.Clock) FieldUI.Hud(game,Book.Clues.Count,Items.Length,recovery?recovery.BowlsLeft:-1,viewWidth,viewHeight);
            if(!CanUse) return;
            if(recovery && !string.IsNullOrEmpty(recovery.Prompt)){Banner(recovery.Prompt);return;}
            if (Time.unscaledTime < noticeUntil)
                Banner(notice);
            else if (target != null)
                Banner((target is NpcWitness?"[E]   Talk    /    ":"[E]   Inspect    /    ") + target.Prompt);
            else if(recovery && recovery.CanFeedNearby)Banner("[F]   Place food bowl");
        }

        void SelectPage(int index)
        {
            if(page==index) return;
            page=index;
            scroll=Vector2.zero;
        }

        void DrawNotebook(float screenWidth,float screenHeight)
        {
            float width=Mathf.Min(800,screenWidth-24);
            float height=Mathf.Min(600,screenHeight-32);
            var bounds=new Rect((screenWidth-width)/2,(screenHeight-height)/2,width,height);
            FieldUI.Fill(new(0,0,screenWidth,screenHeight),new Color(.10f,.09f,.08f,.46f));
            GUI.BeginGroup(bounds);
            FieldUI.Fill(new(0,0,width,height),FieldUI.Paper);
            FieldUI.Fill(new(0,0,width,68),FieldUI.Green);
            GUI.Label(new(22,15,width-162,36),"Field notes    /    Day "+Book.Day,FieldUI.Label(27,Color.white,true));
            if(FieldUI.Button(new(width-128,18,106,32),"Close  [Tab]")) SetJournal(false);
            string[] tabs={"Clues","Witnesses","Map","Guesses"};
            float tabWidth=(width-48)/tabs.Length;
            for(int j=0;j<tabs.Length;j++)
            {
                var area=new Rect(22+j*tabWidth,80,tabWidth-6,33);
                if(FieldUI.Button(area,tabs[j],j==page)) SelectPage(j);
            }
            var view=new Rect(22,131,width-44,height-152);
            if(page==2) DrawMap(view);
            else if(page==3) DrawGuesses(view);
            else if(page==1) witnessPage.Draw(view,Book,ref scroll);
            else DrawClues(view);
            GUI.EndGroup();
        }

        void DrawClues(Rect view)
        {
            var title=FieldUI.Label(17,FieldUI.Ink,true);
            var body=FieldUI.Label(15,FieldUI.Ink);
            int count=Book.Clues.Count;
            bool track=Book.LastTrack.HasValue;
            const float entryHeight=76;
            float width=view.width-20;
            scroll=GUI.BeginScrollView(view,scroll,new Rect(0,0,width,Mathf.Max(view.height-1,(count+(track?1:0))*entryHeight)));
            if(count==0 && !track)
                GUI.Label(new(4,6,width-8,60),"Inspect clues with E to fill these pages.",body);
            for(int i=0;i<count;i++)
            {
                var entry=Book.Clues[i];
                float y=i*entryHeight;
                FieldUI.Fill(new(0,y,width,1),FieldUI.Edge);
                GUI.Label(new(4,y+5,width-8,28),entry.clue.title+"   /   "+entry.place,title);
                GUI.Label(new(4,y+31,width-8,43),entry.clue.observation,body);
            }
            if(track && Book.LastTrack is { } recent)
                GUI.Label(new(4,count*entryHeight+6,width-8,64),"Latest trail   "+DayTime.Label(recent.time)+"\n"+recent.text,body);
            GUI.EndScrollView();
        }

        void DrawGuesses(Rect view)
        {
            float width=view.width-20;
            scroll=GUI.BeginScrollView(view,scroll,new Rect(0,0,width,Mathf.Max(view.height-1,Book.Guesses.Count*38)));
            var style=FieldUI.Label(16,FieldUI.Ink,true);
            if(Book.Guesses.Count==0)GUI.Label(new(4,6,width,38),"Visit a stop and submit a guess from the map.",style);
            for(int i=0;i<Book.Guesses.Count;i++)
            {
                var entry=Book.Guesses[Book.Guesses.Count-1-i];
                GUI.Label(new(4,i*38,width-8,36),DayTime.Label(entry.time)+"   "+entry.stop+"   /   "+
                    (entry.correct?"Found":"Wrong"),style);
            }
            GUI.EndScrollView();
        }

        void DrawMap(Rect view)
        {
            var guess=map.Draw(view,this,recovery);
            if(!guess)return;
            SetJournal(false);
            recovery.Guess(guess,Book,Elapsed);
        }

        float viewWidth,viewHeight;
        GUIStyle bannerStyle;
        void Banner(string text)
        {
            // A fixed prompt remains readable if the player obscures the clue.
            bannerStyle ??= new GUIStyle(GUI.skin.label)
            {
                alignment=TextAnchor.MiddleCenter,
                fontStyle=FontStyle.Bold
            };
            bannerStyle.fontSize=16;
            bannerStyle.normal.textColor=new Color(1f,.96f,.84f);
            float width=Mathf.Min(viewWidth-16, bannerStyle.CalcSize(new GUIContent(text)).x+52);
            var area=new Rect((viewWidth-width)/2,viewHeight-116,width,46);
            var old=GUI.color;
            GUI.color=FieldUI.Green;
            GUI.DrawTexture(area,Texture2D.whiteTexture);
            GUI.color=FieldUI.Gold;
            GUI.DrawTexture(new Rect(area.x,area.y,5,area.height),Texture2D.whiteTexture);
            GUI.color=old;
            GUI.Label(area,text,bannerStyle);
        }
    }
}
