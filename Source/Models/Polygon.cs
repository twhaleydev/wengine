using System.Collections.Generic;
using System.Linq;

namespace WEngine_SDL.Source.Models
{
    /// <summary>
    /// Represents a polygon collision shape defined by a list of vertices.
    /// Vertices should be ordered clockwise or counter-clockwise for proper collision detection.
    /// </summary>
    public class Polygon
    {
        /// <summary>
        /// The vertices that define this polygon, in order (clockwise or counter-clockwise).
        /// </summary>
        public List<Point> Vertices { get; set; }

        /// <summary>
        /// Creates a new polygon from a list of vertices.
        /// </summary>
        public Polygon(List<Point> vertices)
        {
            Vertices = vertices ?? new List<Point>();
        }

        /// <summary>
        /// Creates a new polygon from an array of vertices.
        /// </summary>
        public static Polygon FromVertices(params Point[] vertices)
        {
            return new Polygon(vertices.ToList());
        }

        /// <summary>
        /// Creates a rectangular polygon from a Rect.
        /// Useful for backwards compatibility with rect-based collisions.
        /// </summary>
        public static Polygon FromRect(Rect rect)
        {
            return new Polygon(new List<Point>
            {
                Point.At(rect.Location.X, rect.Location.Y),                           // Top-left
                Point.At(rect.Location.X + rect.Width, rect.Location.Y),              // Top-right
                Point.At(rect.Location.X + rect.Width, rect.Location.Y + rect.Height), // Bottom-right
                Point.At(rect.Location.X, rect.Location.Y + rect.Height)               // Bottom-left
            });
        }

        /// <summary>
        /// Gets the axis-aligned bounding box (AABB) that encompasses this polygon.
        /// Useful for broad-phase collision detection.
        /// </summary>
        public Rect GetBoundingBox()
        {
            if (Vertices == null || Vertices.Count == 0)
                return Rect.From(Point.Zero, 0, 0);

            int minX = Vertices.Min(v => v.X);
            int minY = Vertices.Min(v => v.Y);
            int maxX = Vertices.Max(v => v.X);
            int maxY = Vertices.Max(v => v.Y);

            return Rect.From(Point.At(minX, minY), maxX - minX, maxY - minY);
        }

        /// <summary>
        /// Translates (moves) all vertices by the specified offset.
        /// Returns a new polygon, leaving the original unchanged.
        /// </summary>
        public Polygon Translate(int deltaX, int deltaY)
        {
            var translatedVertices = Vertices.Select(v => Point.At(v.X + deltaX, v.Y + deltaY)).ToList();
            return new Polygon(translatedVertices);
        }

        /// <summary>
        /// Scales all vertices by the specified factor.
        /// Returns a new polygon, leaving the original unchanged.
        /// </summary>
        public Polygon Scale(int scale)
        {
            var scaledVertices = Vertices.Select(v => Point.At(v.X * scale, v.Y * scale)).ToList();
            return new Polygon(scaledVertices);
        }

        /// <summary>
        /// Flips the polygon horizontally around the given width.
        /// Each vertex X becomes (width - X).
        /// Returns a new polygon, leaving the original unchanged.
        /// </summary>
        public Polygon FlipHorizontal(int width)
        {
            var flippedVertices = Vertices.Select(v => Point.At(width - v.X, v.Y)).ToList();
            return new Polygon(flippedVertices);
        }

        /// <summary>
        /// Gets the edges of this polygon as a list of lines.
        /// Each edge connects consecutive vertices (last vertex connects back to first).
        /// </summary>
        public List<Line> GetEdges()
        {
            var edges = new List<Line>();
            for (int i = 0; i < Vertices.Count; i++)
            {
                var start = Vertices[i];
                var end = Vertices[(i + 1) % Vertices.Count]; // Wrap around to first vertex
                edges.Add(Line.From(start, end));
            }
            return edges;
        }

        /// <summary>
        /// Gets the perpendicular axes (normals) for SAT collision detection.
        /// Returns one normal per edge.
        /// </summary>
        public List<Point> GetNormals()
        {
            var normals = new List<Point>();
            var edges = GetEdges();

            foreach (var edge in edges)
            {
                // Get perpendicular vector (rotate 90 degrees)
                int dx = edge.End.X - edge.Start.X;
                int dy = edge.End.Y - edge.Start.Y;
                
                // Perpendicular: (-dy, dx)
                normals.Add(Point.At(-dy, dx));
            }

            return normals;
        }

        /// <summary>
        /// Creates a copy of this polygon.
        /// </summary>
        public Polygon Clone()
        {
            return new Polygon(Vertices.Select(v => Point.At(v.X, v.Y)).ToList());
        }
    }
}
