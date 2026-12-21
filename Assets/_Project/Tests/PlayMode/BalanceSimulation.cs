// AI-assisted: written with Claude (Opus 5.5): a bot that plays whole days for balance numbers. See Docs/prompt_log.md.
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using WhereIsDave.AI;
using WhereIsDave.Core;
using WhereIsDave.Investigation;
using WhereIsDave.Player;

namespace WhereIsDave.Tests
{
    /// <summary>
    /// A bot that plays whole days in the real park scene, for balance numbers (not a pass / fail test).
    /// Reads Temp/Sim/config.txt, one batch per line: name,policy,runs,bowlHunger[,first seed]
    ///   policy "oracle" always knows where Dave is (upper limit: can this day be won at all?),
    ///   policy "honest" only reacts to Dave when he is in sight within 25 m, otherwise tours the stops.
    /// Writes one CSV row per day to Temp/Sim/results.csv. Run it by name; it never runs with the suite.
    /// </summary>
    public sealed class BalanceSimulation
    {
        const float Step = 0.05f;

        sealed class BotInput : IPlayerInputSource
        {
            public Vector2 Move { get; set; }
            public bool RunHeld { get; set; }
            public bool JumpPressed => false;
            public Vector2 Look => Vector2.zero;
            public bool LookIsPointerDelta => false;
        }

        [UnityTest, Explicit, Timeout(3600000)]
        public IEnumerator PlayDays()
        {
            Directory.CreateDirectory("Temp/Sim");
            const string output = "Temp/Sim/results.csv";
            File.WriteAllText(output, "batch,policy,bowlHunger,seed,won,time,firstSeen,bowls,notHungry,spookedBowl,tooFar,hides,escapes,maxHunger,hungryShare,visibleShare,clues,statements,stuck,stops,hints,followLost,slipped,searchVisible\n");
            File.WriteAllText("Temp/Sim/samples.csv", "batch,seed,time,state,visible,gap,px,pz,dx,dz,found\n");
            int oldVsync = QualitySettings.vSyncCount;
            var senses = Resources.Load<DaveSensesSettings>("SO_DaveSenses");
            float oldHunger = senses.bowlHunger;
            QualitySettings.vSyncCount = 0;
            Time.captureDeltaTime = Step;
            try
            {
                foreach (string line in File.ReadAllLines("Temp/Sim/config.txt"))
                {
                    var part = line.Split(',');
                    if (part.Length < 4) continue;
                    int seed = part.Length > 4 ? int.Parse(part[4]) : 1000;
                    senses.bowlHunger = float.Parse(part[3], CultureInfo.InvariantCulture);
                    for (int i = 0; i < int.Parse(part[2]); i++)
                        yield return Day(part[0], part[1], senses.bowlHunger, seed + i, output);
                }
            }
            finally
            {
                senses.bowlHunger = oldHunger;
                Time.captureDeltaTime = 0f;
                QualitySettings.vSyncCount = oldVsync;
                Time.timeScale = 1f;
            }
        }

