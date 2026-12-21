// AI-assisted: written with Codex: a clue in the world. See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.Core;

namespace WhereIsDave.Investigation
{
    public interface IInteractable
    {
        string Prompt { get; }
        Vector3 Point { get; }
        bool Inspect(Interactor player);
    }

    public sealed class ClueObject : MonoBehaviour, IInteractable
    {
        public ClueDefinition Definition { get; private set; }
        public string Place { get; private set; }
        public string Prompt => Definition.title;
        public Vector3 Point => transform.position;
        Vector3 home;
        string originalPlace;
        public void PlaceAt(Vector3 position, string place)
        {
            transform.position=position;
            Place=place;
        }
        public void ResetPlacement()
        {
            PlaceAt(home,originalPlace);
            gameObject.SetActive(true);
        }
        public void Initialize(ClueDefinition definition, string place)
        {
            Definition=definition;
            home=transform.position;
            originalPlace=place;
            Place=place;
            var col=gameObject.AddComponent<SphereCollider>();
            col.isTrigger=true;
            col.radius=.14f;
            var atmosphere = Resources.Load<AtmosphereSettings>("SO_Atmosphere");
            if (atmosphere) AtmosphereParticles.Create(transform, "Clue sparkle", atmosphere.clue, true);
        }
        public bool Inspect(Interactor player)
        {
            if (!player.Book.Record(Definition,player.Elapsed,Point,Place)) return false;
            gameObject.SetActive(false);
            return true;
        }
    }
}
