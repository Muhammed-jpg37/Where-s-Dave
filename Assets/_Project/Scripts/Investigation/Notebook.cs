// AI-assisted: written with Codex: the notebook data: clues, statements, guesses; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WhereIsDave.Investigation
{
    public sealed class Notebook
    {
        public readonly struct Entry
        {
            public readonly ClueDefinition clue;
            public readonly float seconds;
            public readonly Vector3 position;
            public readonly string place;
            public Entry(ClueDefinition c, float time, Vector3 point, string location)
            {
                clue=c; seconds=time; position=point; place=location;
            }
        }
        readonly List<Entry> entries = new();
        readonly HashSet<string> ids = new();
        readonly List<(string witness,string stop,string text,float time,int day,float seen)> statements = new();
        readonly List<(string stop,float time,bool correct)> guesses = new();
        public IReadOnlyList<Entry> Clues => entries;
        /// <summary>time: when it was told. seen: when the neighbor saw Dave, or -1 if they did not say.</summary>
        public IReadOnlyList<(string witness,string stop,string text,float time,int day,float seen)> Statements => statements;
        public IReadOnlyList<(string stop,float time,bool correct)> Guesses => guesses;
        readonly SortedSet<string> profiles=new(StringComparer.Ordinal);
        public IReadOnlyCollection<string> Profiles => profiles;
        public int Day {get;private set;}=1;
        public int EvidenceToday {get;private set;}
        /// <summary>New clues and statements today (tracks do not count): each one earns a bowl.</summary>
        public int FindsToday {get;private set;}
        public event Action Changed;

        public Notebook ForNextDay()
        {
            var next=new Notebook {Day=Day+1};
            next.entries.AddRange(entries);
            next.ids.UnionWith(ids);
            next.statements.AddRange(statements);
            next.profiles.UnionWith(profiles);
            return next;
        }

        public void Meet(string witness)
        {
            if(profiles.Add(witness))Changed?.Invoke();
        }
        public bool Has(ClueDefinition clue) => ids.Contains(clue.id);
        public bool Record(ClueDefinition clue,float time,Vector3 position,string place)
        {
            if (!clue || string.IsNullOrEmpty(clue.id) || !ids.Add(clue.id)) return false;
            EvidenceToday++;
            FindsToday++;
            entries.Add(new Entry(clue,time,position,place));
            Changed?.Invoke();
            return true;
        }
        readonly HashSet<string> observations=new();
        public void AddWitness(string id,string name,string place,string text,float time,float seen=-1)
        {
            if(observations.Add(id)) AddStatement(name,place,text,time,seen);
        }
        public void AddStatement(string witness,string stop,string text,float time,float seen=-1)
        {
            EvidenceToday++;
            FindsToday++;
            profiles.Add(witness);
            statements.Add((witness,stop,text,time,Day,seen));
            Changed?.Invoke();
        }
        /// <summary>
        /// Pairs of statements (indexes, newest first) that name different places at about the same time.
        /// The notebook only shows them side by side; it never says which one is true.
        /// </summary>
        public List<(int first,int second)> Conflicts(float seconds)
        {
            var pairs=new List<(int,int)>();
            for(int b=statements.Count-1;b>0;b--)
                for(int a=b-1;a>=0;a--)
                {
                    var one=statements[a];
                    var two=statements[b];
                    if(one.day!=two.day || one.seen<0 || two.seen<0 || one.stop==two.stop) continue;
                    if(one.stop==WitnessMemory.Street || two.stop==WitnessMemory.Street) continue;
                    if(Mathf.Abs(one.seen-two.seen)<=seconds) pairs.Add((a,b));
                }
            return pairs;
        }
        public void AddGuess(string stop,float time,bool correct)
        {
            guesses.Add((stop,time,correct));
            Changed?.Invoke();
        }
        public (string text, Vector3 point, float time)? LastTrack { get; private set; }
        public void RecordTrack(string text,Vector3 point,float time)
        {
            EvidenceToday++;
            LastTrack=(text,point,time);
            Changed?.Invoke();
        }
        public void Clear()
        {
            LastTrack=null; EvidenceToday=FindsToday=0; profiles.Clear(); observations.Clear(); ids.Clear(); entries.Clear(); statements.Clear(); guesses.Clear();
            Changed?.Invoke();
        }
    }
}
