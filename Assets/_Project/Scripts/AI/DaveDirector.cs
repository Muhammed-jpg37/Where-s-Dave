// AI-assisted: written with Codex: director that times Dave's escapes and shortcuts; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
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
        bool concealed;
        int escapes;
        StopMarker campStop;
        float campTime;
        public DaveAdaptation Adaptation { get; private set; }
        float nextEscape,nextHelp,alone,watched;
        /// <summary>How often he left because the player kept watching.</summary>
        public int SlippedAway {get;private set;}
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
            Adaptation = new DaveAdaptation(settings);
            cat.Utility.Adaptation = Adaptation;
            cat.ArrivedAtStop+=ClearEscapes;
            ChooseStart();
        }

        static int lastStart;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStart()=>lastStart=0;

        /// <summary>A new opening every day: a random stop, far from the player and not yesterday's.</summary>
        void ChooseStart()
        {
            if(!actor)return;
            var far=StopMarker.Active.Where(s=>s && s.Definition
                && Vector3.Distance(s.Position,actor.transform.position)>=settings.startMinDistance).OrderBy(s=>s.Definition.mapNumber).ToList();
            if(far.Count>1)far.RemoveAll(s=>s.Definition.mapNumber==lastStart);
            if(far.Count==0)return;
            var stop=far[Random.Range(0,far.Count)];
            if(cat.BeginAt(stop))lastStart=stop.Definition.mapNumber;
        }

        void ClearEscapes(StopMarker stop)=>escapes=0;

        public void RecordSuccessfulGuess(StopMarker stop)
        {
            if (campStop == stop && campTime >= settings.campDwellSeconds)
                Adaptation.RecordCamp(stop, Time.time);
        }

        void ObserveCamp(float dt)
        {
            StopMarker nearest = null;
            float range = settings.campRadius * settings.campRadius;
            foreach (var stop in StopMarker.Active)
            {
                float distance = (stop.Position - actor.transform.position).sqrMagnitude;
                if (distance <= range) { nearest = stop; range = distance; }
            }
            if (nearest != campStop) { campStop = nearest; campTime = 0f; }
            if (campStop) campTime += dt;
        }

        void OnDestroy()
        {
            if(cat)cat.ArrivedAtStop-=ClearEscapes;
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
                ParkAudio.Current?.PlayAtDave(AudioCue.Collar);
                if(!concealed)Traversals++;
            }
            float dt=Time.deltaTime;
            if(dt<=0 || cat.State is DaveState.Follow or DaveState.GoToBowl)return;
            if (settings.enableLearning) ObserveCamp(dt);
            if (cat.Utility.Adaptation != Adaptation) cat.Utility.Adaptation = Adaptation;
            float distance=Vector3.Distance(actor.transform.position,transform.position);
            bool sees=distance<=settings.sightRange && loop.Senses.Clear(actor.transform.position+Vector3.up,transform.position+Vector3.up*.4f);
            var mark=actor.Book.LastTrack;
            bool fresh=mark.HasValue && actor.Elapsed-mark.Value.time<settings.freshTrackSeconds;
            bool close=distance<settings.nearRange || sees || fresh;
            Closeness=Mathf.Clamp01(Closeness+dt*(close?settings.rise:-settings.fade));
            alone=close?0:alone+dt;
            // Standing next to him until he gets hungry is no plan: a full Dave gets tired of an audience.
            bool audience=sees && distance<=settings.watchRange && !cat.Held && !cat.SlippingAway && !loop.DaveHungry && !loop.HasBowl
                && cat.State is (DaveState.Activity or DaveState.Walk);
            watched=audience?watched+dt:Mathf.Max(0,watched-dt*.5f);
            if(watched>=settings.watchPatience && game.Clock.Remaining>settings.lastMinute)
            {
                watched=0;
                SlippedAway++;
                cat.SlipAway(settings.slipSpeed);
                loop.Say("Dave is full and doesn't like being watched. Find him again when he is hungry.",5f);
            }
            bool late=game.Clock.Remaining<=settings.lastMinute;
            cat.Utility.GreenhouseBonus=late?settings.eveningGreenhouseBonus:0;
            if(game.Clock.Remaining>settings.lastMinute && Closeness>=1 && Time.time>=nextEscape
                && escapes<settings.maxEscapesPerStop + Adaptation.BonusEscapes && TryEscape())
            {
                escapes++;
                nextEscape=Time.time+Random.Range(settings.cooldown.x,settings.cooldown.y)*Adaptation.EscapeCooldownMultiplier;
                Closeness=0;
            }
            if(alone>=settings.helpAfter
                && Time.time>=nextHelp && cat.State==DaveState.Activity && cat.CurrentStop)
            {
                nextHelp=Time.time+settings.helpInterval;
                alone=0;
                if(trail)trail.Drop(transform.position);
                ParkAudio.Current?.PlayAtDave(AudioCue.Collar);
                if(actor.TryGetComponent<KaelenHints>(out var hints) && actor.Elapsed>=settings.hintAfterSeconds)hints.OfferHint();
            }
        }

        bool TryEscape()
        {
            foreach(var link in shortcuts.OrderBy(l=>(l.transform.position-transform.position).sqrMagnitude))
            {
                if(Vector3.Distance(link.transform.position,transform.position)>settings.shortcutRange)break;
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
