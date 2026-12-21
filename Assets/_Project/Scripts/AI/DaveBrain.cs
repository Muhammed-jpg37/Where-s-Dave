// AI-assisted: written with Claude (Opus 5.5): Dave's state machine: decide, walk, activity, hide, bowl, follow; later changed with Codex. See Docs/prompt_log.md.
using System;
using UnityEngine;
using UnityEngine.AI;

namespace WhereIsDave.AI
{
    /// <summary>Dave's behaviour states (GDD 5.1).</summary>
    public enum DaveState
    {
        Decide,
        Walk,
        Activity,
        Hide,
        GoToBowl,
        Follow,
        Shortcut,
        RecoverySleep,
    }

    /// <summary>
    /// Dave's state machine: Decide (score / pick a stop) → Walk (NavMesh) → Activity (20-40 s) → Decide.
    /// Recovery gameplay adds bowl, follow and hiding states.
    /// The stop choice is delegated to an <see cref="IStopSelector"/> (utility by default).
    /// All numbers come from <see cref="DaveSettings"/>.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class DaveBrain : MonoBehaviour
    {
        [SerializeField] DaveSettings settings;

        NavMeshAgent _agent;
        IStopSelector _selector;
        public DaveUtility Utility { get; private set; }
        System.Random _random;
        float _stateTimeLeft;
        bool _warnedNoStops;
        bool _travelingToHide;
        float _hideTravelLeft;
        Transform _leader;
        bool _bowlArrived;
        Vector3 _shortcutExit;
        bool _headingToExit;
        float _stillTime;
        Vector3 _movementAnchor;
        int _routeCursor=-1;
        public string LastRecovery {get;private set;}
        public bool OnFallbackRoute => _routeCursor>=0;
        public bool InShortcut => State==DaveState.Shortcut && _agent.isOnOffMeshLink;
        public DaveAwareness Reaction {get;internal set;}
        /// <summary>Asleep at a sleeping stop, or resting after being stuck.</summary>
        public bool IsSleeping => State==DaveState.RecoverySleep || (State==DaveState.Activity && CurrentStop && CurrentStop.Definition && CurrentStop.Definition.activity==DaveActivity.Sleep);
        public bool IsEating => AtBowl || (State==DaveState.Activity && CurrentStop && CurrentStop.Definition && CurrentStop.Definition.activity==DaveActivity.Eat);
        public bool AtBowl => State==DaveState.GoToBowl && _bowlArrived;
        public bool Peeking => State==DaveState.Hide && !_travelingToHide && _stateTimeLeft<=2f;

        public DaveSettings Settings => settings;
        public DaveState State { get; private set; } = DaveState.Decide;
        /// <summary>Stop Dave is walking to (Walk) or was walking to.</summary>
        public StopMarker TargetStop { get; private set; }
        /// <summary>Stop Dave is at (Activity) or left last.</summary>
        public StopMarker CurrentStop { get; private set; }
        /// <summary>Seconds left in a timed state (Decide, Activity, Hide); 0 otherwise.</summary>
        public float StateTimeLeft => _stateTimeLeft;
        public NavMeshAgent Agent => _agent;

        /// <summary>(old state, new state)</summary>
        public event Action<DaveState, DaveState> StateChanged;
        public event Action<StopMarker> ArrivedAtStop;

        void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();

            ApplySettings();
        }

        void Start()
        {
            if (settings == null)
            {
                Debug.LogError("[DaveBrain] No DaveSettings assigned; Dave will not move.", this);
                enabled = false;
                return;
            }
            if(!GetComponent<DaveTrail>()) gameObject.AddComponent<DaveTrail>();
            SnapToNavMesh();
            _movementAnchor=transform.position;
            EnterState(DaveState.Decide);
        }

        /// <summary>Sets data and the stop selector from code (tests, Phase 7 wiring) and restarts the cycle.</summary>
        public void Configure(DaveSettings newSettings, IStopSelector selector = null)
        {
            settings = newSettings;
            if (selector != null) _selector = selector;
            enabled = settings != null;
            ApplySettings();
            if (enabled)
            {
                _routeCursor=-1;
                _stillTime=0;
                _movementAnchor=transform.position;
                EnterState(DaveState.Decide);
            }
        }

        /// <summary>Swaps the decision logic (Phase 7: Utility AI).</summary>
        public void SetStopSelector(IStopSelector selector) => _selector = selector;

