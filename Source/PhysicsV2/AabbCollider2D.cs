using System.Numerics;

namespace WEngine_SDL.Source.PhysicsV2
{
    public class AabbCollider2D(Body2D body, Vector2 half) : BaseCollider2D
    {
        public override bool CollideWith(AabbCollider2D other, out Contact collision)
        {
            throw new NotImplementedException();
        }

        public override Aabb2D ComputeAabb()
        {
            var min = body.Position - half;
            var max = body.Position + half;
            return new Aabb2D(min, max);
        }
    }
}
