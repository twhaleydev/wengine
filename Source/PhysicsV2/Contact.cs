using System.Numerics;

namespace WEngine_SDL.Source.PhysicsV2
{
    public readonly struct Contact(Body2D a, Body2D b, Vector2 normal, float penetration)
    {
        public readonly Body2D A = a;
        public readonly Body2D B = b;
        public readonly Vector2 Normal = normal;
        public readonly float Penetration = penetration;
    }
}
