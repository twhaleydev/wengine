using System.Numerics;

namespace WEngine_SDL.Source.PhysicsV2
{
    public readonly struct Aabb2D(Vector2 min, Vector2 max)
    {
        public readonly Vector2 Min = min;
        public readonly Vector2 Max = max;

        public bool Overlaps(Aabb2D other)
        {
            return Min.X <= other.Max.X && Max.X >= other.Min.X && Min.Y <= other.Max.Y && Max.Y >= other.Min.Y;
        }
    }
}