        static IEnumerator Day(string batch, string policy, float bowlHunger, int seed, string output)
        {
            Random.InitState(seed);
            yield return SceneManager.LoadSceneAsync(ParkLayout.SceneName);
            yield return null;
            var game = GameManager.Current;
            var cat = Object.FindAnyObjectByType<DaveBrain>();
            var actor = Object.FindAnyObjectByType<Interactor>();
            var loop = actor.GetComponent<RecoveryLoop>();
            var talk = actor.GetComponent<WitnessTalk>();
            talk.SetOffline(true);
            var player = actor.GetComponent<PlayerController>();
            var director = cat.GetComponent<DaveDirector>();
            var hints = actor.GetComponent<KaelenHints>();
            foreach (var camera in Object.FindObjectsByType<Camera>()) camera.enabled = false;
            var north = new GameObject("Bot north").transform;
            var bot = new BotInput();
            player.Configure(player.Settings, bot, north);
            var settings = Object.Instantiate(cat.Settings);
            settings.randomSeed = seed;
            cat.Configure(settings);

            int hides = 0, followLost = 0, stops = 0;
            cat.StateChanged += (before, next) =>
            {
                if (next == DaveState.Hide) hides++;
                if (next == DaveState.Activity) stops++;
                if (before == DaveState.Follow && next == DaveState.Decide) followLost++;
            };

            var filter = new NavMeshQueryFilter { agentTypeID = cat.Agent.agentTypeID, areaMask = NavMesh.AllAreas & ~(1 << NavMesh.GetAreaFromName("CatPath")) };
            var witnesses = Object.FindObjectsByType<NpcWitness>();
            var tour = new List<Vector3> { ParkLayout.Clues[0] };
            // Nearest-first tour from the start: the four witnesses and the five stops.
            var open = witnesses.Select(w => w.transform.position + w.transform.forward * 1.4f).Concat(StopMarker.Active.Select(s => s.Position)).ToList();
            while (open.Count > 0)
            {
                var next = open.OrderBy(p => (p - tour[^1]).sqrMagnitude).First();
                tour.Add(next);
                open.Remove(next);
            }

            int leg = 0, bowls = 0, notHungry = 0, spooked = 0, tooFar = 0, stuck = 0, seenTicks = 0, ticks = 0, hungry = 0;
            float firstSeen = -1, maxHunger = 0, nextPath = 0, nextTalk = 0, stillSince = 0, sidestepUntil = 0, retryBowl = 0, lastSeen = -99;
            StopMarker guessed = null;
            var path = new NavMeshPath();
            var goalPath = new List<Vector3>();
            Vector3 anchor = player.transform.position, side = Vector3.zero, lastKnown = Vector3.zero;

            int searchTicks = 0, searchSeen = 0;
            var samples = new List<string>();
            string F(float value) => value.ToString("0.###", CultureInfo.InvariantCulture);
            while (game.State == GameState.Playing)
            {
                Vector3 me = player.transform.position, dave = cat.transform.position;
                float gap = Vector3.Distance(me, dave), now = Time.time;
                bool clear = !cat.InShortcut && loop.Senses.Clear(me + Vector3.up * 1.5f, dave + Vector3.up * .3f);
                bool sees = clear && gap <= 25f;
                ticks++;
                if (clear && gap <= 40f) seenTicks++;
                bool searching = cat.State != DaveState.Follow && cat.State != DaveState.GoToBowl;
                if (searching) { searchTicks++; if (clear && gap <= 40f) searchSeen++; }
                if (ticks % 10 == 0) samples.Add(string.Join(",", batch, seed, F(actor.Elapsed), cat.State, clear && gap <= 40f ? 1 : 0, F(gap), F(me.x), F(me.z), F(dave.x), F(dave.z), firstSeen < 0 ? 0 : 1));
                float hunger = cat.Utility.Needs.hunger;
                maxHunger = Mathf.Max(maxHunger, hunger);
                if (hunger >= bowlHunger) hungry++;
                if (sees) { if (firstSeen < 0) firstSeen = actor.Elapsed; lastSeen = now; lastKnown = dave; }
                bool knows = policy == "oracle" || now - lastSeen < 6f;
                if (policy == "oracle") lastKnown = dave;

                Vector3 goal; float stopAt = .6f; bool run = false;
                if (cat.State == DaveState.Follow)
                {
                    goal = gap > 5f ? me : ParkLayout.Home;
                    stopAt = 1f;
                }
                else if (cat.AtBowl)
                {
                    goal = dave; stopAt = 1.5f;
                    if (loop.CanInvite) loop.Invite();
                }
                else if (knows)
                {
                    goal = lastKnown;
                    stopAt = 4.5f;
                    run = gap > 13f;
                    if (gap <= 5.5f && clear && !loop.HasBowl && now >= retryBowl && cat.State != DaveState.Hide && (loop.DaveHungry || policy == "naive") && loop.PlaceBowl())
                    {
                        bowls++;
                        retryBowl = now + 1f;
                        if (loop.Notice.Contains("hungry")) notHungry++;
                        else if (loop.Notice.Contains("spooked")) spooked++;
                        else if (loop.Notice.Contains("far")) tooFar++;
                    }
                }
                else
                {
                    goal = tour[leg % tour.Count];
                    run = true;
                    if (Flat(goal - me).magnitude < 1.2f) leg++;
                }

                if (policy == "honest" && cat.State == DaveState.Activity && sees && cat.CurrentStop && loop.CanGuess(cat.CurrentStop) && guessed != cat.CurrentStop)
                {
                    guessed = cat.CurrentStop;
                    loop.Guess(guessed, actor.Book, actor.Elapsed);
                }

                if (now >= nextTalk && cat.State != DaveState.Follow && !cat.AtBowl)
                {
                    nextTalk = now + 1f;
                    if (policy == "honest") actor.TryInspect();
                    talk.Close();
                }

                if (now >= nextPath)
                {
                    nextPath = now + .5f;
                    goalPath.Clear();
                    if (NavMesh.SamplePosition(me, out var a, 2f, filter) && NavMesh.SamplePosition(goal, out var b, 3f, filter)
                        && NavMesh.CalculatePath(a.position, b.position, filter, path)) goalPath.AddRange(path.corners.Skip(1));
                    if (goalPath.Count == 0) goalPath.Add(goal);
                }
                while (goalPath.Count > 1 && Flat(goalPath[0] - me).magnitude < .5f) goalPath.RemoveAt(0);
                bool wants = Flat(goal - me).magnitude > stopAt;
                Vector3 way = goalPath.Count > 0 ? Flat(goalPath[0] - me).normalized : Vector3.zero;
                if (now < sidestepUntil) way = side;
                bot.Move = wants ? new Vector2(way.x, way.z) : Vector2.zero;
                bot.RunHeld = run && gap > 12f;

                if (!wants || (me - anchor).sqrMagnitude > .25f) { anchor = me; stillSince = now; }
                else if (now - stillSince > 2f)
                {
                    stuck++;
                    stillSince = now;
                    side = Quaternion.Euler(0, Random.value < .5f ? 80 : -80, 0) * way;
                    sidestepUntil = now + .8f;
                    if (stuck % 6 == 0) leg++;
                }
                yield return null;
            }

            File.AppendAllLines("Temp/Sim/samples.csv", samples);
            File.AppendAllText(output, string.Join(",", batch, policy, F(bowlHunger), seed, game.State == GameState.Won ? 1 : 0, F(actor.Elapsed), F(firstSeen),
                bowls, notHungry, spooked, tooFar, hides, director.Traversals, F(maxHunger), F(hungry / (float)ticks), F(seenTicks / (float)ticks),
                actor.Book.Clues.Count, actor.Book.Statements.Count, stuck, stops, hints ? hints.Count : 0, followLost, director.SlippedAway, F(searchSeen / (float)Mathf.Max(1, searchTicks))) + "\n");
            Time.timeScale = 1f;
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0, v.z);
    }
}