        void ApplySettings()
        {
            if (settings == null || _agent == null) return;
            // Keep cost ratios while respecting Unity's lower bound of one.
            float unit=Mathf.Min(1f,settings.streetCost,settings.sidewalkCost,settings.coverCost,settings.catPathCost);
            void Cost(string area,float value)
            {
                int index=NavMesh.GetAreaFromName(area);
                if(index>=0) _agent.SetAreaCost(index,value/unit);
            }
            Cost("Walkable",1f);
            Cost("Street",settings.streetCost);
            Cost("Sidewalk",settings.sidewalkCost);
            Cost("Cover",settings.coverCost);
            Cost("CatPath",settings.catPathCost);
            _agent.speed = settings.walkSpeed;
            _agent.angularSpeed = settings.angularSpeed;
            _agent.acceleration = settings.acceleration;
            _agent.stoppingDistance = settings.arrivalDistance * 0.5f;
            _agent.autoBraking = true;
            _random = settings.randomSeed != 0 ? new System.Random(settings.randomSeed) : new System.Random();
            Utility=new DaveUtility(settings,_random);
        }

        void SnapToNavMesh()
        {
            if (_agent.isOnNavMesh) return;
            var filter = new NavMeshQueryFilter { agentTypeID = _agent.agentTypeID, areaMask = NavMesh.AllAreas };
            if (NavMesh.SamplePosition(transform.position, out var hit, 3f, filter)) _agent.Warp(hit.position);
            else Debug.LogError("[DaveBrain] Dave is not near Dave's NavMesh (agent type / bake?).", this);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if(dt<=0) return;
            Utility.Tick(dt,State==DaveState.RecoverySleep?DaveActivity.Sleep:
                State==DaveState.Activity && CurrentStop?CurrentStop.Definition.activity:null);
            if(WatchMovement(dt))return;
            switch (State)
            {
                case DaveState.Decide: UpdateDecide(dt); break;
                case DaveState.Walk: UpdateWalk(); break;
                case DaveState.Activity: UpdateTimed(dt, DaveState.Decide); break;
                case DaveState.Hide: UpdateHide(dt); break;
                case DaveState.GoToBowl: UpdateGoToBowl(); break;
                case DaveState.Follow: UpdateFollow(); break;
                case DaveState.Shortcut: UpdateShortcut(dt); break;
                case DaveState.RecoverySleep: UpdateTimed(dt,DaveState.Decide); break;
            }
        }

        void UpdateDecide(float dt)
        {
            _stateTimeLeft -= dt;
            if (_stateTimeLeft > 0f) return;

            if(OnFallbackRoute)
            {
                if(!TryFallbackRoute())_stateTimeLeft=Mathf.Max(1f,settings.decideDuration);
                return;
            }

            var context = new StopChoiceContext
            {
                Stops = StopMarker.Active,
                CurrentStop = CurrentStop,
                DavePosition = transform.position,
                Random = _random,
            };
            var next = (_selector ?? Utility).Choose(context);
            if (next == null)
            {
                if (!_warnedNoStops) Debug.LogWarning("[DaveBrain] No stop to choose (no StopMarkers in the scene?). Retrying.", this);
                _warnedNoStops = true;
                _stateTimeLeft = settings.decideDuration;
                return;
            }

            if(!TryRoute(next.Position))
            {
                RecoverRoute("No path to "+next.name);
                return;
            }

            TargetStop = next;
            EnterState(DaveState.Walk);
        }

        void UpdateWalk()
        {
            if (_agent.pathPending) return;
            if (!_agent.isOnNavMesh || _agent.pathStatus!=NavMeshPathStatus.PathComplete)
            {
                RecoverRoute("Incomplete path to "+TargetStop?.name);
                return;
            }
            if (_agent.remainingDistance <= settings.arrivalDistance)
            {
                CurrentStop = TargetStop;
                _routeCursor=-1;
                ArrivedAtStop?.Invoke(CurrentStop);
                EnterState(DaveState.Activity);
            }
        }

        bool WatchMovement(float dt)
        {
            if((transform.position-_movementAnchor).sqrMagnitude>=.0625f ||
                State is DaveState.Hide or DaveState.GoToBowl or DaveState.RecoverySleep ||
                _agent.isOnOffMeshLink)
            {
                _movementAnchor=transform.position;
                _stillTime=0;
                return false;
            }

            _stillTime+=dt;
            if(_stillTime<settings.stuckTimeout)return false;
            LastRecovery="No movement. Sleeping before retrying.";
            if(!OnFallbackRoute)BeginFallbackRoute();
            _stillTime=0;
            TargetStop=null;
            EnterState(DaveState.RecoverySleep);
            return true;
        }

        void RecoverRoute(string reason)
        {
            LastRecovery=reason+" / fixed route";
            if(!OnFallbackRoute)BeginFallbackRoute();
            if(!TryFallbackRoute())
            {
                TargetStop=null;
                EnterState(DaveState.Decide);
                _stateTimeLeft=Mathf.Max(1f,settings.decideDuration);
            }
        }

