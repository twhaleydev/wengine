using WEngine_SDL.Source.Resources;

namespace WEngine_SDL.Source.Animation
{
    /// <summary>
    /// Abstract base class for animation states providing common functionality.
    /// Reduces boilerplate by providing default implementations for lifecycle methods.
    /// </summary>
    /// <remarks>
    /// Subclasses must implement:
    /// - StateName: Return the unique identifier for this state
    /// - GetSprite(): Return the sprite for this state
    /// - EvaluateTransitions(): Check conditions and return the name of the next state if applicable
    /// - Update(): Advance animation frame if needed
    /// 
    /// OnEnter() and OnExit() have empty default implementations that can be overridden.
    /// </remarks>
    public abstract class AnimationStateBase : IAnimationState
    {
        /// <summary>
        /// Gets the unique name/identifier for this state (e.g., "Idle", "Run", "Jump").
        /// Must be implemented by subclasses.
        /// </summary>
        public abstract string StateName { get; }

        /// <summary>
        /// Gets the sprite to render for this state.
        /// Must be implemented by subclasses.
        /// </summary>
        public abstract Sprite GetSprite();

        /// <summary>
        /// Advances animation by one frame if applicable.
        /// Must be implemented by subclasses.
        /// </summary>
        public abstract void Update();

        /// <summary>
        /// Evaluates transition conditions and returns the name of the next state if a transition should occur.
        /// Must be implemented by subclasses.
        /// </summary>
        /// <returns>The name of the next state if transition should occur, null otherwise.</returns>
        public abstract string? EvaluateTransitions();

        /// <summary>
        /// Called when entering this state. Override in subclasses if initialization is needed.
        /// Default implementation does nothing.
        /// </summary>
        public virtual void OnEnter() { }

        /// <summary>
        /// Called when leaving this state. Override in subclasses if cleanup is needed.
        /// Default implementation does nothing.
        /// </summary>
        public virtual void OnExit() { }
    }
}
