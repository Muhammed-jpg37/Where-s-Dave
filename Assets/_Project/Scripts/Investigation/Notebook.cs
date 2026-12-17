// AI-assisted: Codex. See Docs/prompt_log.md.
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
        readonly List<(string witness,string stop,string text,float time)> statements = new();
        readonly List<(string stop,float time,bool correct)> guesses = new();
        public IReadOnlyList<Entry> Clues => entries;
        public IReadOnlyList<(string witness,string stop,string text,float time)> Statements => statements;
        public IReadOnlyList<(string stop,float time,bool correct)> Guesses => guesses;
        public event Action Changed;
        public bool Has(ClueDefinition clue) => ids.Contains(clue.id);
        public bool Record(ClueDefinition clue,float time,Vector3 position,string place)
        {
            if (!clue || string.IsNullOrEmpty(clue.id) || !ids.Add(clue.id)) return false;
            entries.Add(new Entry(clue,time,position,place));
            Changed?.Invoke();
            return true;
        }
        readonly HashSet<string> observations=new();
        public void AddWitness(string id,string name,string place,string text,float time)
        {
            if(observations.Add(id)) AddStatement(name,place,text,time);
        }
        public void AddStatement(string witness,string stop,string text,float time)
        {
            statements.Add((witness,stop,text,time));
            Changed?.Invoke();
        }
        public void AddGuess(string stop,float time,bool correct)
        {
            guesses.Add((stop,time,correct));
            Changed?.Invoke();
        }
        public (string text, Vector3 point, float time)? LastTrack { get; private set; }
        public void RecordTrack(string text,Vector3 point,float time)
        {
            LastTrack=(text,point,time);
            Changed?.Invoke();
        }
        public void Clear()
        {
            LastTrack=null; observations.Clear(); ids.Clear(); entries.Clear(); statements.Clear(); guesses.Clear();
            Changed?.Invoke();
        }
    }
}
