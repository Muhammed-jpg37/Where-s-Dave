// AI-assisted: written with Codex: settings asset of witnesses, talks and mood; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Investigation
{
    [CreateAssetMenu(menuName="Where's Dave/Witness settings")]
    public class WitnessSettings : ScriptableObject
    {
        [Min(1)] public float radius=10;
        [Range(1,180)] public float fieldOfView=120;
        [Min(1)] public int timeoutMs=12000;
        [Min(0)] public int budget=200;
        [Min(1)] public int outputTokens=90;
        public bool offline;
        [Header("What a neighbor says")]
        [Tooltip("Dave counts as being at a stop when he is this close to it (m); otherwise he was in the street.")]
        [Min(0)] public float atStopRange=6;
        [Tooltip("How often Isolde names a wrong stop.")]
        [Range(0,1)] public float gossipChance=.5f;
        [Tooltip("Free conversation: turns the model remembers, and the longest answer.")]
        [Min(1)] public int rememberedTurns=3, replySentences=3, replyLength=260;
        [Header("Mood")]
        [Tooltip("Different friendly messages until a neighbor trusts the player.")]
        [Min(1)] public int kindForTrust=2;
        [Tooltip("Seconds of the game day an insulted neighbor does not talk to the player.")]
        [Min(0)] public float upsetSeconds=45;
        [Tooltip("Tone of a message when no model is running. Comma separated; rude wins.")]
        [TextArea] public string friendlyWords="",rudeWords="";
        [Header("Notebook")]
        [Tooltip("Two sightings this close in time (s) at different places are shown side by side.")]
        [Min(0)] public float conflictSeconds=30;
        [Tooltip("A clue found this close to a stop is listed under it on the map (m).")]
        [Min(0)] public float clueStopRange=16;
    }
}
