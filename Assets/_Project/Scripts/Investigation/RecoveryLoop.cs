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
        PlayerInputReader input;
        bool bowlRewarded;
        float expires,nextLure;
        int bowlsUsed;
        Notebook book;
        public string Notice {get;private set;}
        float noticeUntil;
        public bool HasBowl => bowl;
        /// <summary>Bowls the player can still place today.</summary>
        public int BowlsLeft => Mathf.Max(0,settings.bowlsPerDay+(book!=null?book.FindsToday:0)*settings.bowlsPerFind-bowlsUsed);
        public int BowlsPerFind => settings.bowlsPerFind;
        float HungerNeeded => director && director.Adaptation!=null ? director.Adaptation.BowlHunger(settings.bowlHunger) : settings.bowlHunger;
        public bool DaveHungry => cat.Utility!=null && cat.Utility.Needs.hunger>=HungerNeeded;
        public bool CanFeedNearby => cat.State!=DaveState.Follow && !bowl && BowlsLeft>0 && Distance(cat.transform.position)<=settings.bowlRange
            && Senses.Clear(transform.position+Vector3.up,cat.transform.position+Vector3.up*.35f);
        public bool CanInvite => cat.AtBowl && Distance(cat.transform.position)<=settings.inviteRadius
            && Senses.Clear(transform.position+Vector3.up,cat.transform.position+Vector3.up*.35f);
        public string Prompt => Time.time<noticeUntil ? Notice : CanInvite ? "[E]   Call Dave over"
            : cat.State==DaveState.Follow ? "Walk Dave back to Kaelen's door" : "";
        public void Bind(DaveBrain dave,GameManager manager,PlayerController player,Notebook notebook)
        {
            book=notebook;
            cat=dave;
            director=cat.GetComponent<DaveDirector>();
            this.player=player;
            input=player.GetComponent<PlayerInputReader>();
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
            Say(right?"Dave is here and stays a while. Walk up slowly and place a bowl [F].":"Dave isn't at that stop.");
            if(right)cat.StayLonger(settings.guessHold);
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
            if(BowlsLeft==0)
            {
                Say("No bowls left. Find a new clue or ask a witness to get one.");
                return false;
            }
            bowlsUsed++;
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
            nextLure=Time.time+.5f;
            if(cat.State==DaveState.Hide || cat.State==DaveState.Shortcut || Senses.Level==DaveAwareness.Spooked)Say("Dave is spooked. Give him space.");
            else if(Vector3.Distance(cat.transform.position,position)>settings.bowlRange)Say("Bowl placed. Dave comes if he passes close by.");
            else if(!DaveHungry)Say("Dave isn't hungry yet. He may come while the bowl is out.");
            else if(cat.StartGoToBowl(position))Say("Dave noticed the food. Wait for him to reach it.");
            else Say("Dave can't reach this bowl.");
            return true;
        }

        /// <summary>A bowl keeps working while it stands: Dave comes once he is near, calm and hungry.</summary>
        void Lure()
        {
            if(!bowl || Time.time<nextLure)return;
            nextLure=Time.time+.5f;
            if(cat.State is not (DaveState.Decide or DaveState.Walk or DaveState.Activity) || !DaveHungry || Senses.Level>=DaveAwareness.Alert
                || Vector3.Distance(cat.transform.position,bowl.transform.position)>settings.bowlRange)return;
            if(cat.StartGoToBowl(bowl.transform.position))Say("Dave noticed the food. Wait for him to reach it.");
        }

        /// <summary>A small sign over Dave tells whether a bowl would work now.</summary>
        void OnGUI()
        {
            var view=Camera.main;
            if(!view || !cat || game.State!=GameState.Playing || (player && !player.enabled) || cat.InShortcut
                || cat.State is DaveState.Hide or DaveState.Follow or DaveState.GoToBowl)return;
            if(input && (input.InDialogue || input.InNotebook))return;
            Vector3 head=cat.transform.position+Vector3.up*.35f;
            if(Distance(cat.transform.position)>settings.hungerSignRange || !Senses.Clear(view.transform.position,head))return;
            var point=view.WorldToScreenPoint(cat.transform.position+Vector3.up*.95f);
            if(point.z<=0)return;
            bool hungry=DaveHungry;
            string text=hungry?"HUNGRY":"Not hungry";
            var area=new Rect(point.x-48,Screen.height-point.y-44,96,24);
            WhereIsDave.UI.FieldUI.Fill(area,hungry?WhereIsDave.UI.FieldUI.Gold:WhereIsDave.UI.FieldUI.Paper);
            var style=WhereIsDave.UI.FieldUI.Label(14,WhereIsDave.UI.FieldUI.Ink,hungry);
            style.alignment=TextAnchor.MiddleCenter;
            GUI.Label(area,text,style);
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
            Lure();
            if(home && cat.State==DaveState.Follow && Distance(home.transform.position)<=settings.deliveryRadius
                && Vector3.Distance(cat.transform.position,home.transform.position)<=settings.deliveryRadius)game.Win();
        }
    }
}
