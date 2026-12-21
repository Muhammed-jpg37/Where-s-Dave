// AI-assisted: written with Claude (Opus 5.5): interface for choosing the next stop, and the first random version. See Docs/prompt_log.md.
using System.Collections.Generic;
using UnityEngine;

namespace WhereIsDave.AI
{
    /// <summary>What a stop selector knows when Dave decides where to go next.</summary>
    public struct StopChoiceContext
    {
        public IReadOnlyList<StopMarker> Stops;
        /// <summary>The stop Dave is at now (null at the start of the day).</summary>
        public StopMarker CurrentStop;
        public Vector3 DavePosition;
        public System.Random Random;
    }

    /// <summary>
    /// Picks Dave's next stop. Phase 3 uses <see cref="RandomStopSelector"/>; Phase 7 adds the
    /// Utility AI selector (needs × weights − distance + noise) behind the same interface.
    /// </summary>
    public interface IStopSelector
    {
        /// <summary>Returns the next stop, or null if there is none to choose.</summary>
        StopMarker Choose(in StopChoiceContext context);
    }

    /// <summary>Placeholder selector: any valid stop except the current one, uniformly at random.</summary>
    public class RandomStopSelector : IStopSelector
    {
        readonly List<StopMarker> _candidates = new List<StopMarker>();

        public StopMarker Choose(in StopChoiceContext context)
        {
            _candidates.Clear();
            if (context.Stops == null) return null;
            foreach (var stop in context.Stops)
                if (stop != null && stop.Definition != null && stop != context.CurrentStop)
                    _candidates.Add(stop);

            if (_candidates.Count == 0) return null;
            return _candidates[context.Random.Next(_candidates.Count)];
        }
    }
}
