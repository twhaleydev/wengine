using SDL2;

namespace WEngine_SDL.Source.Models
{
    public class Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public static Point At(int x, int y) => new Point
        {
            X = x,
            Y = y,
        };
        public static Point Zero => At(0, 0);

        internal static Point FromSdl(SDL.SDL_Point point) => At(point.x, point.y);
        internal SDL.SDL_Point ToSdl()
        {
            SDL.SDL_Point point;
            point.x = this.X;
            point.y = this.Y;

            return point;
        }

        public bool Intersects(Rect rect)
        {
            return this.X >= rect.Location.X && this.X <= (rect.Location.X + rect.Width) && this.Y >= rect.Location.Y && this.Y <= (rect.Location.Y + rect.Height);
        }
    }
}
