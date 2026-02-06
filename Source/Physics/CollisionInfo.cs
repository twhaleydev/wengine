using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Physics
{
    /// <summary>
    /// Contains information about a collision between a physics actor and a collider.
    /// </summary>
    public class CollisionInfo
    {
        /// <summary>
        /// The physics actor involved in the collision.
        /// </summary>
        public IPhysicsActor Actor { get; }
        
        /// <summary>
        /// The collider that was hit.
        /// </summary>
        public ICollider Collider { get; }
        
        /// <summary>
        /// The minimum translation vector used to resolve the collision.
        /// Indicates the direction and magnitude the actor was moved to separate from the collider.
        /// </summary>
        public Point MinimumTranslationVector { get; }
        
        /// <summary>
        /// Whether this was a vertical collision (hitting ground or ceiling).
        /// </summary>
        public bool IsVerticalCollision { get; }
        
        /// <summary>
        /// Whether this was a horizontal collision (hitting a wall).
        /// </summary>
        public bool IsHorizontalCollision { get; }
        
        public CollisionInfo(IPhysicsActor actor, ICollider collider, Point mtv)
        {
            Actor = actor;
            Collider = collider;
            MinimumTranslationVector = mtv;
            IsVerticalCollision = Math.Abs(mtv.Y) > Math.Abs(mtv.X);
            IsHorizontalCollision = Math.Abs(mtv.X) > Math.Abs(mtv.Y);
        }
    }
}
