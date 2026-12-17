// AI-assisted: Codex. See Docs/prompt_log.md.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using WhereIsDave.AI;
using WhereIsDave.Player;

namespace WhereIsDave.Core
{
    public enum AudioCue
    {
        GrassStep, PavedStep, Clue, Paper, Bowl, Wrong, EveningBell,
        Delivery, Sunset, Click, Collar, Meow, ParkAmbience, Morning, Evening, FinalMinute
    }

    public sealed class ParkAudio : MonoBehaviour
    {
        public static ParkAudio Current {get;private set;}
        readonly Dictionary<AudioCue,AudioClip> clips=new();
        GameManager game;
        DaveBrain cat;
        CharacterController motor;
        AudioSource ui,nearby,ambience;
        readonly AudioSource[] mix=new AudioSource[2];
        int lead;
        float stepDistance;
        bool isPark;
        public AudioCue Music {get;private set;}
        public bool HasClip(AudioCue cue)=>clips.TryGetValue(cue,out var clip) && clip;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            Current=null;
            SceneManager.sceneLoaded-=Install;
            SceneManager.sceneLoaded+=Install;
        }

        static void Install(Scene scene,LoadSceneMode mode)
        {
            var manager=GameManager.Current;
            if(scene.name!=ProjectInfo.SceneMainMenu && (!manager || manager.gameObject.scene!=scene))return;
            var root=new GameObject("Park audio");
            SceneManager.MoveGameObjectToScene(root,scene);
            var audio=root.AddComponent<ParkAudio>();
            audio.game=scene.name==ProjectInfo.SceneMainMenu?null:manager;
            audio.isPark=scene.name==ParkLayout.SceneName;
            Current=audio;
        }

        void Start()
        {
            foreach(AudioCue cue in System.Enum.GetValues(typeof(AudioCue)))
                clips.Add(cue,Resources.Load<AudioClip>("Audio/"+cue));
            ui=Source(transform,"Effects",false,false);
            foreach(var player in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
                if(player.gameObject.scene==gameObject.scene)motor=player.GetComponent<CharacterController>();
            if(game)
            {
                game.FinalWarning+=OnFinalWarning;
                game.GameWon+=OnWon;
                game.GameLost+=OnLost;
                cat=FindAnyObjectByType<DaveBrain>();
                if(cat)
                {
                    nearby=Source(transform,"Dave sounds",true,false);
                    cat.StateChanged+=DaveChangedState;
                }
                ambience=Source(transform,"Park ambience",false,true);
                ambience.clip=clips[AudioCue.ParkAmbience];
                ambience.volume=.22f;
                if(ambience.clip)ambience.Play();
            }
            mix[0]=Source(transform,"Music A",false,true);
            mix[1]=Source(transform,"Music B",false,true);
            mix[0].volume=0;
            mix[1].volume=0;
            SetMusic(AudioCue.Morning);
        }

        static AudioSource Source(Transform parent,string name,bool spatial,bool loop)
        {
            var child=new GameObject(name);
            child.transform.SetParent(parent,false);
            var source=child.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.loop=loop;
            source.spatialBlend=spatial?1:0;
            source.rolloffMode=AudioRolloffMode.Linear;
            source.minDistance=1.5f;
            source.maxDistance=16;
            source.dopplerLevel=0;
            return source;
        }

        public void Play(AudioCue cue,float strength=1)
        {
            if(ui && HasClip(cue))ui.PlayOneShot(clips[cue],strength);
        }

        public void PlayAtDave(AudioCue cue)
        {
            if(!nearby || !cat || !HasClip(cue))return;
            nearby.transform.position=cat.transform.position+Vector3.up*.25f;
            nearby.PlayOneShot(clips[cue],.8f);
        }

        void OnFinalWarning()=>Play(AudioCue.EveningBell);
        void OnWon()=>Play(AudioCue.Delivery);
        void OnLost(LoseReason reason)=>Play(reason==LoseReason.Sunset?AudioCue.Sunset:AudioCue.Wrong);

        void DaveChangedState(DaveState before,DaveState next)
        {
            if(next==DaveState.Activity)PlayAtDave(AudioCue.Meow);
            if(next==DaveState.Follow)PlayAtDave(AudioCue.Collar);
        }

        void Update()
        {
            if(!mix[0])return;
            if(game)
            {
                var desired=game.Clock.Remaining<=60?AudioCue.FinalMinute:
                    game.Clock.Normalized>=.5f?AudioCue.Evening:AudioCue.Morning;
                if(desired!=Music && !game.IsRunOver)SetMusic(desired);
                ambience.volume=Mathf.MoveTowards(ambience.volume,game.State==GameState.Playing?.22f:0,
                    Time.unscaledDeltaTime*.55f);
                if(nearby && cat)nearby.transform.position=cat.transform.position+Vector3.up*.25f;
            }
            float level=!game ? .34f : game.IsRunOver?0:
                game.State==GameState.Paused?.095f:.29f;
            for(int slot=0;slot<mix.Length;slot++)
            {
                var source=mix[slot];
                source.volume=Mathf.MoveTowards(source.volume,slot==lead?level:0,Time.unscaledDeltaTime*.36f);
                if(slot!=lead && source.volume<=0 && source.isPlaying)source.Stop();
            }
            TickSteps();
        }

        void SetMusic(AudioCue cue)
        {
            Music=cue;
            lead=1-lead;
            var source=mix[lead];
            source.Stop();
            source.clip=clips[cue];
            source.volume=0;
            if(source.clip)source.Play();
        }

        void TickSteps()
        {
            if(!motor || !game || game.State!=GameState.Playing || !motor.isGrounded)
            {
                stepDistance=0;
                return;
            }
            var velocity=motor.velocity;
            float speed=new Vector2(velocity.x,velocity.z).magnitude;
            if(speed<.45f){stepDistance=0;return;}
            stepDistance+=speed*Time.deltaTime;
            if(stepDistance<1.35f)return;
            stepDistance%=1.35f;
            var p=motor.transform.position;
            float lane=Mathf.Sqrt(p.x*p.x/(38*38)+(p.z-1)*(p.z-1)/(26*26));
            float path=Mathf.Sqrt(p.x*p.x/(24*24)+(p.z-1)*(p.z-1)/(15.5f*15.5f));
            bool paved=isPark ? Mathf.Abs(lane-1)<.10f || Mathf.Abs(path-1)<.075f : Mathf.Abs(p.z)<7;
            Play(paved?AudioCue.PavedStep:AudioCue.GrassStep,.26f);
        }

        void OnDestroy()
        {
            if(Current==this)Current=null;
            if(cat)cat.StateChanged-=DaveChangedState;
            if(!game)return;
            game.FinalWarning-=OnFinalWarning;
            game.GameWon-=OnWon;
            game.GameLost-=OnLost;
        }
    }
}
