// AI-assisted: written with Codex: the trail of paw prints behind Dave; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using System.Collections.Generic;
using UnityEngine;


namespace WhereIsDave.AI
{
    [RequireComponent(typeof(DaveBrain))]
    public class DaveTrail : MonoBehaviour
    {
        readonly List<DaveTrack> pool=new();
        DaveBrain brain;
        Vector3 last;
        float distance;
        int cursor;
        public int Count => pool.Count;
        public string Signal => brain.State==DaveState.RecoverySleep ? "Z z z" : brain.Peeking ? "Peek..." :
            brain.State==DaveState.Hide ? "" :
            brain.Reaction==DaveAwareness.Alert ? "!" :
            brain.Reaction==DaveAwareness.Suspicious ? "?" :
            brain.State==DaveState.Activity && brain.CurrentStop ?
            brain.CurrentStop.Definition.activity switch {
                DaveActivity.Eat => "Munch...",
                DaveActivity.Sleep => "Z z z",
                _ => "Pounce!"
            } : "";

        void Start()
        {
            brain=GetComponent<DaveBrain>();
            last=transform.position;
        }

        void LateUpdate()
        {
            Vector3 point=transform.position;
            float step=Vector3.Distance(last,point);
            last=point;
            if(Time.deltaTime<=0 || !brain.Settings || !brain.Settings.pawModel || !brain.Settings.furModel) return;
            if(brain.State!=DaveState.Walk) { distance=0; return; }
            distance+=step;
            if(distance<brain.Settings.trackSpacing) return;
            distance=0;
            Drop(point,cursor%2==1);
        }

        public void Drop(Vector3 point,bool fur=false)
        {
            if(!brain.Settings.pawModel || !brain.Settings.furModel)return;
            int slot=cursor++%brain.Settings.maxTracks;
            DaveTrack track;
            if(slot>=pool.Count)
            {
                var obj=new GameObject("Dave trail");
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(obj,gameObject.scene);
                var col=obj.AddComponent<SphereCollider>();
                col.isTrigger=true;
                col.radius=.17f;
                track=obj.AddComponent<DaveTrack>();
                pool.Add(track);
                foreach(var model in new[]{brain.Settings.pawModel,brain.Settings.furModel})
                {
                    if(!model) continue;
                    var visual=Instantiate(model,obj.transform);
                    // The first three children are the shared static evidence pedestal and marker.
                    for(int i=0;i<Mathf.Min(3,visual.transform.childCount);i++)
                        visual.transform.GetChild(i).gameObject.SetActive(false);
                }
            }
            else track=pool[slot];
            for(int i=0;i<track.transform.childCount;i++)
                track.transform.GetChild(i).gameObject.SetActive(i==(fur ? 1 : 0));
            if(Physics.Raycast(point+Vector3.up*.4f,Vector3.down,out var hit,1f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                point=hit.point;
            track.Place(point+Vector3.up*(fur ? .11f : .035f),transform.rotation,brain.Settings.oldTrackSeconds,fur);
        }

        void OnGUI()
        {
            if(!brain || Signal.Length==0 || !Camera.main || !brain.Settings) return;
            var cam=Camera.main;
            var p=transform.position+Vector3.up*.65f;
            if(Vector3.Distance(cam.transform.position,p)>brain.Settings.signalDistance ||
                Physics.Linecast(cam.transform.position,p,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) return;
            WhereIsDave.UI.FieldUI.WorldTag(cam,p,30,Signal,WhereIsDave.UI.FieldUI.Paper);
        }

        void OnDestroy()
        {
            foreach(var item in pool) if(item) Destroy(item.gameObject);
        }
    }
}
