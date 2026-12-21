// AI-assisted: written with Codex: Dave's sight and hearing with an awareness value; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using UnityEngine;
using UnityEngine.AI;
using WhereIsDave.Player;
using WhereIsDave.Core;

namespace WhereIsDave.AI
{
    public enum DaveAwareness { Unaware, Suspicious, Alert, Spooked }

    public sealed class DaveSenses
    {
        readonly DaveBrain cat;
        readonly DaveSensesSettings settings;
        readonly Transform player;
        readonly CharacterController motor;
        readonly PlayerInputReader input;
        readonly NavMeshAgent agent;
        readonly Vector3[] hideSpots;
        bool wasGrounded=true;
        float immunity;
        public float Awareness {get;private set;}
        public DaveAwareness Level => Awareness>=settings.spooked ? DaveAwareness.Spooked
            : Awareness>=settings.alert ? DaveAwareness.Alert
            : Awareness>=settings.suspicion ? DaveAwareness.Suspicious : DaveAwareness.Unaware;
        public DaveSenses(DaveBrain cat,PlayerController controller,DaveSensesSettings settings,bool gym)
        {
            this.cat=cat;
            this.settings=settings;
            player=controller.transform;
            motor=controller.GetComponent<CharacterController>();
            input=controller.GetComponent<PlayerInputReader>();
            agent=cat.GetComponent<NavMeshAgent>();
            hideSpots=cat.gameObject.scene.name==ParkLayout.SceneName?ParkLayout.HideSpots:gym?new[]{new Vector3(-12,0,9),new Vector3(2,0,11),new Vector3(12,0,9)}:
                new[]{new Vector3(-4,0,-24),new Vector3(-23,0,24),new Vector3(9,0,23),
                      new Vector3(28,0,-28),new Vector3(34,0,23)};
        }

        public bool Clear(Vector3 from,Vector3 to)
        {
            foreach(var hit in Physics.RaycastAll(from,to-from,Vector3.Distance(from,to),
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(player) && !hit.transform.IsChildOf(cat.transform)) return false;
            }
            return true;
        }

        public void Tick(float dt)
        {
            if(cat.State==DaveState.Shortcut)return;
            bool grounded=motor.isGrounded;
            bool landed=grounded&&!wasGrounded;
            wasGrounded=grounded;
            if(cat.State==DaveState.Hide)
            {
                immunity=settings.calmAfterHide;
                var peekDirection=Vector3.ProjectOnPlane(player.position-cat.transform.position,Vector3.up);
                if(cat.Peeking && peekDirection.sqrMagnitude>.01f)
                    cat.transform.rotation=Quaternion.RotateTowards(cat.transform.rotation,Quaternion.LookRotation(peekDirection),settings.peekTurnSpeed*dt);
                return;
            }
            if(cat.State is DaveState.Follow or DaveState.GoToBowl){ResetAwareness();return;}
            immunity-=dt;
            if(immunity>0){ResetAwareness();return;}
            Vector3 delta=player.position-cat.transform.position;
            float distance=delta.magnitude;
            if(distance>Mathf.Max(settings.farSight,settings.runHearing))
            { Awareness=Mathf.Max(0,Awareness-settings.fade*dt);cat.Reaction=Level;if(cat.State==DaveState.Walk)agent.speed=cat.WalkPace;return; }
            bool moving=new Vector2(motor.velocity.x,motor.velocity.z).sqrMagnitude>.16f;
            bool running=moving && input.RunHeld;
            float angle=Vector3.Angle(cat.transform.forward,Vector3.ProjectOnPlane(delta,Vector3.up));
            float sightScale=GameManager.Current.Clock.IsFinalPhase?settings.eveningSight:1f;
            bool visible=(distance<=settings.nearSight*sightScale || (distance<=settings.peripheralSight*sightScale && angle<=settings.peripheralAngle*.5f)
                || (distance<=settings.farSight*sightScale && angle<=settings.frontAngle*.5f))
                && Clear(cat.transform.position+Vector3.up*.35f,player.position+Vector3.up*.95f);
            float noise=landed && distance<=settings.landingHearing?settings.landingNoise:0;
            float evidence=running && distance<=settings.runHearing?settings.runNoise:moving && distance<=settings.walkHearing?settings.walkNoise:0;
            if(visible && moving) evidence=Mathf.Max(evidence,running?settings.runInSight:settings.walkInSight);
            if(visible && !moving && distance<=settings.nearSight)evidence=settings.standNear;
            Awareness=Mathf.Clamp(Awareness+noise+(evidence>0?evidence:-settings.fade)*dt,0,settings.spooked);
            cat.Reaction=Level;
            if(Level==DaveAwareness.Alert && cat.State==DaveState.Activity)cat.CancelRecovery();
            if(cat.State==DaveState.Walk)
                agent.speed=cat.WalkPace*(Level==DaveAwareness.Alert?settings.alertWalk:1f);
            if(Level==DaveAwareness.Spooked) Escape();
        }

        void ResetAwareness()
        {
            Awareness=0;
            cat.Reaction=DaveAwareness.Unaware;
        }

        void Escape()
        {
            float best=float.NegativeInfinity;
            Vector3? destination=null;
            var filter=new NavMeshQueryFilter{agentTypeID=agent.agentTypeID,areaMask=agent.areaMask};
            var route=new NavMeshPath();
            foreach(var spot in hideSpots)
            {
                if(Vector3.Distance(spot,cat.transform.position)>settings.hideRange
                    || !NavMesh.SamplePosition(spot,out var hit,1.1f,filter)
                    || !agent.isOnNavMesh || !agent.CalculatePath(hit.position,route)
                    || route.status!=NavMeshPathStatus.PathComplete) continue;
                float score=Vector3.Distance(hit.position,player.position)-Vector3.Distance(hit.position,cat.transform.position)*settings.hideDistanceCost;
                if(!Clear(player.position+Vector3.up*1.1f,hit.position+Vector3.up*.3f)) score+=settings.hiddenBonus;
                if(score>best){best=score;destination=hit.position;}
            }
            if(destination.HasValue)cat.HideAt(destination.Value);
            else cat.StartHide();
        }
    }
}
