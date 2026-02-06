using System.Collections.Generic;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Physics;

namespace WEngine_SDL.Source.Overlays
{
    /// <summary>
    /// Debug overlay that visualizes polygon collision shapes.
    /// Renders the outline of collision polygons on screen for debugging.
    /// </summary>
    public class PolygonDebugOverlay
    {
        private readonly List<IPhysicsActor> _actors;
        private Color _lineColor;
        private bool _enabled;

        public PolygonDebugOverlay(Color? lineColor = null)
        {
            _actors = new List<IPhysicsActor>();
            _lineColor = lineColor ?? Color.Green; // Default to bright green
            _enabled = true;
        }

        /// <summary>
        /// Add an actor whose polygon collision shape should be visualized.
        /// </summary>
        public PolygonDebugOverlay AddActor(IPhysicsActor actor)
        {
            _actors.Add(actor);
            return this;
        }

        /// <summary>
        /// Set the color used to draw polygon outlines.
        /// </summary>
        public PolygonDebugOverlay SetColor(Color color)
        {
            _lineColor = color;
            return this;
        }

        /// <summary>
        /// Enable or disable the debug visualization.
        /// </summary>
        public PolygonDebugOverlay SetEnabled(bool enabled)
        {
            _enabled = enabled;
            return this;
        }

        /// <summary>
        /// Toggle the debug visualization on/off.
        /// </summary>
        public PolygonDebugOverlay Toggle()
        {
            _enabled = !_enabled;
            return this;
        }

        /// <summary>
        /// Render method that should be called with a renderer reference.
        /// This draws the lines directly using SDL.
        /// </summary>
        public void RenderLines(Renderers.Renderer renderer)
        {
            if (!_enabled)
                return;

            // Save current draw color
            var originalColor = renderer.GetDrawColor();
            
            // Set line color
            renderer.SetDrawColor(_lineColor);

            foreach (var actor in _actors)
            {
                var polygon = actor.GetCollisionPolygon();
                if (polygon == null || polygon.Vertices.Count == 0)
                    continue;

                // Draw each edge
                var edges = polygon.GetEdges();
                foreach (var edge in edges)
                {
                    renderer.Render(edge);
                }

                // Draw vertices as small squares
                foreach (var vertex in polygon.Vertices)
                {
                    renderer.Render(Rect.From(Point.At(vertex.X - 1, vertex.Y - 1), 2, 2));
                }
            }

            // Restore original draw color
            renderer.SetDrawColor(originalColor);
        }
    }
}
