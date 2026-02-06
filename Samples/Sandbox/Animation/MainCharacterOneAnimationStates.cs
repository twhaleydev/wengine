using WEngine_SDL.Source.Animation;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Resources;

namespace WEngine_SDL.Samples.Sandbox.Animation
{
    /// <summary>
    /// Idle animation state for MainCharacterOne.
    /// Transitions to Run when horizontal movement is detected, or to Jump when vertical movement starts.
    /// </summary>
    public class MainCharacterOneIdleState : AnimationStateBase
    {
        private readonly MainCharacterOneIdleSprite _sprite;
        private readonly Motion _motion;

        public MainCharacterOneIdleState(Motion motion)
        {
            _motion = motion;
            _sprite = new MainCharacterOneIdleSprite();
        }

        public override string StateName => "Idle";
        public override Sprite GetSprite() => _sprite;
        

        public override void Update()
        {
            // Idle state doesn't advance animation, but sprite could animate if desired
        }

        public override string? EvaluateTransitions()
        {
            if (_motion.IsMovingVertically)
                return "Jump";

            if (Math.Abs(_motion.DeltaX) >= 0.5)
                return "Run";

            return null; // Stay in Idle
        }
    }

    /// <summary>
    /// Run animation state for MainCharacterOne.
    /// Transitions to Idle when horizontal movement stops, or to Jump when vertical movement starts.
    /// Animation speed scales with character movement speed for more natural appearance.
    /// </summary>
    public class MainCharacterOneRunState : AnimationStateBase
    {
        private readonly MainCharacterOneRunSprite _sprite;
        private readonly Motion _motion;
        private readonly FpsTimer _animationTimer;
        private const int BaseAnimationFps = 10; // Base animation speed at default movement speed
        private const int BaseMovementSpeed = 3;  // Default movement speed

        public MainCharacterOneRunState(Motion motion)
        {
            _motion = motion;
            _sprite = new MainCharacterOneRunSprite();
            _animationTimer = new FpsTimer(BaseAnimationFps);
        }

        public override string StateName => "Run";
        public override Sprite GetSprite() => _sprite;
        
        public override void Update()
        {
            // Scale animation speed based on ACTUAL velocity (DeltaX), not MovementSpeed property
            // This makes the animation slow down naturally as friction reduces velocity
            double currentVelocity = Math.Abs(_motion.DeltaX);
            double velocityRatio = currentVelocity / BaseMovementSpeed;
            
            int scaledAnimationFps = (int)Math.Round(BaseAnimationFps * velocityRatio);
            scaledAnimationFps = Math.Clamp(scaledAnimationFps, 1, 60); // Ensure minimum 1 FPS
            _animationTimer.TargetFps = scaledAnimationFps;
            
            // Advance animation frame at scaled FPS
            _animationTimer.RunAtFps(() => _sprite.AnimateNext());
        }

        public override string? EvaluateTransitions()
        {
            if (_motion.IsMovingVertically)
                return "Jump";

            // Transition to Idle when velocity is very low (nearly stopped)
            if (Math.Abs(_motion.DeltaX) < 0.5)
                return "Idle";

            return null; // Stay in Run
        }
    }

    /// <summary>
    /// Jump/Fall animation state for MainCharacterOne.
    /// Transitions to Run when horizontal movement is detected and vertical movement stops.
    /// Transitions to Idle when vertical movement stops and no horizontal movement.
    /// </summary>
    public class MainCharacterOneJumpState : AnimationStateBase
    {
        private readonly MainCharacterOneJumpSprite _sprite;
        private readonly Motion _motion;
        private readonly FpsTimer _animationTimer;

        public MainCharacterOneJumpState(Motion motion)
        {
            _motion = motion;
            _sprite = new MainCharacterOneJumpSprite();
            _animationTimer = new FpsTimer(10); // Animate at 10 FPS
        }

        public override string StateName => "Jump";
        public override Sprite GetSprite() => _sprite;
        
        public override void Update()
        {
            // Advance animation frame at 10 FPS
            _animationTimer.RunAtFps(() => _sprite.AnimateNext());
        }

        public override string? EvaluateTransitions()
        {
            // When landing (DeltaY == 0), transition based on horizontal movement
            if (!_motion.IsMovingVertically)
            {
                if (_motion.IsMovingHorizontally)
                    return "Run";
                else
                    return "Idle";
            }

            return null; // Stay in Jump
        }
    }
}
