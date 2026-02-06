namespace WEngine_SDL.Source.Renderers
{
    /// <summary>
    /// Provides animation frame advancement for entities with animated sprites.
    /// </summary>
    /// <remarks>
    /// Implement this interface for any entity that should have its sprite animation updated each frame.
    /// Animation typically involves advancing sprite sheet frames in a film-strip pattern.
    /// The animation state (which sprite is active) is determined by the implementing class.
    /// </remarks>
    public interface IAnimatable
    {
        /// <summary>
        /// Advances the current sprite's animation by one frame.
        /// </summary>
        /// <remarks>
        /// This method should be called once per game frame during the update loop.
        /// Frame advancement is typically controlled by an FpsTimer to animate at a specific rate.
        /// Implementers may vary animation speed per state using different FpsTimer configurations.
        /// </remarks>
        void Animate();
    }
}
