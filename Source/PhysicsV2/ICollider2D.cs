namespace WEngine_SDL.Source.PhysicsV2
{
    public interface ICollider2D
    {
        Aabb2D ComputeAabb();
        bool TryDetectCollision(ICollider2D other, out Contact collision);
    }
}
