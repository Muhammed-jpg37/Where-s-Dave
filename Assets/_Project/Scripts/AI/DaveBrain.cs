// AI-assisted: written with Claude (Opus 5.5), reviewed by the team. See Docs/prompt_log.md.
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
    }

    /// <summary>
    /// Dave's state machine: Decide (score / pick a stop) → Walk (NavMesh) → Activity (20-40 s) → Decide.
    /// Hide and GoToBowl are entered from player actions (wired in Phase 10).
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
            EnterState(DaveState.Decide);
        }

        /// <summary>Sets data and the stop selector from code (tests, Phase 7 wiring) and restarts the cycle.</summary>
        public void Configure(DaveSettings newSettings, IStopSelector selector = null)
        {
            settings = newSettings;
            if (selector != null) _selector = selector;
            enabled = settings != null;
            ApplySettings();
            if (enabled) EnterState(DaveState.Decide);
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
            Utility.Tick(dt,State==DaveState.Activity && CurrentStop ? CurrentStop.Definition.activity : null);
            switch (State)
            {
                case DaveState.Decide: UpdateDecide(dt); break;
                case DaveState.Walk: UpdateWalk(); break;
                case DaveState.Activity: UpdateTimed(dt, DaveState.Decide); break;
                case DaveState.Hide: UpdateTimed(dt, DaveState.Decide); break;
                case DaveState.GoToBowl: UpdateGoToBowl(); break;
            }
        }

        void UpdateDecide(float dt)
        {
            _stateTimeLeft -= dt;
            if (_stateTimeLeft > 0f) return;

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

            if (!_agent.isOnNavMesh || !_agent.SetDestination(next.Position))
            {
                // Phase 11 fallback (fixed route list) goes here; for now try again next decision.
                Debug.LogWarning($"[DaveBrain] Cannot path to {next.name}. Deciding again.", this);
                _stateTimeLeft = settings.decideDuration;
                return;
            }

            TargetStop = next;
            EnterState(DaveState.Walk);
        }

        void UpdateWalk()
        {
            if (_agent.pathPending) return;
            if (_agent.pathStatus == NavMeshPathStatus.PathInvalid)
            {
                Debug.LogWarning($"[DaveBrain] Path to {TargetStop?.name} became invalid. Deciding again.", this);
                EnterState(DaveState.Decide);
                return;
            }
            if (_agent.remainingDistance <= settings.arrivalDistance)
            {
                CurrentStop = TargetStop;
                ArrivedAtStop?.Invoke(CurrentStop);
                EnterState(DaveState.Activity);
            }
        }

        void UpdateTimed(float dt, DaveState next)
        {
            _stateTimeLeft -= dt;
            if (_stateTimeLeft <= 0f) EnterState(next);
        }

        void UpdateGoToBowl()
        {
            // Phase 10: wait at the bowl until the player picks Dave up or the bowl runs out.
            if (!_agent.pathPending && _agent.remainingDistance <= settings.arrivalDistance) EnterState(DaveState.Decide);
        }

        /// <summary>Phase 10 entry point: the player ran too close. Stub: stop and wait hideDuration.</summary>
        public void StartHide()
        {
            if (settings == null) return;
            EnterState(DaveState.Hide);
        }

        /// <summary>Phase 10 entry point: a bowl was placed. Stub: walk to it, then decide again.</summary>
        public bool StartGoToBowl(Vector3 bowlPosition)
        {
            if (settings == null || !_agent.isOnNavMesh || !_agent.SetDestination(bowlPosition)) return false;
            EnterState(DaveState.GoToBowl);
            return true;
        }

        void EnterState(DaveState next)
        {
            var previous = State;
            State = next;
            switch (next)
            {
                case DaveState.Decide:
                    _stateTimeLeft = settings.decideDuration;
                    if (_agent.isOnNavMesh) _agent.isStopped = true;
                    break;
                case DaveState.Walk:
                    _stateTimeLeft = 0f;
                    _agent.speed = settings.walkSpeed;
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
