using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Physics
{
    /// <summary>
    /// Represents a rectangular collision primitive for physics simulation.
    /// Objects implementing this interface are treated as solid obstacles that block other physics actors.
    /// </summary>
    public interface ICollider
    {
        /// <summary>
        /// Gets the bounding rectangle for this collider in world space.
        /// </summary>
        Rect GetSolidRect();
    }

    /// <summary>
    /// Deprecated: Use ICollider instead.
    /// Maintained for backwards compatibility.
    /// </summary>
    [System.Obsolete("Use ICollider instead", false)]
    public interface ISolidRect : ICollider
    {
    }
}
