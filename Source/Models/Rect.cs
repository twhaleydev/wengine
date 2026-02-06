using SDL2;

namespace WEngine_SDL.Source.Models
{
    public class Rect
    {
        public Point Location { get; set; } = Point.Zero;
        public int Width { get; set; }
        public int Height { get; set; }

        /// <summary>
        /// Checks if this rectangle intersects with another rectangle using AABB collision.
        /// </summary>
        public bool Intersects(Rect other)
        {
            var rightEdgePastOtherLeft = this.Location.X + this.Width >= other.Location.X;
            var leftEdgePastOtherRight = this.Location.X <= other.Location.X + other.Width;
            var topEdgePastOtherBottom = this.Location.Y + this.Height >= other.Location.Y;
            var bottomEdgePastOtherTop = this.Location.Y <= other.Location.Y + other.Height;

            return rightEdgePastOtherLeft && leftEdgePastOtherRight && topEdgePastOtherBottom && bottomEdgePastOtherTop;
        }

        /// <summary>
        /// Checks if this rectangle collides with another from above (actor's bottom edge hits other's top edge).
        /// </summary>
        public bool IntersectsTop(Rect other)
        {
            var rightEdgePastOtherLeft = this.Location.X + this.Width >= other.Location.X;
            var leftEdgePastOtherRight = this.Location.X <= other.Location.X + other.Width;
            var bottomEdgeInOtherTop = this.Location.Y + this.Height >= other.Location.Y && 
                                       this.Location.Y + this.Height < other.Location.Y + (other.Height / 2);

            return rightEdgePastOtherLeft && leftEdgePastOtherRight && bottomEdgeInOtherTop;
        }

        /// <summary>
        /// Checks if this rectangle collides with another from below (actor's top edge hits other's bottom edge).
        /// </summary>
        public bool IntersectsBottom(Rect other)
        {
            var rightEdgePastOtherLeft = this.Location.X + this.Width >= other.Location.X;
            var leftEdgePastOtherRight = this.Location.X <= other.Location.X + other.Width;
            var topEdgeInOtherBottom = this.Location.Y + this.Height >= other.Location.Y + (other.Height / 2) && 
                                       this.Location.Y + this.Height <= other.Location.Y + other.Height;

            return rightEdgePastOtherLeft && leftEdgePastOtherRight && topEdgeInOtherBottom;
        }

        /// <summary>
        /// Checks if this rectangle collides with another from the left (actor's right edge hits other's left edge).
        /// </summary>
        public bool IntersectsLeft(Rect other)
        {
            var bottomEdgePastOtherTop = this.Location.Y + this.Height >= other.Location.Y;
            var topEdgePastOtherBottom = this.Location.Y <= other.Location.Y + other.Height;
            var rightEdgeInOtherLeft = this.Location.X + this.Width >= other.Location.X && 
                                       this.Location.X + this.Width < other.Location.X + (other.Width / 2);

            return bottomEdgePastOtherTop && topEdgePastOtherBottom && rightEdgeInOtherLeft;
        }

        /// <summary>
        /// Checks if this rectangle collides with another from the right (actor's left edge hits other's right edge).
        /// </summary>
        public bool IntersectsRight(Rect other)
        {
            var bottomEdgePastOtherTop = this.Location.Y + this.Height >= other.Location.Y;
            var topEdgePastOtherBottom = this.Location.Y <= other.Location.Y + other.Height;
            var leftEdgeInOtherRight = this.Location.X + this.Width >= other.Location.X + (other.Width / 2) && 
                                       this.Location.X + this.Width <= other.Location.X + other.Width;

            return bottomEdgePastOtherTop && topEdgePastOtherBottom && leftEdgeInOtherRight;
        }

        public Rect Scale(int scalar) => Rect.From(this.Location, scalar * this.Width, scalar * this.Height);

        public static Rect From(int x, int y, int width, int height) => From(Point.At(x, y), width, height);
        public static Rect From(Point location, int width, int height) => new Rect
        {
            Location = location,
            Width = width,
            Height = height,
        };

        internal static SDL.SDL_Rect ToSdl(Rect rect) => rect.ToSdl();
        internal static Rect FromSdl(SDL.SDL_Rect rect) => new Rect
        {
            Location = Point.At(rect.x, rect.y),
            Width = rect.w,
            Height = rect.h
        };

        internal SDL.SDL_Rect ToSdl()
        {
            SDL.SDL_Rect rect;
            rect.x = this.Location.X;
            rect.y = this.Location.Y;
            rect.w = this.Width;
            rect.h = this.Height;

            return rect;
        }
    }
}
