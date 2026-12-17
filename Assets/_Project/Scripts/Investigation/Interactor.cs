// AI-assisted: Codex. See Docs/prompt_log.md.
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using WhereIsDave.Player;
using WhereIsDave.Core;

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
            if (scene.name!="Neighborhood" && scene.name!="DevGym" && scene.name!="TestRange") return;
            foreach (var root in scene.GetRootGameObjects())
            {
                var player=root.GetComponentInChildren<PlayerController>();
                if (player && !player.GetComponent<Interactor>()) player.gameObject.AddComponent<Interactor>();
            }
        }

        public Notebook Book { get; } = new();
        public ClueObject[] Items { get; private set; }
        public float Range { get; set; }
        public bool ShowRadius { get; set; }
        public float Elapsed => game && game.Clock.Timer!=null ? game.Clock.Timer.Elapsed : Time.timeSinceLevelLoad;
        public event Action<IInteractable> TargetChanged;
        PlayerInputReader input;
        PlayerController player;
        GameManager game;
        IInteractable target;
        Collider[] hits=new Collider[32];
        bool journal, testimony;
        Vector2 scroll;
        AudioClip chime;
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
            }
            if(game && gameObject.scene.name!="TestRange") NpcWitness.Install(this);
            input.InteractPressed+=Interact;
            input.NotebookPressed+=ToggleBook;
        }

        void OnDestroy()
        {
            if(input) { input.InteractPressed-=Interact; input.NotebookPressed-=ToggleBook; }
            if(chime) Destroy(chime);
            if(ink) Destroy(ink);
        }

        void ToggleBook()
        {
            if(CanUse){ journal=!journal; testimony=Book.Statements.Count>0; }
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
            if(journal && UnityEngine.InputSystem.Keyboard.current?.qKey.wasPressedThisFrame==true) testimony=!testimony;
            var next=Nearest();
            if(next!=target) { target=next; TargetChanged?.Invoke(next); }
            if(!player.enabled) journal=false;
            if(ShowRadius) RenderRange();
            else if(ring) ring.enabled=false;
        }

        void Interact() => TryInspect();
        public bool TryInspect()
        {
            var item=Nearest();
            if(item==null || !item.Inspect(this)) return false;
            if(item is NpcWitness) { noticeUntil=0; return true; }
            notice="+  "+item.Prompt+"     /     TAB";
            noticeUntil=Time.unscaledTime+2;
            if(item is ClueObject clue && clue.Definition.bell) RingBell();
            return true;
        }

        void RingBell()
        {
            if(!chime)
            {
                const int hz=24000;
                var data=new float[hz];
                for(int i=0;i<hz;i++)
                {
                    float t=(float)i/hz;
                    data[i]=.22f*Mathf.Exp(-6*t)*(Mathf.Sin(5529*t)+.4f*Mathf.Sin(11092*t));
                }
                chime=AudioClip.Create("Bell",hz,1,hz,false);
                chime.SetData(data,0);
            }
            AudioSource.PlayClipAtPoint(chime,transform.position);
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
            if(!CanUse || Items==null) return;
            float w=Screen.width,h=Screen.height;
            if(journal)
            {
                float width=Mathf.Min(730,w-20);
                float height=Mathf.Min(570,h-124);
                var area=new Rect((w-width)/2,Mathf.Max(110,(h-height)/2),width,height);
                var old=GUI.color;
                GUI.color=new Color(1,.95f,.82f,.98f);
                GUI.DrawTexture(area,Texture2D.whiteTexture);
                GUI.color=old;
                var style=new GUIStyle(GUI.skin.label){fontSize=16, fontStyle=FontStyle.Bold};
                style.normal.textColor=new Color(.22f,.14f,.11f);
                GUI.Label(new Rect(area.x+20,area.y+14,width-40,30),$"FIELD NOTES     /     {Book.Clues.Count} of {Items.Length}       ·       Q pages   /   TAB close",style);
                if(testimony)
                {
                    GUI.Label(new Rect(area.x+20,area.y+46,width-40,28),"WITNESSES    /    Q for clues",style);
                    scroll=GUI.BeginScrollView(new Rect(area.x+20,area.y+80,width-40,height-90),scroll,
                        new Rect(0,0,width-65,Book.Statements.Count*82));
                    style.wordWrap=true;
                    for(int j=0;j<Book.Statements.Count;j++)
                    {
                        var s=Book.Statements[Book.Statements.Count-1-j];
                        GUI.Label(new Rect(0,j*82,width-70,78),s.witness+"    /    "+s.text,style);
                    }
                    GUI.EndScrollView();
                    return;
                }
                if(Book.Clues.Count==0) GUI.Label(new Rect(area.x+20,area.y+60,width-40,30),"Inspect a clue with E to add your first note.",style);
                if(Book.LastTrack is { } track)
                    GUI.Label(new Rect(area.x+18,area.yMax-30,width-36,26),
                        $"Trail  {(int)track.time/60:00}:{(int)track.time%60:00}    {track.text}    ({track.point.x:0}, {track.point.z:0})",style);
                float row=(height-82)/Mathf.Max(1,Items.Length);
                style.fontSize=Mathf.Clamp((int)(row*.38f),10,15);
                for(int i=0;i<Book.Clues.Count;i++)
                {
                    var e=Book.Clues[i];
                    float y=area.y+48+i*row;
                    style.fontStyle=FontStyle.Bold;
                    GUI.Label(new Rect(area.x+20,y,width-40,row),$"{(int)e.seconds/60:00}:{(int)e.seconds%60:00}    {e.clue.title}    /    {e.place}",style);
                    style.fontStyle=FontStyle.Normal;
                    if(row>29) GUI.Label(new Rect(area.x+75,y+row*.46f,width-90,row*.6f),e.clue.observation,style);
                }
                return;
            }
            if (Time.unscaledTime < noticeUntil)
                Banner(notice);
            else if (target != null)
                Banner((target is NpcWitness?"[E]   Talk    /    ":"[E]   Inspect    /    ") + target.Prompt);
        }

        GUIStyle bannerStyle;
        void Banner(string text)
        {
            // A fixed prompt remains readable if the player obscures the clue.
            bannerStyle ??= new GUIStyle(GUI.skin.label)
            {
                alignment=TextAnchor.MiddleCenter,
                fontStyle=FontStyle.Bold
            };
            bannerStyle.fontSize=Mathf.Clamp(Screen.height/54,14,22);
            bannerStyle.normal.textColor=new Color(1f,.96f,.84f);
            float width=Mathf.Min(Screen.width-16, bannerStyle.CalcSize(new GUIContent(text)).x+52);
            var area=new Rect((Screen.width-width)/2,Screen.height-116,width,46);
            var old=GUI.color;
            GUI.color=new Color(.13f,.095f,.075f,.94f);
            GUI.DrawTexture(area,Texture2D.whiteTexture);
            GUI.color=new Color(1f,.72f,.23f);
            GUI.DrawTexture(new Rect(area.x,area.y,5,area.height),Texture2D.whiteTexture);
            GUI.color=old;
            GUI.Label(area,text,bannerStyle);
        }
    }
}
