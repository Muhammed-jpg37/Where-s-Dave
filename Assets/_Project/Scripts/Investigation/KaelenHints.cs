// AI-assisted: Codex. See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.Core;
using WhereIsDave.UI;
using WhereIsDave.Player;

namespace WhereIsDave.Investigation
{
    public sealed class KaelenHints : MonoBehaviour
    {
        GameManager game;
        Notebook book;
        PlayerInputReader input;
        PlayerController player;
        float showUntil,nextReminder;
        public string Text {get;private set;}
        public int Count {get;private set;}

        public void Bind(GameManager manager,Notebook notebook)
        {
            game=manager;
            book=notebook;
            input=GetComponent<PlayerInputReader>();
            player=GetComponent<PlayerController>();
            game.MidDayWarning+=Midday;
        }

        void OnDestroy()
        {
            if(game)game.MidDayWarning-=Midday;
        }

        void Midday()
        {
            if(book.EvidenceToday==0)OfferHint();
        }

        public void OfferHint()
        {
            if(!game || !game.Settings || !game.Clock || game.State!=GameState.Playing
                || !game.Clock.Running || Time.time<nextReminder)return;
            if(game.Clock.Remaining<=0)return;
            Text=book.Clues.Count==0
                ? "Start by my front door. There is a photo worth looking at."
                : book.Statements.Count==0
                    ? "Try Bram behind the grocery. Bring a clue when you talk to Sir Aleric."
                    : "Check Field notes. Compare a witness's place and time with the latest trail.";
            showUntil=Time.time+12;
            nextReminder=Time.time+45;
            Count++;
        }

        void OnGUI()
        {
            if(!game || game.State!=GameState.Playing || Text==null || Time.time>=showUntil)return;
            if ((input && (input.InDialogue || input.InNotebook)) || (player && !player.enabled)) return;
            float width=Mathf.Min(620,Screen.width-24);
            var rect=new Rect((Screen.width-width)/2,Debug.isDebugBuild?180:92,width,68);
            GUI.depth=1;
            FieldUI.Fill(rect,FieldUI.Paper);
            GUI.Label(new(rect.x+16,rect.y+8,width-32,25),"KAELEN",FieldUI.Label(14,FieldUI.Green,true));
            GUI.Label(new(rect.x+16,rect.y+29,width-32,37),Text,FieldUI.Label(16,FieldUI.Ink));
        }
    }
}
