using WEngine_SDL.Source.Resources;

namespace WEngine_SDL.Source.Animation
{
    /// <summary>
    /// Manages animation state transitions and sprite/render selection.
    /// Updates and orchestrates a state machine for character animation.
    /// </summary>
    /// <remarks>
    /// The AnimationStateMachine simplifies character animation by delegating state-specific logic
    /// to individual state objects. It handles:
    /// - State transitions based on state names
    /// - Calling OnEnter/OnExit during transitions
    /// - Forwarding Update() calls to the current state
    /// - Returning the active sprite for rendering
    /// 
    /// Usage:
    ///   var stateMachine = new AnimationStateMachine(
    ///       "Idle",
    ///       new Dictionary<string, IAnimationState> {
    ///           { "Idle", idleState },
    ///           { "Run", runState },
    ///           { "Jump", jumpState }
    ///       });
    ///   // Each frame:
    ///   stateMachine.Update();
    ///   var sprite = stateMachine.GetCurrentSprite();
    ///   renderer.Render(sprite);
    /// </remarks>
    public class AnimationStateMachine
    {
        /// <summary>
        /// Maps state names to state instances.
        /// </summary>
        private readonly Dictionary<string, IAnimationState> _states;

        /// <summary>
        /// The name of the currently active animation state.
        /// </summary>
        private string _currentStateName;

        /// <summary>
        /// The currently active animation state.
        /// </summary>
        private IAnimationState _currentState;

        /// <summary>
        /// Initializes the state machine with an initial state name and a dictionary of all possible states.
        /// </summary>
        /// <param name="initialStateName">The name of the starting animation state (typically "Idle").</param>
        /// <param name="states">Dictionary mapping state names to IAnimationState instances.</param>
        public AnimationStateMachine(string initialStateName, Dictionary<string, IAnimationState> states)
        {
            _states = states ?? throw new ArgumentNullException(nameof(states));
            _currentStateName = initialStateName;
            _currentState = states[initialStateName] ?? throw new KeyNotFoundException($"State '{initialStateName}' not found in states dictionary.");
            _currentState.OnEnter();
        }

        /// <summary>
        /// Updates animation state, checking for and executing transitions if needed.
        /// Should be called once per game frame.
        /// </summary>
        public void Update()
        {
            // Check if current state requests a transition
            var nextStateName = _currentState.EvaluateTransitions();

            if (nextStateName != null && nextStateName != _currentStateName)
            {
                // Transition to the new state
                _currentState.OnExit();
                _currentStateName = nextStateName;
                _currentState = _states[nextStateName] ?? throw new KeyNotFoundException($"State '{nextStateName}' not found in states dictionary.");
                _currentState.OnEnter();
            }

            // Update current state animation
            _currentState.Update();
        }

        /// <summary>
        /// Gets the sprite to render for the current animation state.
        /// </summary>
        /// <returns>The Sprite object from the current state.</returns>
        public Sprite GetCurrentSprite()
        {
            return _currentState.GetSprite();
        }

        /// <summary>
        /// Gets the name of the current animation state (for debugging).
        /// </summary>
        /// <returns>The name of the current state.</returns>
        public string GetCurrentStateName()
        {
            return _currentStateName;
        }
    }
}
