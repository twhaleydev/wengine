namespace WEngine_SDL.Source.PhysicsV2
{
    public interface IBroadphase2D
    {
        IEnumerable<(ICollider2D A, ICollider2D B)> Pass(IEnumerable<ICollider2D> colliders);
    }
}
