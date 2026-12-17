// AI-assisted: Codex. See Docs/prompt_log.md.
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using WhereIsDave.Core;
using WhereIsDave.Investigation;

namespace WhereIsDave.AI
{
    [RequireComponent(typeof(DaveBrain),typeof(NavMeshAgent))]
    public sealed class DaveDirector : MonoBehaviour
    {
        DaveBrain cat;
        NavMeshAgent agent;
        Interactor actor;
        RecoveryLoop loop;
        NavMeshLink[] shortcuts;
        DaveDirectorSettings settings;
        Renderer[] visuals;
        AudioSource audioCue;
        AudioClip chime;
        bool concealed;
        int escapes;
        float nextEscape,nextHelp,alone;
        public float Closeness {get;private set;}
        public int Traversals {get;private set;}

        void Start()
        {
            cat=GetComponent<DaveBrain>();
            agent=GetComponent<NavMeshAgent>();
            actor=FindAnyObjectByType<Interactor>();
            shortcuts=FindObjectsByType<NavMeshLink>(FindObjectsSortMode.None).Where(l=>l.agentTypeID==agent.agentTypeID).ToArray();
            visuals=GetComponentsInChildren<Renderer>();
            settings=Resources.Load<DaveDirectorSettings>("SO_DaveDirector");
            if(!settings)settings=ScriptableObject.CreateInstance<DaveDirectorSettings>();
            audioCue=gameObject.AddComponent<AudioSource>();
            audioCue.spatialBlend=1;
            audioCue.minDistance=2;
            audioCue.maxDistance=15;
            const int rate=22050;
            var samples=new float[rate/5];
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/rate;
                samples[i]=.15f*Mathf.Sin(2*Mathf.PI*(740*t+900*t*t))*Mathf.Exp(-t*25);
            }
            chime=AudioClip.Create("Passage bell",samples.Length,1,rate,false);
            chime.SetData(samples,0);
            cat.ArrivedAtStop+=ClearEscapes;
        }

        void ClearEscapes(StopMarker stop)=>escapes=0;

        void OnDestroy()
        {
            if(cat)cat.ArrivedAtStop-=ClearEscapes;
            if(chime)Destroy(chime);
        }

        void LateUpdate()
        {
            var game=GameManager.Current;
            if(!actor || !game || game.State!=GameState.Playing)return;
            if(!loop) loop=actor.GetComponent<RecoveryLoop>();
            if(!loop)return;
            var trail=cat.GetComponent<DaveTrail>();
            bool inPassage=agent.isOnOffMeshLink;
            if(inPassage!=concealed)
            {
                concealed=inPassage;
                foreach(var visual in visuals)visual.enabled=!concealed;
                if(trail)trail.Drop(transform.position);
                audioCue.PlayOneShot(chime);
                if(!concealed)Traversals++;
            }
            float dt=Time.deltaTime;
            if(dt<=0 || cat.State is DaveState.Follow or DaveState.GoToBowl)return;
            float distance=Vector3.Distance(actor.transform.position,transform.position);
            bool sees=distance<=settings.sightRange && loop.Senses.Clear(actor.transform.position+Vector3.up,transform.position+Vector3.up*.4f);
            var mark=actor.Book.LastTrack;
            bool fresh=mark.HasValue && actor.Elapsed-mark.Value.time<12;
            bool close=distance<settings.nearRange || sees || fresh;
            Closeness=Mathf.Clamp01(Closeness+dt*(close?settings.rise:-settings.fade));
            alone=close?0:alone+dt;
            bool late=game.Clock.Remaining<=settings.lastMinute;
            cat.Utility.GreenhouseBonus=late?.35f:0;
            if(game.Clock.Remaining>settings.lastMinute && Closeness>=1 && Time.time>=nextEscape
                && escapes<settings.maxEscapesPerStop && TryEscape())
            {
                escapes++;
                nextEscape=Time.time+Random.Range(settings.cooldown.x,settings.cooldown.y);
                Closeness=0;
            }
            if((alone>=settings.helpAfter || actor.Elapsed>=240 && !fresh && actor.Book.Statements.Count==0)
                && Time.time>=nextHelp && cat.State==DaveState.Activity && cat.CurrentStop)
            {
                nextHelp=Time.time+settings.helpInterval;
                alone=0;
                if(trail)trail.Drop(transform.position);
                audioCue.PlayOneShot(chime);
                loop.Say("Kaelen: Try asking around "+cat.CurrentStop.Definition.displayName.ToLowerInvariant()+".");
            }
        }

        bool TryEscape()
        {
            foreach(var link in shortcuts.OrderBy(l=>(l.transform.position-transform.position).sqrMagnitude))
            {
                if(Vector3.Distance(link.transform.position,transform.position)>16f)break;
                Vector3 from=link.transform.TransformPoint(link.startPoint);
                Vector3 to=link.transform.TransformPoint(link.endPoint);
                if((to-transform.position).sqrMagnitude<(from-transform.position).sqrMagnitude)
                    (from,to)=(to,from);
                if(cat.StartShortcut(from,to))return true;
            }
            return false;
        }
    }
}
