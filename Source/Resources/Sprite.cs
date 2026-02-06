using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Resources
{
    /// <summary>
    /// Base class for sprite animations using a film-strip layout (horizontally arranged frames).
    /// </summary>
    /// <remarks>
    /// Assumes sprite sheets are organized as horizontal film strips where each frame has:
    /// - Width: Quadrant.Width (e.g., 32 pixels)
    /// - Height: Quadrant.Height (e.g., sprite height)
    /// - All frames arranged left-to-right across ImageWidth
    /// 
    /// Example: 11-frame sprite sheet at 352x31 pixels contains 11 frames of 32x31 pixels each.
    /// Animation advances by moving Quadrant.Location.X right by Quadrant.Width each call,
    /// wrapping around when reaching ImageWidth.
    /// </remarks>
    public abstract class Sprite : ImageData
    {
        /// <summary>
        /// Initializes a new sprite with default quadrant (top-left corner).
        /// </summary>
        protected Sprite() : base() { }

        /// <summary>
        /// Initializes a new sprite with a specific starting quadrant.
        /// </summary>
        /// <param name="initialQuadrant">The initial source rectangle for the first frame.</param>
        protected Sprite(Rect initialQuadrant) : base(initialQuadrant)
        {
        }

        /// <summary>
        /// Advances animation to the next frame by moving Quadrant.Location.X right.
        /// Wraps to the start when reaching the end of the sprite sheet.
        /// </summary>
        /// <remarks>
        /// Frame position wraps using modulo: (currentX + frameWidth) % imageWidth
        /// This creates a seamless loop for repeating animations.
        /// </remarks>
        public void AnimateNext()
        {
            this.Quadrant.Location.X = (this.Quadrant.Location.X + this.Quadrant.Width) % this.ImageWidth;
        }

        /// <summary>
        /// Advances animation to the previous frame by moving Quadrant.Location.X left.
        /// Wraps to the end when going before the start of the sprite sheet.
        /// </summary>
        /// <remarks>
        /// Frame position wraps using modulo with offset: (currentX + imageWidth - frameWidth) % imageWidth
        /// Useful for reversing animations or implementing playback in reverse.
        /// </remarks>
        public void AnimatePrevious()
        {
            this.Quadrant.Location.X = (this.Quadrant.Location.X + this.ImageWidth - this.Quadrant.Width) % this.ImageWidth;
        }
    }
}
