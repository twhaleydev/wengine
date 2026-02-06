namespace WEngine_SDL.Source.Models
{
    public class Line
    {
        public Point Start { get; set; } = Point.Zero;
        public Point End { get; set; } = Point.Zero;

        public static Line From(int startx, int starty, int endx, int endy) => From(Point.At(startx, starty), Point.At(endx, endy));
        public static Line From(Point start, Point end) => new Line
        {
            Start = start,
            End = end,
        };
    }
}
