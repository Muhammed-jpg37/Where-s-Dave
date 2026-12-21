// AI-assisted: written with Codex: what the neighbors see and remember; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using WhereIsDave.AI;
using WhereIsDave.Core;

namespace WhereIsDave.Investigation
{
    public enum Neighbor { Bram, Wren, Aleric, Isolde, Kaelen }

    public sealed class WitnessMemory
    {
        public readonly Neighbor Who;
        public readonly string Name;
        public const string Street="the street";
        /// <summary>place is what the neighbor says; truth is what they really saw (only Isolde's differ).</summary>
        public readonly List<(string place,int seconds,string action,string truth)> Entries=new();
        public float GossipChance=.5f;
        int asks;
        public WitnessMemory(Neighbor who)
        {
            Who=who;
            Name=new[]{"Grocer Bram","Wren","Sir Aleric","Isolde","Kaelen"}[(int)who];
        }
        public void Record(string place,int seconds,string action,string other,float roll)
        {
            string truth=place;
            if(Who==Neighbor.Isolde && roll<GossipChance && other!=null) place=other;
            Entries.Add((place,seconds,action,truth));
        }
        /// <summary>
        /// What this neighbor tells about Dave. evidence: a clue was shown. relevant: the clue concerns them,
        /// so they tell everything they know: Bram also remembers the time, Isolde stops gossiping.
        /// seen is the moment of the sighting, or -1 when they did not say.
        /// </summary>
        public (string id,string place,string text,float seen) Ask(bool evidence,bool relevant=false)
        {
            asks++;
            if(Who==Neighbor.Kaelen)
                return ("kaelen",null,"I haven't seen him since this morning, dear. Please bring him home before sunset.",-1);
            if(Who==Neighbor.Aleric && (asks==1 || !evidence))
                return ("locked",null,"Bring me a clue. Then we can talk.",-1);
            if(Entries.Count==0) return ("empty",null,"I haven't seen him today. Try another neighbor.",-1);
            var e=Entries[^1];
            bool full=relevant && (Who==Neighbor.Bram || e.place!=e.truth);
            string place=full?e.truth:e.place;
            bool timed=full || Who!=Neighbor.Bram;
            string cat=Who==Neighbor.Wren?"Cinnamon":"Dave";
            string detail=!timed?".":$" at {DayTime.Label(e.seconds)}, {e.action}.";
            string where=place switch
            {
                "Behind the grocery"=>"behind the grocery",
                "Under Isolde's balcony"=>"under Isolde's balcony",
                "Park bench"=>"by the park bench",
                _=>"near "+place
            };
            return (Who.ToString()+Entries.Count+(full?"full":""),place,$"I saw {cat} {where}"+detail,timed?e.seconds:-1);
        }
    }

    public sealed class NpcWitness : MonoBehaviour,IInteractable
    {
        public WitnessMemory Memory {get; private set;}
        public string Prompt=>Memory.Name;
        public Vector3 Point=>transform.position+Vector3.up*.85f;
        Interactor actor;
        DaveBrain cat;
        bool seen;
        DaveState last;
        public bool Inspect(Interactor player)
        {
            player.GetComponent<WitnessTalk>().Open(this);
            return true;
        }

        public static bool InCone(Vector3 forward,Vector3 delta,float radius=10,float degrees=120)
            =>delta.sqrMagnitude<=radius*radius && Vector3.Dot(forward,delta.normalized)>=Mathf.Cos(degrees*.5f*Mathf.Deg2Rad);
        WitnessSettings settings;

        /// <summary>The wrong place in Isolde's gossip: any other stop, picked by roll (0-1).</summary>
        public static StopMarker OtherStop(IEnumerable<StopMarker> stops,StopMarker real,float roll)
        {
            var others=stops.Where(s=>s && s.Definition && s!=real).OrderBy(s=>s.Definition.mapNumber).ToList();
            return others.Count==0?null:others[Mathf.Min((int)(roll*others.Count),others.Count-1)];
        }

