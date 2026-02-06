using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Physics
{
    public interface IPhysicsActor
    {
        Guid PhysicsId { get; }
        Rect GetBoundingBox();
        Motion GetMotion();
        void UpdatePosition();
        void SetPosition(int x, int y);

        /// <summary>
        /// Gets the polygon collision shape for this actor.
        /// Returns null if the actor uses rect-based collision only.
        /// </summary>
        Polygon? GetCollisionPolygon() => null;
    }
}
