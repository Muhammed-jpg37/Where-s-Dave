// AI-assisted: written with Claude (Opus 5.5): interface between input and movement. See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.Player
{
    /// <summary>
    /// What the player movement and camera need from input. The real source is
    /// <see cref="PlayerInputReader"/>; tests use a fake source.
    /// </summary>
    public interface IPlayerInputSource
    {
        /// <summary>Move stick / WASD, each axis in -1..1.</summary>
        Vector2 Move { get; }
        /// <summary>True while the run button is held.</summary>
        bool RunHeld { get; }
        /// <summary>True only in the frame the jump button went down.</summary>
        bool JumpPressed { get; }
        /// <summary>Look input. Pointer: pixels this frame. Gamepad: stick -1..1.</summary>
        Vector2 Look { get; }
        /// <summary>True when <see cref="Look"/> comes from a mouse/pointer delta.</summary>
        bool LookIsPointerDelta { get; }
    }
}
