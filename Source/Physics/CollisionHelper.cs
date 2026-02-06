using System;
using System.Collections.Generic;
using System.Linq;
using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Physics
{
    /// <summary>
    /// Utility class for polygon collision detection using the Separating Axis Theorem (SAT).
    /// </summary>
    public static class CollisionHelper
    {
        /// <summary>
        /// Checks if two polygons intersect using the Separating Axis Theorem.
        /// Returns true if the polygons collide.
        /// </summary>
        public static bool PolygonsIntersect(Polygon a, Polygon b)
        {
            // First, do a quick AABB check for early rejection
            if (!a.GetBoundingBox().Intersects(b.GetBoundingBox()))
                return false;

            // Get all axes to test (normals from both polygons)
            var axesToTest = new List<Point>();
            axesToTest.AddRange(a.GetNormals());
            axesToTest.AddRange(b.GetNormals());

            // Test each axis for separation
            foreach (var axis in axesToTest)
            {
                // Project both polygons onto the axis
                var projectionA = ProjectPolygon(a, axis);
                var projectionB = ProjectPolygon(b, axis);

                // Check if projections overlap
                if (!ProjectionsOverlap(projectionA, projectionB))
                {
                    // Found a separating axis - no collision
                    return false;
                }
            }

            // No separating axis found - polygons are colliding
            return true;
        }

        /// <summary>
        /// Checks if a polygon intersects with a rectangle.
        /// Treats the rectangle as a 4-vertex polygon.
        /// </summary>
        public static bool PolygonIntersectsRect(Polygon polygon, Rect rect)
        {
            var rectPolygon = Polygon.FromRect(rect);
            return PolygonsIntersect(polygon, rectPolygon);
        }

        /// <summary>
        /// Finds the Minimum Translation Vector (MTV) to resolve collision between two polygons.
        /// The MTV is the shortest vector to move polygon A to stop intersecting with polygon B.
        /// Returns null if polygons don't intersect.
        /// </summary>
        public static Point? GetMinimumTranslationVector(Polygon a, Polygon b)
        {
            // Quick AABB check
            if (!a.GetBoundingBox().Intersects(b.GetBoundingBox()))
                return null;

            double minOverlap = double.MaxValue;
            Point? mtvAxis = null;

            // Get all axes to test
            var axesToTest = new List<Point>();
            axesToTest.AddRange(a.GetNormals());
            axesToTest.AddRange(b.GetNormals());

            foreach (var axis in axesToTest)
            {
                // Project both polygons onto the axis
                var projectionA = ProjectPolygon(a, axis);
                var projectionB = ProjectPolygon(b, axis);

                // Check if projections overlap
                if (!ProjectionsOverlap(projectionA, projectionB))
                {
                    // No collision
                    return null;
                }

                // Calculate overlap amount on this axis
                double overlap = GetOverlapAmount(projectionA, projectionB);

                // Track the smallest overlap (this will be our MTV)
                if (overlap < minOverlap)
                {
                    minOverlap = overlap;
                    mtvAxis = axis;
                }
            }

            if (mtvAxis == null)
                return null;

            // Normalize the axis and scale by overlap
            double length = Math.Sqrt(mtvAxis.X * mtvAxis.X + mtvAxis.Y * mtvAxis.Y);
            if (length == 0)
                return Point.Zero;

            // Calculate normalized MTV
            double scale = minOverlap / length;
            int mtvX = (int)Math.Round(mtvAxis.X * scale);
            int mtvY = (int)Math.Round(mtvAxis.Y * scale);

            // Make sure MTV points from B to A (push A away from B)
            var centerA = GetPolygonCenter(a);
            var centerB = GetPolygonCenter(b);
            int directionX = centerA.X - centerB.X;
            int directionY = centerA.Y - centerB.Y;

            // If MTV points in opposite direction, flip it
            if (directionX * mtvX + directionY * mtvY < 0)
            {
                mtvX = -mtvX;
                mtvY = -mtvY;
            }

            // Return the minimum translation vector as integer pixel offset
            return Point.At(mtvX, mtvY);
        }

        /// <summary>
        /// Projects a polygon onto an axis and returns the min/max scalar values.
        /// </summary>
        private static (double min, double max) ProjectPolygon(Polygon polygon, Point axis)
        {
            // Normalize the axis for consistent projection
            double axisLength = Math.Sqrt(axis.X * axis.X + axis.Y * axis.Y);
            if (axisLength == 0)
                return (0, 0);

            double axisX = axis.X / axisLength;
            double axisY = axis.Y / axisLength;

            double min = double.MaxValue;
            double max = double.MinValue;

            // Project each vertex onto the axis
            foreach (var vertex in polygon.Vertices)
            {
                double projection = vertex.X * axisX + vertex.Y * axisY;
                if (projection < min) min = projection;
                if (projection > max) max = projection;
            }

            return (min, max);
        }

        /// <summary>
        /// Checks if two projection ranges overlap.
        /// </summary>
        private static bool ProjectionsOverlap((double min, double max) a, (double min, double max) b)
        {
            return !(a.max < b.min || b.max < a.min);
        }

        /// <summary>
        /// Calculates the amount of overlap between two projection ranges.
        /// </summary>
        private static double GetOverlapAmount((double min, double max) a, (double min, double max) b)
        {
            double overlapA = a.max - b.min;
            double overlapB = b.max - a.min;
            return Math.Min(overlapA, overlapB);
        }

        /// <summary>
        /// Calculates the center point of a polygon.
        /// </summary>
        private static Point GetPolygonCenter(Polygon polygon)
        {
            if (polygon.Vertices.Count == 0)
                return Point.Zero;

            int sumX = polygon.Vertices.Sum(v => v.X);
            int sumY = polygon.Vertices.Sum(v => v.Y);

            return Point.At(sumX / polygon.Vertices.Count, sumY / polygon.Vertices.Count);
        }

        /// <summary>
        /// Resolves a rect-based collision by finding the MTV.
        /// Returns the translation needed to separate the rectangles.
        /// </summary>
        public static Point? GetRectMTV(Rect actorBox, Rect solidRect)
        {
            // Calculate overlaps on each axis
            int overlapTop = (actorBox.Location.Y + actorBox.Height) - solidRect.Location.Y;
            int overlapBottom = (solidRect.Location.Y + solidRect.Height) - actorBox.Location.Y;
            int overlapLeft = (actorBox.Location.X + actorBox.Width) - solidRect.Location.X;
            int overlapRight = (solidRect.Location.X + solidRect.Width) - actorBox.Location.X;

            // Find smallest overlap (minimum translation distance)
            int minOverlap = Math.Min(overlapTop, Math.Min(overlapBottom, Math.Min(overlapLeft, overlapRight)));

            // Return MTV based on smallest overlap
            if (overlapTop == minOverlap && overlapTop <= overlapBottom)
                return Point.At(0, -overlapTop);
            else if (overlapBottom == minOverlap && overlapBottom < overlapTop)
                return Point.At(0, overlapBottom);
            else if (overlapLeft == minOverlap)
                return Point.At(-overlapLeft, 0);
            else
                return Point.At(overlapRight, 0);
        }
    }
}
