// AI-assisted: Codex. See Docs/prompt_log.md.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using WhereIsDave.Player;
using WhereIsDave.Core;
using WhereIsDave.UI;
using UnityEngine;

namespace WhereIsDave.Investigation
{
    public sealed class WitnessTalk : MonoBehaviour
    {
        const string AboutDave="Where did you see the cat?";
        const int RememberedTurns=3, ReplySentences=3, ReplyLength=260;
        public int timeoutMs=12000, budget=200, outputTokens=90;
        public bool Offline {get;private set;}
        public string Status {get;private set;}="Ready";
        public string Answer {get;private set;}
        public Func<string,int,CancellationToken,Task<string>> Provider=LocalDialogue.Generate;
        readonly Dictionary<Neighbor,List<(string asked,string said)>> history=new();
        TalkProfiles profiles;
        CancellationTokenSource pending;
        PlayerInputReader input;
        Interactor actor;
        NpcWitness npc;
        string question;
        bool focus;
        void Awake()
        {
            input=GetComponent<PlayerInputReader>();
            actor=GetComponent<Interactor>();
            profiles=Resources.Load<TalkProfiles>("SO_TalkProfiles");
            if(!profiles) profiles=ScriptableObject.CreateInstance<TalkProfiles>();
        }
        bool ModelReady=>!Offline && Provider!=null && budget>0 && (LocalDialogue.Ready || Provider!=LocalDialogue.Generate);
        public void SetOffline(bool value)
        {
            Offline=value;
            if(!value) LocalDialogue.Prepare();
            if(value && pending!=null){ Cancel(); Status="Template / offline"; }
        }
        public void Open(NpcWitness witness)
        {
            if(npc) return;
            npc=witness;
            actor.Book.Meet(witness.Memory.Name);
            input.InDialogue=true;
            Cursor.lockState=CursorLockMode.None;
            Cursor.visible=true;
            question="";
            focus=true;
            Ask(false,AboutDave);
        }
        void Cancel()
        {
            var request=pending;
            pending=null;
            request?.Cancel();
        }
        void OnDisable()=>Close();
        void Update()
        {
            if(npc && (!GetComponent<PlayerController>().enabled || GameManager.Current?.State!=GameState.Playing)) Close();
        }
        public void Close()
        {
            Cancel();
            if(!input || !input.InDialogue) return;
            npc=null;
            question="";
            input.InDialogue=false;
            if(GetComponent<PlayerController>().enabled && GameManager.Current?.State==GameState.Playing)
            {
                Cursor.lockState=CursorLockMode.Locked;
                Cursor.visible=false;
            }
        }

        /// <summary>
        /// The player says something (empty = asks about Dave). Questions about the cat go through the
        /// witness memory: C# decides what may be told and writes it to the notebook. Everything else is
        /// free small talk. The local model only words the answer; SpeechGuard removes invented sightings.
        /// </summary>
        public async void Ask(bool show,string message=null)
        {
            if(!npc || pending!=null) return;
            var memory=npc.Memory;
            string said=(message??question ?? "").Trim();
            if(said.Length==0) said=show?"Look at this clue I found.":AboutDave;
            question="";
            bool aboutCat=show || SpeechGuard.AboutCat(said);
            (string id,string place,string text) fact=aboutCat?memory.Ask(show && actor.Book.Clues.Count>0):("chat",null,null);
            if(fact.place!=null)
                actor.Book.AddWitness(fact.id,memory.Name,fact.place,fact.text,actor.Elapsed);
            if(!history.TryGetValue(memory.Who,out var turns)) history[memory.Who]=turns=new();
            string written=aboutCat?fact.text:profiles.SmallTalk(memory.Who,said,turns.Count);
            var watch=System.Diagnostics.Stopwatch.StartNew();
            void Finish(string answer,string mode)
            {
                Answer=answer;
                turns.Add((said,answer));
                if(turns.Count>RememberedTurns) turns.RemoveAt(0);
                Status=$"{mode}  /  {fact.id}  /  {watch.ElapsedMilliseconds} ms";
                Debug.Log("[Witness] "+Status);
            }
            if(!ModelReady){Finish(written,"Template / "+(Offline?"offline":"no model"));return;}
            // Aleric's condition is a rule the player must understand, so it is never reworded.
            if(fact.id=="locked"){Finish(written,"Template / locked");return;}
            budget--;
            using var request=new CancellationTokenSource();
            pending=request;
            Answer="...";
            Status="Local model ...";
            try
            {
                var task=Provider(Prompt(memory,fact,aboutCat,said,turns),outputTokens,request.Token);
                var timer=Task.Delay(Math.Max(1,timeoutMs),request.Token);
                var first=await Task.WhenAny(task,timer);
                if(request!=pending) return;
                if(first!=task){request.Cancel();Finish(written,"Template / timeout");return;}
                string line=SpeechGuard.Filter(await task,fact.place!=null?fact.text:null,aboutCat,ReplySentences,ReplyLength);
                if(line==null){Finish(written,"Template / rejected");return;}
                // The sighting itself is never left to the model: if it was not passed on, say it first.
                if(fact.place!=null && !SpeechGuard.Tells(line,fact.text)) line=written+" "+line;
                Finish(line,"Model");
            }
            catch(Exception){ if(request==pending) Finish(written,"Template / connection"); }
            finally {if(request==pending) pending=null;}
        }