        void BeginFallbackRoute()
        {
            var route=settings.fallbackRoute;
            _routeCursor=0;
            if(route==null || route.Length==0)return;
            float closest=float.PositiveInfinity;
            for(int i=0;i<route.Length;i++)
            {
                var mark=FindRouteStop(route[i]);
                if(!mark)continue;
                float distance=(mark.Position-transform.position).sqrMagnitude;
                if(distance<closest){closest=distance;_routeCursor=i;}
            }
        }

        static StopMarker FindRouteStop(int number)
        {
            foreach(var mark in StopMarker.Active)
                if(mark && mark.Definition && mark.Definition.mapNumber==number)return mark;
            return null;
        }

        bool TryFallbackRoute()
        {
            var route=settings.fallbackRoute;
            if(route==null || route.Length==0)return false;
            if(!_agent.isOnNavMesh)
            {
                var filter=new NavMeshQueryFilter{agentTypeID=_agent.agentTypeID,areaMask=_agent.areaMask};
                if(!NavMesh.SamplePosition(transform.position,out var hit,4f,filter) || !_agent.Warp(hit.position))return false;
            }
            for(int i=0;i<route.Length;i++)
            {
                var mark=FindRouteStop(route[_routeCursor]);
                _routeCursor=(_routeCursor+1)%route.Length;
                if(!mark || mark==CurrentStop || !TryRoute(mark.Position))continue;
                TargetStop=mark;
                EnterState(DaveState.Walk);
                return true;
            }
            return false;
        }

        void UpdateTimed(float dt, DaveState next)
        {
            _stateTimeLeft -= dt;
            if (_stateTimeLeft <= 0f) EnterState(next);
        }

        void UpdateGoToBowl()
        {
            if (_bowlArrived || _agent.pathPending) return;
            if (_agent.pathStatus!=NavMeshPathStatus.PathComplete) { CancelRecovery(); return; }
            if (_agent.remainingDistance>settings.arrivalDistance) return;
            _bowlArrived=true;
            _agent.isStopped=true;
        }

        void UpdateHide(float dt)
        {
            if (_travelingToHide)
            {
                _hideTravelLeft-=dt;
                if (_hideTravelLeft>0 && (_agent.pathPending ||
                    (_agent.pathStatus==NavMeshPathStatus.PathComplete && _agent.remainingDistance>settings.arrivalDistance))) return;
                _travelingToHide=false;
                _agent.isStopped=true;
            }
            UpdateTimed(dt,DaveState.Decide);
        }

        public void StartHide()
        {
            if (settings==null) return;
            _travelingToHide=false;
            EnterState(DaveState.Hide);
        }

        public void HideAt(Vector3 position)
        {
            StartHide();
            if (!TryRoute(position)) return;
            _travelingToHide=true;
            _hideTravelLeft=settings.hideRunLimit;
            _agent.speed=settings.fleeSpeed;
            _agent.isStopped=false;
        }

        /// <summary>Starts the day at this stop instead of where the scene placed him.</summary>
        public bool BeginAt(StopMarker stop)
        {
            var filter=new NavMeshQueryFilter { agentTypeID=_agent.agentTypeID,areaMask=NavMesh.AllAreas };
            if (!stop || !NavMesh.SamplePosition(stop.Position,out var hit,2f,filter) || !_agent.Warp(hit.position)) return false;
            CurrentStop=stop;
            _movementAnchor=transform.position;
            EnterState(DaveState.Activity);
            return true;
        }

        /// <summary>Keeps Dave at his stop for longer (reward for a correct guess).</summary>
        public void StayLonger(float seconds)
        {
            if (State!=DaveState.Activity) return;
            _stateTimeLeft+=seconds;
            _heldUntil=Time.time+seconds;
        }
        float _heldUntil;
        /// <summary>A correct guess keeps him calm: he does not slip away while this lasts.</summary>
        public bool Held => State==DaveState.Activity && Time.time<_heldUntil;

        float _slipSpeed;
        /// <summary>Speed of the current walk; higher while he slips away from an audience.</summary>
        public float WalkPace => _slipSpeed>0 ? _slipSpeed : settings.walkSpeed;
        public bool SlippingAway => _slipSpeed>0;
        /// <summary>He had enough of being watched: he trots off to another stop, or hurries on if he is already walking.</summary>
        public void SlipAway(float speed)
        {
            if (State is not (DaveState.Activity or DaveState.Walk)) return;
            _slipSpeed=speed;
            if (State==DaveState.Walk) { _agent.speed=speed; return; }
            EnterState(DaveState.Decide);
            _stateTimeLeft=0;
        }

