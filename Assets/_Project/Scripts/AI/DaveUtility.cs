// AI-assisted: written with Codex: Utility AI scores for the five stops; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using System.Collections.Generic;
using UnityEngine;

namespace WhereIsDave.AI
{
    public sealed class DaveUtility : IStopSelector
    {
        readonly DaveSettings settings;
        readonly NeedWeights growth;
        readonly List<StopMarker> candidates = new();
        public readonly Dictionary<StopMarker,float> Scores = new();
        public NeedWeights Needs { get; private set; }
        public float GreenhouseBonus {get;set;}
        public bool UsedFallback { get; private set; }
        public DaveAdaptation Adaptation { get; set; }

        public DaveUtility(DaveSettings config, System.Random random)
        {
            settings=config;
            float Draw(Vector2 range) => Mathf.Lerp(range.x,range.y,(float)random.NextDouble());
            NeedWeights Four(Vector2 hunger,Vector2 r) => new(Draw(hunger),Draw(r),Draw(r),Draw(r));
            Needs=Four(settings.initialHunger,settings.initialNeeds);
            growth=Four(settings.hungerGrowthPerSecond,settings.growthPerSecond);
        }

        public void Tick(float dt, DaveActivity? activity)
        {
            float Step(float value,float rate,bool match) =>
                Mathf.Clamp01(value+dt*(match ? -settings.reliefPerSecond : rate));
            Needs=new NeedWeights(
                Step(Needs.hunger,growth.hunger,activity==DaveActivity.Eat),
                Step(Needs.sleep,growth.sleep,activity==DaveActivity.Sleep),
                Step(Needs.curiosity,growth.curiosity,activity==DaveActivity.Play),
                Step(Needs.sociability,growth.sociability,activity==DaveActivity.Play));
        }

        public float Score(NeedWeights weights,float distance,float noise) =>
            Needs.Dot(weights)-settings.distancePenalty*distance+settings.noiseMax*noise;

        public StopMarker Choose(in StopChoiceContext context)
        {
            Scores.Clear();
            candidates.Clear();
            foreach(var stop in context.Stops)
                if(stop && stop.Definition && stop!=context.CurrentStop) candidates.Add(stop);
            if (Adaptation != null && candidates.Count > 1)
                candidates.RemoveAll(stop => Adaptation.Avoids(stop, Time.time));
            // Map numbers make seeded decisions independent of component registration order.
            candidates.Sort((a,b)=>a.Definition.mapNumber.CompareTo(b.Definition.mapNumber));
            float best=float.NegativeInfinity;
            StopMarker winner=null;
            foreach(var stop in candidates)
            {
                float score=Score(stop.Definition.needWeights,Vector3.Distance(context.DavePosition,stop.Position),
                    (float)context.Random.NextDouble());
                if(stop.Definition.mapNumber==5)score+=GreenhouseBonus;
                Scores[stop]=score;
                if(score>best) { best=score; winner=stop; }
            }
            UsedFallback=winner && best<settings.minimumScore;
            return UsedFallback ? candidates[context.Random.Next(candidates.Count)] : winner;
        }
    }
}
