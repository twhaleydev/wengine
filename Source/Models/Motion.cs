namespace WEngine_SDL.Source.Models
{
    /// <summary>
    /// Represents velocity and movement state for a physics actor.
    /// Tracks horizontal and vertical delta (velocity).
    /// </summary>
    public class Motion
    {
        public const int MaxVelocity = 50;

        /// <summary>
        /// Current horizontal velocity (pixels per frame).
        /// </summary>
        private double _deltax;

        /// <summary>
        /// Current vertical velocity (pixels per frame). Positive = falling, Negative = rising.
        /// </summary>
        private double _deltay;

        /// <summary>
        /// Gets or sets horizontal velocity (pixels per frame).
        /// </summary>
        public double DeltaX
        {
            get => _deltax;
            set => _deltax = value;
        }

        /// <summary>
        /// Gets or sets vertical velocity. Positive values indicate falling, negative indicate upward motion.
        /// </summary>
        public double DeltaY
        {
            get => _deltay;
            set => _deltay = value;
        }

        /// <summary>
        /// Indicates whether the actor is moving horizontally (has non-zero horizontal velocity).
        /// Used for animation state selection (e.g., Run vs Idle).
        /// </summary>
        public bool IsMovingHorizontally => _deltax != 0;

        /// <summary>
        /// Indicates whether the actor is moving vertically (DeltaY != 0).
        /// Used for animation state selection (e.g., Jump/Fall vs Run/Idle).
        /// </summary>
        public bool IsMovingVertically => _deltay != 0;

        /// <summary>
        /// Indicates whether the actor is moving in any direction.
        /// </summary>
        public bool IsMoving => IsMovingHorizontally || IsMovingVertically;

        public Motion Clone()
        {
            return new Motion
            {
                DeltaX = DeltaX,
                DeltaY = DeltaY,
            };
        }

        public void Sum(Motion other)
        {
            DeltaX += other.DeltaX;
            DeltaY += other.DeltaY;

            DeltaX = Math.Clamp(DeltaX, -1 * MaxVelocity, MaxVelocity);
            DeltaY = Math.Clamp(DeltaY, -1 * MaxVelocity, MaxVelocity);
        }
    }
}
