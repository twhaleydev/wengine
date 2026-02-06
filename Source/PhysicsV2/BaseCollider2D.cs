namespace WEngine_SDL.Source.PhysicsV2
{
    public abstract class BaseCollider2D : ICollider2D
    {
        public abstract Aabb2D ComputeAabb();
        public abstract bool CollideWith(AabbCollider2D other, out Contact collision);

        public bool TryDetectCollision(ICollider2D other, out Contact collision)
        {
            return other switch
            {
                AabbCollider2D a => CollideWith(a, out collision),
                _ => Fail(out collision)
            };
        }

        private static bool Fail(out Contact c)
        {
            c = default;
            return false;
        }
    }
}
