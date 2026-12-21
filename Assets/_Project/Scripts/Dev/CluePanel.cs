// AI-assisted: written with Codex: clue tools in the developer panel. See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.Investigation;

namespace WhereIsDave.Dev
{
    public sealed partial class DevPanel
    {
        void ClueTools()
        {
            var inspector=player.GetComponent<Interactor>();
            if(!inspector || inspector.Items==null) return;
            Range("Reach (m)",.5f,6,inspector.Range,v=>inspector.Range=v);
            Option(Box(content,"row"),"Show radius",inspector.ShowRadius,v=>inspector.ShowRadius=v);
            var row=Box(content,"row");
            ActionButton(row,"Collect all",()=>{
                foreach(var clue in inspector.Items) clue.Inspect(inspector);
                Select(8);
            });
            ActionButton(row,"Reset clues",()=>{inspector.ResetClues(); Select(8);});
            ActionButton(row,"Default range",()=>{inspector.Range=player.Settings.interactionRange; Select(8);});
            Text(content,$"EVIDENCE    /    {inspector.Book.Clues.Count} of {inspector.Items.Length}","heading");
            foreach(var clue in inspector.Items)
            {
                var c=clue.Definition;
                bool found=inspector.Book.Has(c);
                Text(content,(found ? "FOUND   " : "OPEN   ")+c.id+"   "+c.title,"hint");
                var actions=Box(content,"row");
                ActionButton(actions,"Go to clue",()=>Move(clue.Point+Vector3.back*.65f));
                if(!found) ActionButton(actions,"Spawn here",()=>{
                    var pos=player.transform.position+player.transform.forward*1.15f;
                    clue.PlaceAt(pos+Vector3.up*.2f,"Debug spawn");
                    Physics.SyncTransforms();
                });
            }
        }
    }
}
