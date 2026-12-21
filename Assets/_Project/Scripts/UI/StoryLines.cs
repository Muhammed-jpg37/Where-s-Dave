// AI-assisted: written with Claude (Opus 5.5): data type for story, tips and credits text. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.UI
{
    /// <summary>All story and tutorial text outside the dialogues. Asset: Resources/SO_Story.</summary>
    [CreateAssetMenu(menuName = "Where's Dave/Story lines")]
    public sealed class StoryLines : ScriptableObject
    {
        [TextArea] public string[] intro =
        {
            "Oh, thank goodness, you must be the new neighbor! I'm Kaelen. My cat Dave is missing again.",
            "He is orange, a little chubby and wears a red collar. He always comes home in the evening. But lately he comes home later every day... and he is never hungry.",
            "Please find him before sunset, dear, my heart can't take it. Ask the neighbors about him. They go a little quiet when I say his name.",
        };
        [TextArea(6, 10)] public string howTo =
            "1.  Look for clues and ask the neighbors.   E\n2.  Compare your notes and guess where he is.   Tab\n3.  Walk up to Dave. He hides from runners.   WASD\n4.  When his sign says HUNGRY, put down a bowl.   F\n5.  Call him at the bowl and walk him home.   E";
        [TextArea] public string[] tips =
        {
            "Walk with WASD and look around with the mouse. Shift runs, but Dave hears running.",
            "A photo lies at Kaelen's door. Walk up to a clue and press E. New clues earn a food bowl.",
            "Talk to a neighbor with E. Kind words earn a secret about Dave, rude ones upset them.",
            "At a stop, open the map with Tab and press 'Dave is here'. If you are right, he stays longer.",
            "When the sign over Dave says HUNGRY, walk up slowly and press F to put down a bowl.",
            "Let him reach the bowl. Then come close and press E to call him.",
            "He follows you now. Walk to Kaelen's door, don't run.",
        };
        [TextArea(5, 10)] public string won =
            "Kaelen hugs Dave so tightly that his bell rings. \"So that's why he always came home full...\"\n\nOne by one the neighbors come out: Bram with fish scraps, Wren with a drawing of Cinnamon, Isolde with a milk saucer. Sir Aleric carries a basket. Inside sleep three kittens, as orange as their father.\n\nKaelen laughs and forgives them all. From today on, Dave is everybody's cat.";
        [TextArea] public string sunset = "Dave came home by himself, long after dark and very full. This morning he slipped out again. Your clues and notes are still here.";
        [TextArea] public string guesses = "The neighbors have heard enough guesses for one day. Dave came home at night and is out again. Your clues and notes are still here.";
        [TextArea] public string kittens = "Three kittens, fast asleep. Orange, like Dave... So this is Sir Aleric's surprise.";

        [Tooltip("Credits page of the title menu. <b> marks a heading.")]
        [TextArea(10, 40)] public string credits = "";

        static StoryLines current;
        public static StoryLines Current => current ? current : current = Resources.Load<StoryLines>("SO_Story") ?? CreateInstance<StoryLines>();
    }
}
