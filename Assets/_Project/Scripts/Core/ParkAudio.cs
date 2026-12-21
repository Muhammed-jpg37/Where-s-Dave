// AI-assisted: written with Codex: plays music, ambience and sound effects; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using WhereIsDave.AI;
using WhereIsDave.Player;
using WhereIsDave.UI;

namespace WhereIsDave.Core
{
    public enum AudioCue
    {
        GrassStep, PavedStep, Clue, Paper, Bowl, Wrong, EveningBell,
        Delivery, Sunset, Click, Collar, Meow, ParkAmbience, Morning, Evening, FinalMinute, Purr
    }

    public sealed class ParkAudio : MonoBehaviour
    {
        public static ParkAudio Current {get;private set;}
        /// <summary>Every cue may have variants: GrassStep, GrassStep2, GrassStep3 ...</summary>
        readonly Dictionary<AudioCue,List<AudioClip>> clips=new();
        readonly Dictionary<AudioCue,int> lastVariant=new();
        ParkAudioSettings settings;
        GameManager game;
        DaveBrain cat;
        CharacterController motor;
        AudioSource ui,nearby,ambience,purr;
        readonly AudioSource[] mix=new AudioSource[2];
        int lead;
        float stepDistance;
        bool isPark;
        public AudioCue Music {get;private set;}
        public bool HasClip(AudioCue cue)=>clips.TryGetValue(cue,out var list) && list.Count>0;
        public int Variants(AudioCue cue)=>clips.TryGetValue(cue,out var list)?list.Count:0;

        AudioClip Pick(AudioCue cue)
        {
            if(!HasClip(cue))return null;
            var list=clips[cue];
            int index=Random.Range(0,list.Count);
            // The same step twice in a row sounds like a machine.
            if(list.Count>1 && lastVariant.TryGetValue(cue,out int last) && index==last)index=(index+1)%list.Count;
            lastVariant[cue]=index;
            return list[index];
        }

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
            settings=Resources.Load<ParkAudioSettings>("SO_ParkAudio");
            if(!settings)settings=ScriptableObject.CreateInstance<ParkAudioSettings>();
            foreach(AudioCue cue in System.Enum.GetValues(typeof(AudioCue)))
            {
                var list=new List<AudioClip>();
                for(var clip=Resources.Load<AudioClip>("Audio/"+cue);clip;clip=Resources.Load<AudioClip>("Audio/"+cue+(list.Count+1)))list.Add(clip);
                clips.Add(cue,list);
            }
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
                    nearby.minDistance=settings.daveHearing.x;
                    nearby.maxDistance=settings.daveHearing.y;
                    purr=Source(transform,"Dave purring",true,true);
                    purr.minDistance=settings.purrHearing.x;
                    purr.maxDistance=settings.purrHearing.y;
                    purr.clip=Pick(AudioCue.Purr);
                    purr.volume=0;
                    cat.StateChanged+=DaveChangedState;
                }
                ambience=Source(transform,"Park ambience",false,true);
                ambience.clip=Pick(AudioCue.ParkAmbience);
                ambience.volume=settings.ambience*GamePreferences.Effects;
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
            if(ui && HasClip(cue))ui.PlayOneShot(Pick(cue),strength*GamePreferences.Effects);
        }

        public void PlayAtDave(AudioCue cue)
        {
            if(!nearby || !cat || !HasClip(cue))return;
            nearby.transform.position=cat.transform.position+Vector3.up*.25f;
            nearby.PlayOneShot(Pick(cue),settings.daveVoice*GamePreferences.Effects);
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
                var desired=game.Clock.IsFinalPhase?AudioCue.FinalMinute:
                    game.Clock.Normalized>=settings.eveningFrom?AudioCue.Evening:AudioCue.Morning;
                if(desired!=Music && !game.IsRunOver)SetMusic(desired);
                ambience.volume=Mathf.MoveTowards(ambience.volume,game.State==GameState.Playing?settings.ambience*GamePreferences.Effects:0,
                    Time.unscaledDeltaTime*settings.ambienceFade);
                Purring();
                if(nearby && cat)nearby.transform.position=cat.transform.position+Vector3.up*.25f;
            }
            float level=GamePreferences.Music*(!game ? settings.menuMusic : game.IsRunOver?0:
                game.State==GameState.Paused?settings.pausedMusic:settings.dayMusic);
            for(int slot=0;slot<mix.Length;slot++)
            {
                var source=mix[slot];
                source.volume=Mathf.MoveTowards(source.volume,slot==lead?level:0,Time.unscaledDeltaTime*settings.musicFade);
                if(slot!=lead && source.volume<=0 && source.isPlaying)source.Stop();
            }
            TickSteps();
        }

        /// <summary>A content Dave purrs: asleep or at the food bowl. Quiet, only heard close by.</summary>
        void Purring()
        {
            if(!purr || !cat || !purr.clip)return;
            purr.transform.position=nearby.transform.position;
            bool content=game.State==GameState.Playing && !cat.InShortcut && (cat.IsSleeping || cat.AtBowl);
            purr.volume=Mathf.MoveTowards(purr.volume,content?settings.purr*GamePreferences.Effects:0,Time.unscaledDeltaTime*settings.ambienceFade);
            if(content && !purr.isPlaying)purr.Play();
            else if(!content && purr.volume<=0 && purr.isPlaying)purr.Stop();
        }

        void SetMusic(AudioCue cue)
        {
            Music=cue;
            lead=1-lead;
            var source=mix[lead];
            source.Stop();
            source.clip=Pick(cue);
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
            if(speed<settings.stepMinSpeed){stepDistance=0;return;}
            stepDistance+=speed*Time.deltaTime;
            if(stepDistance<settings.stepLength)return;
            stepDistance%=settings.stepLength;
            var p=motor.transform.position;
            bool paved=isPark ? ParkLayout.OnRing(p,ParkLayout.StreetRing,settings.streetBand) || ParkLayout.OnRing(p,ParkLayout.PathRing,settings.pathBand) : Mathf.Abs(p.z)<7;
            Play(paved?AudioCue.PavedStep:AudioCue.GrassStep,settings.footstep);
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
