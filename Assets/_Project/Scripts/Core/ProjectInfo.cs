// AI-assisted: written with Claude (Opus 5.5): scene and input names as constants. See Docs/prompt_log.md.
namespace WhereIsDave.Core
{
    /// <summary>
    /// Project-wide constants that are names, not tunable gameplay values
    /// (tunable values live in ScriptableObjects). Scene and input names are
    /// kept here so code and tests never repeat string literals.
    /// </summary>
    public static class ProjectInfo
    {
        public const string GameTitle = "Where's Dave?";

        public const string SceneMainMenu = "MainMenu";
        public const string SceneNeighborhood = "Neighborhood";
        public const string SceneTestRange = "TestRange";

        // Input action names inside IA_Player (map "Player").
        public const string ActionMapPlayer = "Player";
        public const string ActionMove = "Move";
        public const string ActionLook = "Look";
        public const string ActionRun = "Run";
        public const string ActionJump = "Jump";
        public const string ActionInteract = "Interact";
        public const string ActionNotebook = "Notebook";
        public const string ActionBowl = "Bowl";
        public const string ActionPause = "Pause";

        public static readonly string[] PlayerActions =
        {
            ActionMove, ActionLook, ActionRun, ActionJump, ActionInteract, ActionNotebook, ActionBowl, ActionPause
        };
    }
}
