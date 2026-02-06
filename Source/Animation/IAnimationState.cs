using WEngine_SDL.Source.Resources;

namespace WEngine_SDL.Source.Animation
{
    /// <summary>
    /// Represents a single animation state (Idle, Run, Jump, etc.).
    /// Encapsulates sprite selection, frame timing, and transition logic.
    /// </summary>
    /// <remarks>
    /// Animation states are the building blocks of character animation systems.
    /// Each state owns its sprite and update logic, keeping state-specific code isolated.
    /// States expose transitions by returning state names, which the state machine uses to look up
    /// the actual state object. This eliminates circular dependency issues.
    /// 
    /// Example: IdleState returns "Run" as a transition target when Motion.IsMovingHorizontally.
    /// </remarks>
    public interface IAnimationState
    {
        /// <summary>
        /// Gets the name/identifier for this state (e.g., "Idle", "Run", "Jump").
        /// Used by the state machine to identify and manage this state.
        /// </summary>
        string StateName { get; }

        /// <summary>
        /// Gets the sprite to render for this state.
        /// </summary>
        Sprite GetSprite();

        /// <summary>
        /// Advances animation by one frame if applicable.
        /// Called every game frame to update animation progress.
        /// </summary>
        void Update();

        /// <summary>
        /// Evaluates transition conditions and returns the name of the next state if a transition should occur.
        /// </summary>
        /// <returns>The name of the next state if a transition should occur, null if state should remain.</returns>
        string? EvaluateTransitions();

        /// <summary>
        /// Called when entering this state from another state.
        /// Useful for initialization or state-specific setup.
        /// </summary>
        void OnEnter();

        /// <summary>
        /// Called when leaving this state for another state.
        /// Useful for cleanup or deinitialization.
        /// </summary>
        void OnExit();
    }
}
