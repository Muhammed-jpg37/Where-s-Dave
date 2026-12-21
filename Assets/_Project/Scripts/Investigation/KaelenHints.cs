// AI-assisted: written with Codex: Kaelen's hint in the middle of the day; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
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
            game.FinalWarning+=Final;
        }

        void OnDestroy()
        {
            if(!game)return;
            game.MidDayWarning-=Midday;
            game.FinalWarning-=Final;
        }

        void Midday()
        {
            if(book.EvidenceToday==0)OfferHint();
            else Show("Half the day is gone, dear. Compare your notes and guess where he is.");
        }

        void Final()=>Show("The sun is almost down! Please, bring Dave home now.");

        void Show(string text)
        {
            Text=text;
            showUntil=Time.time+12;
            nextReminder=Time.time+45;
        }

        public void OfferHint()
        {
            if(!game || !game.Settings || !game.Clock || game.State!=GameState.Playing
                || !game.Clock.Running || Time.time<nextReminder)return;
            if(game.Clock.Remaining<=0)return;
            Show(book.Clues.Count==0
                ? "Start by my front door. There is a photo worth looking at."
                : book.Statements.Count==0
                    ? "Try Bram behind the grocery. Bring a clue when you talk to Sir Aleric."
                    : "Check Field notes. Compare a witness's place and time with the latest trail.");
            Count++;
        }

        void OnGUI()
        {
            if(!game || game.State!=GameState.Playing || Text==null || Time.time>=showUntil)return;
            if ((input && (input.InDialogue || input.InNotebook)) || (player && !player.enabled)) return;
            using var screen=FieldUI.Scaled(out float w,out _);
            float width=Mathf.Min(620,w-480);
            var rect=new Rect((w-width)/2,16,width,76);
            GUI.depth=1;
            FieldUI.Fill(rect,FieldUI.Paper);
            GUI.Label(new(rect.x+16,rect.y+8,width-32,25),"KAELEN",FieldUI.Label(14,FieldUI.Green,true));
            GUI.Label(new(rect.x+16,rect.y+29,width-32,45),Text,FieldUI.Label(16,FieldUI.Ink));
        }
    }
}
