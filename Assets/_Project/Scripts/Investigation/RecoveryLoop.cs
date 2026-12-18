// AI-assisted: Codex. See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.AI;
using WhereIsDave.Core;
using WhereIsDave.Player;

namespace WhereIsDave.Investigation
{
    public sealed class RecoveryLoop : MonoBehaviour
    {
        DaveBrain cat;
        GameManager game;
        LevelAnchor home;
        DaveSensesSettings settings;
        public DaveSenses Senses {get;private set;}
        GameObject bowl;
        DaveDirector director;
        PlayerController player;
        bool bowlRewarded;
        float expires;
        public string Notice {get;private set;}
        float noticeUntil;
        public bool HasBowl => bowl;
        public bool CanFeedNearby => cat.State!=DaveState.Follow && !bowl && Distance(cat.transform.position)<=settings.bowlRange
            && Senses.Clear(transform.position+Vector3.up,cat.transform.position+Vector3.up*.35f);
        public bool CanInvite => cat.AtBowl && Distance(cat.transform.position)<=settings.inviteRadius
            && Senses.Clear(transform.position+Vector3.up,cat.transform.position+Vector3.up*.35f);
        public string Prompt => Time.time<noticeUntil ? Notice : CanInvite ? "[E]   Call Dave over"
            : cat.State==DaveState.Follow ? "Walk Dave back to Kaelen's door" : "";
        public void Bind(DaveBrain dave,GameManager manager,PlayerController player)
        {
            cat=dave;
            director=cat.GetComponent<DaveDirector>();
            this.player=player;
            game=manager;
            settings=Resources.Load<DaveSensesSettings>("SO_DaveSenses");
            if(!settings)settings=ScriptableObject.CreateInstance<DaveSensesSettings>();
            bool gym=gameObject.scene.name=="DevGym";
            home=LevelAnchor.Find(LevelAnchorType.KaelenDoor);
            if(!home && gym)home=LevelAnchor.Find(LevelAnchorType.PlayerStart);
            Senses=new DaveSenses(cat,player,settings,gym);
        }
        float Distance(Vector3 point)=>Vector3.Distance(transform.position,point);
        public void Say(string text){Notice=text;noticeUntil=Time.time+3f;}
        public bool CanGuess(StopMarker stop)=>stop && Distance(stop.Position)<=settings.guessRadius;
        public bool Guess(StopMarker stop,Notebook book,float elapsed)
        {
            if(game.State!=GameState.Playing || !CanGuess(stop))return false;
            bool right=cat.State==DaveState.Activity && cat.CurrentStop==stop;
            book.AddGuess(stop.Definition.displayName,elapsed,right);
            Say(right?"Dave is here. Approach slowly and place the bowl with F.":"Dave isn't at that stop.");
            if(right && director) director.RecordSuccessfulGuess(stop);
            if(!right)
            {
                if(game.WrongGuesses+1<game.MaxWrongGuesses)
                    ParkAudio.Current?.Play(AudioCue.Wrong,.7f);
                game.RegisterWrongGuess();
            }
            return true;
        }

        public bool PlaceBowl()
        {
            if(game.State!=GameState.Playing || cat.State==DaveState.Follow || bowl)return false;
            Vector3 position=transform.position+transform.forward*.65f;
            if(Physics.Raycast(position+Vector3.up*.5f,Vector3.down,out var floor,1.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                && !floor.transform.IsChildOf(transform))position.y=floor.point.y;
            bowl=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bowl.name="Food bowl";
            ParkAudio.Current?.Play(AudioCue.Bowl,.7f);
            bowl.transform.position=position+Vector3.up*.08f;
            bowl.transform.localScale=new Vector3(.48f,.07f,.48f);
            bowl.GetComponent<Collider>().enabled=false;
            var skin=new MaterialPropertyBlock();
            skin.SetColor("_BaseColor",new Color(.72f,.26f,.13f));
            bowl.GetComponent<Renderer>().SetPropertyBlock(skin);
            expires=Time.time+settings.bowlLifetime;
            if(cat.State==DaveState.Hide || cat.State==DaveState.Shortcut || Senses.Level==DaveAwareness.Spooked)Say("Dave is spooked. Give him space.");
            else if(Vector3.Distance(cat.transform.position,position)>settings.bowlRange)Say("Bowl placed. Dave is too far away.");
            else if(cat.Utility.Needs.hunger<(director && director.Adaptation != null ? director.Adaptation.BowlHunger(settings.bowlHunger) : settings.bowlHunger))Say("Dave isn't hungry yet.");
            else if(cat.StartGoToBowl(position))Say("Dave noticed the food. Wait for him to reach it.");
            else Say("Dave can't reach this bowl.");
            return true;
        }

        public bool Invite()
        {
            if(!CanInvite || game.State!=GameState.Playing || !cat.BeginFollow(transform))return false;
            ClearBowl();
            Say("Dave is following. Walk him to Kaelen's door.");
            return true;
        }
        public void RecordFreshTrack()
        {
            if (director && player && player.IsRunning) director.Adaptation?.RecordChase();
        }

        void ClearBowl()
        {
            if(bowl)Destroy(bowl);
            bowl=null;
            bowlRewarded=false;
        }
        void OnDestroy()=>ClearBowl();
        void LateUpdate()
        {
            if(!cat || game.State!=GameState.Playing)return;
            if (bowl && cat.AtBowl && !bowlRewarded)
            {
                bowlRewarded=true;
                if (director) director.Adaptation?.RecordBowl();
            }
            if(bowl && Time.time>=expires)
            {
                ClearBowl();
                if(cat.State==DaveState.GoToBowl)cat.CancelRecovery();
            }
            Senses.Tick(Time.deltaTime);
            if(home && cat.State==DaveState.Follow && Distance(home.transform.position)<=settings.deliveryRadius
                && Vector3.Distance(cat.transform.position,home.transform.position)<=settings.deliveryRadius)game.Win();
        }
    }
}
