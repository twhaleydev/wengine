using WEngine_SDL.Source.Models;
using System.Collections.Generic;

namespace WEngine_SDL.Source.Renderers
{
    /// <summary>
    /// Utility for rendering debug visualizations of collision polygons.
    /// Use this to visualize hitboxes during development.
    /// </summary>
    public static class PolygonDebugRenderer
    {
        /// <summary>
        /// Converts a polygon into a list of lines for rendering.
        /// Each line connects consecutive vertices, forming the outline of the polygon.
        /// </summary>
        public static List<Line> GetPolygonOutline(Polygon polygon)
        {
            return polygon.GetEdges();
        }

        /// <summary>
        /// Converts a polygon into a list of rectangles (one per vertex) for rendering vertex points.
        /// Useful for visualizing the exact vertex positions.
        /// </summary>
        public static List<Rect> GetVertexMarkers(Polygon polygon, int markerSize = 2)
        {
            var markers = new List<Rect>();
            foreach (var vertex in polygon.Vertices)
            {
                markers.Add(Rect.From(
                    Point.At(vertex.X - markerSize / 2, vertex.Y - markerSize / 2),
                    markerSize,
                    markerSize
                ));
            }
            return markers;
        }
    }
}
