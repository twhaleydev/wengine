namespace WEngine_SDL.Source.Physics
{
    /// <summary>
    /// Interface for objects that want to receive collision notifications.
    /// </summary>
    public interface ICollisionListener
    {
        /// <summary>
        /// Called when a collision occurs during physics simulation.
        /// </summary>
        /// <param name="collision">Information about the collision.</param>
        void OnCollision(CollisionInfo collision);
    }
}
