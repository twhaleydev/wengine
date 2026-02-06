using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Physics
{
    /// <summary>
    /// Represents a polygon-based collision primitive for physics simulation.
    /// Objects implementing this interface provide a custom polygon shape for more accurate collision detection.
    /// </summary>
    public interface IPolygonCollider
    {
        /// <summary>
        /// Gets the polygon collision shape for this collider in world space.
        /// </summary>
        Polygon GetCollisionPolygon();
    }
}
