// AI-assisted: written with Claude (Opus 5.5): data type for personas and written lines. See Docs/prompt_log.md.
using System;
using UnityEngine;

namespace WhereIsDave.Investigation
{
    /// <summary>
    /// Who each neighbor is, for free conversation: a persona for the local model and written
    /// lines for when no model is running. All text is data, so the writer can edit it in the Inspector.
    /// </summary>
    [CreateAssetMenu(menuName = "Where's Dave/Talk profiles")]
    public sealed class TalkProfiles : ScriptableObject
    {
        [Serializable]
        public sealed class Topic
        {
            [Tooltip("Comma separated words. The topic answers when the player's text contains one of them.")]
            public string words;
            [TextArea] public string line;
        }

        [Serializable]
        public sealed class ClueReply
        {
            [Tooltip("Clue number (SO clue id, e.g. 03).")]
            public string clueId;
            [Tooltip("Stop id this habit belongs to (e.g. grocery). It goes into the notebook. Empty: nothing to note.")]
            public string stopId;
            [TextArea] public string line;
        }

        [Serializable]
        public sealed class Profile
        {
            public Neighbor who;
            [TextArea(2, 6)] public string persona;
            public Topic[] topics;
            [Tooltip("Said in turn when no topic fits.")]
            [TextArea] public string[] otherwise;
            [Tooltip("Clues that concern this neighbor: showing one makes them tell a habit of Dave's.")]
            public ClueReply[] clues = Array.Empty<ClueReply>();
            [Tooltip("Said when the clue does not concern them.")]
            [TextArea] public string otherClue;
            [Header("Mood")]
            [Tooltip("Said while the player's rude words still hurt, and when the player makes up for them.")]
            [TextArea] public string upset, forgiven;
            [Tooltip("What a neighbor who trusts the player tells about Dave, and the stop it belongs to.")]
            public string trustStopId;
            [TextArea] public string trust;
        }

        [TextArea(3, 8)] public string setting;
        [TextArea(3, 10)] public string rules;
        public Profile[] profiles = Array.Empty<Profile>();

        public Profile Get(Neighbor who)
        {
            foreach (var profile in profiles) if (profile.who == who) return profile;
            return null;
        }

        /// <summary>What this neighbor says about a clue that concerns them, or null.</summary>
        public ClueReply Reply(Neighbor who, string clueId)
        {
            var profile = Get(who);
            if (profile?.clues == null) return null;
            foreach (var reply in profile.clues) if (reply.clueId == clueId) return reply;
            return null;
        }

        /// <summary>A written small-talk answer (used offline or when a model reply is rejected).</summary>
        public string SmallTalk(Neighbor who, string text, int turn)
        {
            var profile = Get(who);
            if (profile == null) return "Hm. Ask me about Dave.";
            foreach (var topic in profile.topics)
                if (SpeechGuard.ContainsAny(text, topic.words.Split(','))) return topic.line;
            return profile.otherwise.Length == 0 ? "Hm. Ask me about Dave." : profile.otherwise[Mathf.Abs(turn) % profile.otherwise.Length];
        }
    }
}