        string Prompt(WitnessMemory memory,(string id,string place,string text) fact,bool aboutCat,string said,List<(string asked,string said)> turns)
        {
            string Safe(string text)=>new(text.Take(160).Where(c=>char.IsLetterOrDigit(c)||" ?.,'!:-".Contains(c)).ToArray());
            string knows=fact.place!=null?"\""+fact.text+"\" Pass this on in your own words, with the same place and time.":
                aboutCat?"You have not seen him today and have no idea where he is. Say so in your own way, without guessing.":
                "The player is not asking about the cat now. Do not bring him up.";
            var text=new StringBuilder("<|im_start|>system\nYou are ").Append(memory.Name).Append(", ")
                .Append(profiles.Get(memory.Who)?.persona).Append('\n').Append(profiles.setting)
                .Append("\nWhat you may say about the cat: ").Append(knows)
                .Append("\nRules: ").Append(profiles.rules).Append("<|im_end|>\n");
            foreach(var turn in turns)
                text.Append("<|im_start|>user\n").Append(Safe(turn.asked)).Append("<|im_end|>\n<|im_start|>assistant\n").Append(turn.said).Append("<|im_end|>\n");
            return text.Append("<|im_start|>user\n").Append(Safe(said)).Append("<|im_end|>\n<|im_start|>assistant\n<think>\n\n</think>\n\n").ToString();
        }

        void OnGUI()
        {
            if(!npc) return;
            using var screen=FieldUI.Scaled(out float sw,out float sh);
            float w=Mathf.Min(720,sw-24);
            const float height=214;
            var area=new Rect((sw-w)/2,sh-height-64,w,height);
            GUI.BeginGroup(area);
            FieldUI.Fill(new(0,0,w,height),FieldUI.Paper);
            FieldUI.Fill(new(0,0,w,49),FieldUI.Green);
            GUI.Label(new(18,7,w-112,36),npc.Prompt,FieldUI.Label(23,Color.white,true));
            if(FieldUI.Button(new(w-90,9,74,31),"Close")){Close();GUI.EndGroup();return;}
            GUI.Label(new(18,55,w-36,72),Answer,FieldUI.Label(Answer!=null && Answer.Length>130?16:20,FieldUI.Ink,true));
            GUI.SetNextControlName("WitnessQuestion");
            question=FieldUI.TextField(new(18,130,w-218,34),question ?? "",160);
            if(focus && Event.current.type==EventType.Repaint){GUI.FocusControl("WitnessQuestion");focus=false;}
            bool canAsk=pending==null;
            var current=Event.current;
            bool submit=current.type==EventType.KeyDown && current.keyCode==KeyCode.Return
                && GUI.GetNameOfFocusedControl()=="WitnessQuestion";
            if(submit) current.Use();
            GUI.enabled=canAsk;
            if(FieldUI.Button(new(w-193,130,68,34),"Ask",true) || (canAsk && submit)) Ask(false);
            GUI.enabled=canAsk && actor.Book.Clues.Count>0;
            if(FieldUI.Button(new(w-117,130,101,34),"Show clue")) Ask(true);
            GUI.enabled=true;
            string detail=pending!=null?"Thinking…":"Type anything and press Enter. An empty question asks about Dave.";
            if(GameDebugOverlay.Visible && pending==null) detail=Status+"    /    "+detail;
            GUI.Label(new(18,174,w-36,34),detail,FieldUI.Label(13,FieldUI.Ink));
            GUI.EndGroup();
        }
    }
}