        void LateUpdate()
        {
            if(!cat || GameManager.Current?.State!=GameState.Playing) return;
            Vector3 pos=cat.transform.position;
            Vector3 eye=Point+Vector3.up*.45f;
            if(cat.State==DaveState.Hide || cat.InShortcut || !InCone(transform.forward,pos-transform.position,settings.radius,settings.fieldOfView)
                || (Physics.Linecast(eye,pos+Vector3.up*.3f,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                    && !hit.transform.IsChildOf(cat.transform)))
            { seen=false; return; }
            if(seen && (last==cat.State || cat.State!=DaveState.Activity)) return;
            var stop=StopMarker.Active.OrderBy(s=>(s.Position-pos).sqrMagnitude).FirstOrDefault();
            if(!stop) return;
            seen=true;
            last=cat.State;
            string action=last==DaveState.Activity && cat.CurrentStop ?
                (cat.CurrentStop.Definition.activity switch {DaveActivity.Play=>"playing", DaveActivity.Sleep=>"sleeping", _=>"eating"}) :
                last==DaveState.Decide?"looking around":"walking";
            var other=OtherStop(StopMarker.Active,stop,Random.value);
            Memory.Record((stop.Position-pos).magnitude<=settings.atStopRange?stop.Definition.displayName:WitnessMemory.Street,
                (int)actor.Elapsed,action,other?other.Definition.displayName:null,
                Memory.Who==Neighbor.Isolde?Random.value:1);
        }

        public static void Install(Interactor player)
        {
            var cat=Object.FindAnyObjectByType<DaveBrain>();
            if(!cat) return;
            var config=Resources.Load<WitnessSettings>("SO_WitnessSettings");
            if(!config) config=ScriptableObject.CreateInstance<WitnessSettings>();
            var talk=player.gameObject.AddComponent<WitnessTalk>();
            talk.budget=config.budget;
            talk.timeoutMs=config.timeoutMs;
            talk.outputTokens=config.outputTokens;
            talk.Limits=config;
            talk.SetOffline(config.offline);
            bool gym=player.gameObject.scene.name=="DevGym";
            void Spawn(Neighbor who,float x,float z,float angle,string tint)
            {
                var root=new GameObject(who.ToString());
                root.transform.SetPositionAndRotation(new Vector3(x,0,z),Quaternion.Euler(0,angle,0));
                var npc=root.AddComponent<NpcWitness>();
                npc.settings=config;
                npc.actor=player;
                npc.cat=who==Neighbor.Kaelen?null:cat; // Kaelen waits at home and is no witness
                npc.Memory=new WitnessMemory(who){GossipChance=config.gossipChance};
                var trigger=root.AddComponent<CapsuleCollider>();
                trigger.center=Vector3.up*.8f;
                trigger.height=1.6f;
                trigger.radius=.32f;
                trigger.isTrigger=true;
                if(who==Neighbor.Wren) root.transform.localScale=Vector3.one*.78f;
                var model = Resources.Load<GameObject>("DaveWitnesses/" + who);
                if (model)
                {
                    Instantiate(model, root.transform, false);
                    return;
                }
                void Part(string label,Vector3 point,Vector3 size,string hex,PrimitiveType shape=PrimitiveType.Cube)
                {
                    var part=GameObject.CreatePrimitive(shape);
                    part.name=label;
                    part.transform.SetParent(root.transform,false);
                    part.transform.localPosition=point;
                    part.transform.localScale=size;
                    part.GetComponent<Collider>().enabled=false;
                    ColorUtility.TryParseHtmlString("#"+hex,out var color);
                    var block=new MaterialPropertyBlock();
                    block.SetColor("_BaseColor",color);
                    block.SetColor("_Color",color);
                    part.GetComponent<Renderer>().SetPropertyBlock(block);
                }
                Part("Coat",new(0,.94f,0),new(.58f,.76f,.42f),tint);
                Part("Face",new(0,1.54f,0),Vector3.one*.51f,"F1B580",PrimitiveType.Sphere);
                Part("Cap",new(0,1.76f,0),new(.59f,.24f,.57f),tint,PrimitiveType.Sphere);
                Part("Brim",new(0,1.7f,.05f),new(.7f,.05f,.69f),"442B32");
                Part("Scarf",new(0,1.29f,0),new(.61f,.1f,.46f),"FFCF65");
                if(who==Neighbor.Bram) Part("Apron",new(0,.86f,.22f),new(.43f,.68f,.03f),"FBEED0");
                foreach(int side in new[]{-1,1})
                {
                    Part("Eye",new(.09f*side,1.54f,.24f),new(.045f,.065f,.03f),"332027");
                    Part("Boot",new(.16f*side,.29f,0),new(.22f,.58f,.3f),"392930");
                    Part("Sleeve",new(.37f*side,1,0),new(.15f,.55f,.32f),tint);
                    Part("Hand",new(.37f*side,.69f,0),Vector3.one*.19f,"F1B580",PrimitiveType.Sphere);
                }
            }
            if(player.gameObject.scene.name==ParkLayout.SceneName)
            {
                Spawn(Neighbor.Bram,-29,-27,115,"277568");
                Spawn(Neighbor.Wren,34,-37,-90,"CE5833");
                Spawn(Neighbor.Aleric,43,24,-45,"355280");
                Spawn(Neighbor.Isolde,-39,18,65,"984572");
                Spawn(Neighbor.Kaelen,ParkLayout.Kaelen.x,ParkLayout.Kaelen.z,205,"C95F7B");
            }
            else if(gym)
            {
                Spawn(Neighbor.Bram,-2,-1,60,"277568");
                Spawn(Neighbor.Wren,-7,3,0,"CE5833");
                Spawn(Neighbor.Aleric,7,3,0,"355280");
                Spawn(Neighbor.Isolde,14,8,0,"984572");
            }
            else
            {
                Spawn(Neighbor.Bram,-1.5f,-25.8f,45,"277568");
                Spawn(Neighbor.Wren,27,-28,180,"CE5833");
                Spawn(Neighbor.Aleric,31,20,0,"355280");
                Spawn(Neighbor.Isolde,10.7f,23.2f,-95,"984572");
            }
        }
    }
}
