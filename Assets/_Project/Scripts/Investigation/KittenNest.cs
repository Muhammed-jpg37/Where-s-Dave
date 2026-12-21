// AI-assisted: written with Claude (Opus 5.5): inspecting the kittens. See Docs/prompt_log.md.
using UnityEngine;
using WhereIsDave.UI;

namespace WhereIsDave.Investigation
{
    /// <summary>Sir Aleric's secret (GDD 6): three kittens asleep in the greenhouse.</summary>
    public sealed class KittenNest : MonoBehaviour, IInteractable
    {
        [SerializeField] Transform[] kittens;
        [SerializeField, Min(0)] float breath = .035f, breathsPerSecond = .5f;
        public string Prompt => "Sleeping kittens";
        public Vector3 Point => transform.position + Vector3.up * .35f;
        public void Configure(Transform[] sleepers) => kittens = sleepers;

        public bool Inspect(Interactor player)
        {
            if (player.TryGetComponent<RecoveryLoop>(out var loop)) loop.Say(StoryLines.Current.kittens, 7f);
            return true;
        }

        void Update()
        {
            for (int i = 0; i < kittens.Length; i++)
                if (kittens[i]) kittens[i].localScale = new Vector3(1f, 1f + breath * Mathf.Sin((Time.time * breathsPerSecond + i * .3f) * Mathf.PI * 2f), 1f);
        }
    }
}
