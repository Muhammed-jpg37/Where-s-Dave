// AI-assisted: written with Claude (Opus 5.5): checks of the model's answers and tone labels. See Docs/prompt_log.md.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace WhereIsDave.Investigation
{
    /// <summary>
    /// Keeps free model speech from breaking the investigation. Small talk may be anything, but a
    /// sentence that places the cat somewhere is only allowed if C# approved that place and time.
    /// </summary>
    public static class SpeechGuard
    {
        static readonly string[] Cat = { "dave", "cinnamon", "cat", "kitty", "he", "he's", "him", "his", "red collar" };
        static readonly string[] Question = { "dave", "cinnamon", "cat", "kitty", "see", "seen", "saw", "spot", "spotted", "him", "he", "where", "kedi", "kediyi", "nerede", "nerde", "gördün" };
        static readonly string[][] Places =
        {
            new[] { "grocery", "store", "shop" },
            new[] { "wren's", "garden", "gardens", "flowers", "flowerbed" },
            new[] { "park", "bench" },
            new[] { "balcony" },
            new[] { "greenhouse", "glasshouse" },
            new[] { "street", "road", "alley", "hedge", "hedges", "fence", "tree", "trees", "roof", "bush", "bushes", "yard", "window", "door", "house" },
            new[] { "there", "nearby", "around here" }, // "he might be there" answers a yes / no question about a place
        };

        // Any other "near the compost pile": a word list alone can never name every place a model may invent.
        static readonly Regex Spot = new(@"\b(?:near|between|among|through|along|across|over|behind|under|beneath|beside|inside|next to|close to|around|by|in|at|on|to|from)\s+(?:the|a|an|my|your|his|her|our|their|some|\w+'s)\s+(?!morning|afternoon|evening|day|night|moment|way|end|past|world|time|neighbors?\b)[^,.!?]*");

        static string Clean(string text) => (text ?? "").Replace('\u2019', '\'').Replace('\u2018', '\'').ToLowerInvariant();

        /// <summary>Whole-word search, so "cat" is not found in "location".</summary>
        public static bool ContainsAny(string text, IEnumerable<string> words)
        {
            string clean = Clean(text);
            return words.Any(word => word.Trim().Length > 0
                && Regex.IsMatch(clean, @"(?<![\w'])" + Regex.Escape(word.Trim().ToLowerInvariant()) + @"(?![\w])"));
        }

        /// <summary>Does the player ask about Dave (then the witness memory answers), or just chat?</summary>
        public static bool AboutCat(string text) => string.IsNullOrWhiteSpace(text) || ContainsAny(text, Question);

        /// <summary>Tone by word lists, for when no model is running. Rude wins over friendly.</summary>
        public static Tone ToneByWords(string text, string friendly, string rude) =>
            ContainsAny(text, rude.Split(',')) ? Tone.Rude : ContainsAny(text, friendly.Split(',')) ? Tone.Friendly : Tone.Neutral;

        /// <summary>The model may only answer with one of three words; anything else counts as neutral.</summary>
        public static Tone ParseTone(string label) => Clean(label).Trim(' ', '.', '\n', '\r') switch
        {
            "friendly" => Tone.Friendly,
            "rude" => Tone.Rude,
            _ => Tone.Neutral,
        };

        /// <summary>The place groups a line talks about (a bit per group).</summary>
        static int PlacesIn(string text)
        {
            int found = 0;
            for (int i = 0; i < Places.Length; i++) if (ContainsAny(text, Places[i])) found |= 1 << i;
            return found;
        }

        /// <summary>
        /// Returns the usable part of a model reply (at most <paramref name="sentences"/> sentences), or null.
        /// approved = the sighting C# allows this witness to tell now; null when there is none.
        /// aboutCat = the player asked about the cat, so any unapproved place is dropped, whoever it seems to be about.
        /// </summary>
        public static string Filter(string reply, string approved, bool aboutCat, int sentences, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(reply)) return null;
            string text = Regex.Replace(reply, @"<think>.*?</think>|\*[^*]*\*|<[^>]*>|\p{Cs}", " ", RegexOptions.Singleline);
            text = Regex.Replace(text.Replace('\u2019', '\'').Replace('\u2018', '\'').Replace("\u2014", ", ").Replace("\"", ""), @"\s+", " ").Trim();
            int allowed = approved == null ? 0 : PlacesIn(approved);
            string times = approved ?? "";
            var kept = new List<string>();
            int length = 0;
            foreach (Match match in Regex.Matches(text, @"[^.!?]+[.!?]+"))
            {
                string sentence = match.Value.Trim();
                if ((aboutCat || ContainsAny(sentence, Cat)) && (PlacesIn(sentence) & ~allowed) != 0) continue;
                if ((aboutCat || ContainsAny(sentence, Cat)) && Spot.Matches(Clean(sentence)).Cast<Match>().Any(spot => (PlacesIn(spot.Value) & allowed) == 0)) continue;
                if (Regex.Matches(sentence, @"\d{1,2}[:.]\d{2}").Cast<Match>().Any(time => !times.Contains(time.Value))) continue;
                if (ContainsAny(sentence, new[] { "ai", "chatbot", "language model", "assistant", "system prompt" })) continue;
                if (length + sentence.Length > maxLength) break;
                kept.Add(sentence);
                length += sentence.Length + 1;
                if (kept.Count == sentences) break;
            }
            return kept.Count == 0 ? null : string.Join(" ", kept);
        }

        /// <summary>True when the reply really passes on the approved sighting (same place, and the time if it has one).</summary>
        public static bool Tells(string reply, string approved)
        {
            int places = PlacesIn(approved);
            var time = Regex.Match(approved, @"\d{2}:\d{2}");
            return (PlacesIn(reply) & places) == places && (!time.Success || reply.Contains(time.Value));
        }
    }
}