        bool TryRoute(Vector3 point)
        {
            if (!_agent || !_agent.isOnNavMesh) return false;
            var filter=new NavMeshQueryFilter { agentTypeID=_agent.agentTypeID,areaMask=_agent.areaMask };
            if (!NavMesh.SamplePosition(point,out var hit,1.1f,filter)) return false;
            var route=new NavMeshPath();
            return _agent.CalculatePath(hit.position,route) && route.status==NavMeshPathStatus.PathComplete
                && _agent.SetPath(route);
        }

        public bool StartGoToBowl(Vector3 bowlPosition)
        {
            if (settings==null || !TryRoute(bowlPosition)) return false;
            _bowlArrived=false;
            EnterState(DaveState.GoToBowl);
            return true;
        }

        public bool BeginFollow(Transform leader)
        {
            if (!AtBowl || !leader || !_agent.isOnNavMesh) return false;
            _leader=leader;
            _agent.ResetPath();
            _agent.isStopped=true;
            _agent.speed=settings.followSpeed;
            EnterState(DaveState.Follow);
            return true;
        }

        public bool StartShortcut(Vector3 entry,Vector3 exit)
        {
            if ((State!=DaveState.Activity && State!=DaveState.Walk) || !TryRoute(entry))return false;
            _shortcutExit=exit;
            _headingToExit=false;
            EnterState(DaveState.Shortcut);
            _stateTimeLeft=14;
            _agent.speed=settings.fleeSpeed;
            _agent.isStopped=false;
            return true;
        }

        void UpdateShortcut(float dt)
        {
            _stateTimeLeft-=dt;
            if (_agent.isOnOffMeshLink)return;
            if (_stateTimeLeft<=0 || (!_agent.pathPending && _agent.pathStatus!=NavMeshPathStatus.PathComplete))
            {CancelRecovery();return;}
            if (_agent.pathPending || _agent.remainingDistance>settings.arrivalDistance)return;
            if (_headingToExit || !TryRoute(_shortcutExit)){CancelRecovery();return;}
            _headingToExit=true;
            _agent.isStopped=false;
        }

        void UpdateFollow()
        {
            if (!_leader || !_agent.isOnNavMesh) { CancelRecovery(); return; }
            float gap=Vector3.Distance(_leader.position,transform.position);
            if (gap>settings.followLostDistance) { CancelRecovery(); return; }
            if (gap<=settings.followGap) { _agent.isStopped=true; return; }
            if ((_agent.destination-_leader.position).sqrMagnitude>.25f || !_agent.hasPath)
                if (!TryRoute(_leader.position)) { _agent.isStopped=true; return; }
            _agent.isStopped=false;
        }

        public void CancelRecovery()
        {
            _leader=null;
            _bowlArrived=false;
            EnterState(DaveState.Decide);
        }

        void EnterState(DaveState next)
        {
            var previous = State;
            State = next;
            if (next is not (DaveState.Decide or DaveState.Walk)) _slipSpeed=0;
            switch (next)
            {
                case DaveState.Decide:
                    _stateTimeLeft = settings.decideDuration;
                    if (_agent.isOnNavMesh) _agent.isStopped = true;
                    break;
                case DaveState.Walk:
                    _stateTimeLeft = 0f;
                    _agent.speed = WalkPace;
                    _agent.isStopped = false;
                    break;
                case DaveState.Activity:
                    float min = Mathf.Min(settings.activityDurationMin, settings.activityDurationMax);
                    float max = Mathf.Max(settings.activityDurationMin, settings.activityDurationMax);
                    _stateTimeLeft = min + (float)_random.NextDouble() * (max - min);
                    if (_agent.isOnNavMesh) _agent.isStopped = true;
                    break;
                case DaveState.Hide:
                    _stateTimeLeft = settings.hideDuration;
                    if (_agent.isOnNavMesh) _agent.isStopped = true;
                    break;
                case DaveState.RecoverySleep:
                    _stateTimeLeft=settings.recoverySleep;
                    if(_agent.isOnNavMesh){_agent.ResetPath();_agent.isStopped=true;}
                    break;
                case DaveState.GoToBowl:
                    _stateTimeLeft = 0f;
                    _agent.speed = settings.walkSpeed;
                    _agent.isStopped = false;
                    break;
            }
            StateChanged?.Invoke(previous, next);
        }

        void OnDrawGizmosSelected()
        {
            if (TargetStop == null) return;
            Gizmos.color = new Color(0.95f, 0.6f, 0.29f);
            Gizmos.DrawLine(transform.position + Vector3.up * 0.3f, TargetStop.Position + Vector3.up * 0.3f);
        }
    }
}
