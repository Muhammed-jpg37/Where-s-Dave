// AI-assisted: written with Codex: one paw print that can be inspected. See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.Investigation;

namespace WhereIsDave.AI
{
    public sealed class DaveTrack : MonoBehaviour, IInteractable
    {
        float born, lifetime;
        string kind;
        public Vector3 Point => transform.position;
        public bool Old => Time.time-born >= lifetime;
        public string Prompt => (Old ? "Old " : "Fresh ") + kind;

        public void Place(Vector3 point,Quaternion heading,float ageLimit,bool fur)
        {
            transform.SetPositionAndRotation(point,heading);
            kind=fur ? "orange fur" : "paw print";
            born=Time.time;
            lifetime=ageLimit;
            enabled=true;
            transform.localScale=Vector3.one;
            gameObject.SetActive(true);
        }

        void Update()
        {
            if (!Old) return;
            transform.localScale=Vector3.one*.65f;
            enabled=false;
        }

        public bool Inspect(Interactor actor)
        {
            if (!gameObject.activeSelf) return false;
            actor.Book.RecordTrack(Prompt,Point,actor.Elapsed);
            if (!Old && actor.TryGetComponent<RecoveryLoop>(out var loop)) loop.RecordFreshTrack();
            gameObject.SetActive(false);
            return true;
        }
    }
}
