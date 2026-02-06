using System.Numerics;

namespace WEngine_SDL.Source.PhysicsV2
{
    public sealed class Body2D
    {
        public const float DEFAULT_MASS = 1;
        public const float DEFAULT_RESTITUTION = 0;
        public const float DEFAULT_FRICTION = 20;

        public BodyType Type { get; set; }

        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public Vector2 Force { get; set; }

        public float Mass { get; set; } = DEFAULT_MASS;
        public float InvMass => Type == BodyType.Dynamic && Mass > 0 ? (1 / Mass) : 0;

        public float Restitution { get; set; } = DEFAULT_RESTITUTION;
        public float Friction { get; set; } = DEFAULT_FRICTION;

        public bool IsGrounded { get; set; }
    }
}
