using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Resources;

namespace WEngine_SDL.Source.Physics
{
    public class PhysicsEnvironment
    {
        private readonly List<IPhysicsActor> _actors;
        private readonly List<ICollider> _solids;
        private readonly List<ICollisionListener> _collisionListeners;
        private const double MaxVelocity = 50.0; // Prevent tunneling
        private FpsTimer? _timer;
        private bool _enableDebugLogging = false;
        private int _frameCounter = 0;

        public PhysicsEnvironment()
        {
            _actors = new List<IPhysicsActor>();
            _solids = new List<ICollider>();
            _collisionListeners = new List<ICollisionListener>();
        }

        public double Gravity { get; set; } = 0.6;
        
        /// <summary>
        /// Friction coefficient applied to horizontal motion when grounded.
        /// 0.0 = no friction (slide forever), 1.0 = instant stop.
        /// Default is 0.08 for gradual, realistic deceleration.
        /// </summary>
        public double Friction { get; set; } = 0.08;

        public int ActorCount => _actors.Count;
        public int SolidCount => _solids.Count;
        
        /// <summary>
        /// Enable debug logging to console (useful for diagnosing oscillation issues)
        /// </summary>
        public void EnableDebugLogging(bool enable = true)
        {
            _enableDebugLogging = enable;
        }

        /// <summary>
        /// Set the FPS timer to enable frame-rate independent physics.
        /// </summary>
        public void SetFpsTimer(FpsTimer timer)
        {
            _timer = timer;
        }

        private double GetPhysicsScale()
        {
            // Scale physics by delta time to make it frame-rate independent
            // When no timer is set, use 1.0 to match the intended behavior (60 FPS equivalent)
            return _timer?.PhysicsDeltaTime ?? 1.0;
        }

        public void Simulate()
        {
            _frameCounter++;

            foreach (var actor in _actors)
            {
                var motion = actor.GetMotion();

                // 1) Integrate forces into velocity (gravity first)
                motion.Sum(ApplyGravity());

                // 2) Move actor according to current velocity
                actor.UpdatePosition();

                // 3) Resolve collisions at the new position
                var bounds = actor.GetCollisionPolygon() ?? throw new InvalidOperationException("Could not fetch collision polygon");
                var collisionUpdate = ResolveCollisionForActor(motion, bounds);

                // Apply positional correction if needed
                if (collisionUpdate.PositionUpdate.X != 0 || collisionUpdate.PositionUpdate.Y != 0)
                {
                    var pos = actor.GetBoundingBox().Location;
                    actor.SetPosition(pos.X + collisionUpdate.PositionUpdate.X, pos.Y + collisionUpdate.PositionUpdate.Y);
                }

                /*if (collisionUpdate.PositionUpdate.X != 0)
                {
                    motion.DeltaX = 0;
                }
                if (collisionUpdate.PositionUpdate.Y != 0)
                {
                    motion.DeltaY = 0;
                }*/

                // Apply motion correction (e.g. zeroing velocity on collision)
                motion.Sum(collisionUpdate.MotionUpdate);

                // 4) Apply friction *after* collision resolution.
                // At this point, if we hit the ground this frame, vertical velocity will have been zeroed
                // by collisionUpdate, so ApplyFriction will see motion.IsMovingVertically == false and act.
                motion.Sum(ApplyFriction(motion));
            }
        }

        public PhysicsEnvironment AddFixture(IPhysicsActor fixture)
        {
            _actors.Add(fixture);
            return this;
        }
        
        public PhysicsEnvironment AddSolid(ICollider floor)
        {
            _solids.Add(floor);
            return this;
        }
        
        /// <summary>
        /// Register a listener to receive collision notifications.
        /// </summary>
        public PhysicsEnvironment AddCollisionListener(ICollisionListener listener)
        {
            if (!_collisionListeners.Contains(listener))
                _collisionListeners.Add(listener);
            return this;
        }
        
        /// <summary>
        /// Unregister a collision listener.
        /// </summary>
        public PhysicsEnvironment RemoveCollisionListener(ICollisionListener listener)
        {
            _collisionListeners.Remove(listener);
            return this;
        }

        /*private Motion ResolveColliisionWithStepsForActor(Motion actorMotion, Polygon bounds)
        {
            var motionUpdate = new Motion();
            // Scale motion by physics delta to make it frame-rate independent
            double physicsScale = GetPhysicsScale();
            int deltaX = (int)Math.Round(actorMotion.DeltaX * physicsScale);
            int deltaY = (int)Math.Round(actorMotion.DeltaY * physicsScale);
            
            // Apply motion in smaller steps to prevent tunneling
            const int steps = 4;
            int stepX = deltaX / steps;
            int stepY = deltaY / steps;
            int remainderX = deltaX % steps;
            int remainderY = deltaY % steps;
            
            for (int i = 0; i < steps; i++)
            {
                int currentStepX = stepX + (i == steps - 1 ? remainderX : 0);
                int currentStepY = stepY + (i == steps - 1 ? remainderY : 0);
                item.UpdatePosition(currentStepX, currentStepY);
                
                // Resolve collision after each sub-step
                motionUpdate = this.ResolveCollisionForActor(item);

                if (motionUpdate.IsMoving)
                    break;
            }
            return motionUpdate;
        }*/

        /// <summary>
        /// Resolves collisions for a single actor by pushing it out of solids.
        /// Called after each motion sub-step to prevent tunneling.
        /// Supports both polygon and rectangle-based collision.
        /// </summary>
        private PhysicsUpdate ResolveCollisionForActor(Motion actorMotion, Polygon bounds)
        {
            var update = new PhysicsUpdate() { MotionUpdate = new Motion(), PositionUpdate = new Point() };
            var motionUpdate = update.MotionUpdate;
            var positionUpdate = update.PositionUpdate;
            var actorBox = bounds.GetBoundingBox();

            // Find the first solid that collides with this actor
            ICollider? collidingSolid = null;
            Polygon? collidingPolygon = null;

            foreach (var solid in _solids)
            {
                var solidRect = solid.GetSolidRect();
                
                // BROAD PHASE: Quick AABB check first to skip obviously non-colliding objects
                if (!actorBox.Intersects(solidRect))
                    continue;

                // NARROW PHASE: Passed broad phase, now do detailed collision check
                bool hasCollision = false;
                
                // Get solid's collision polygon (or rect-based polygon if no custom shape)
                if (solid is IPhysicsActor solidActor)
                    collidingPolygon = solidActor.GetCollisionPolygon();
                else
                    collidingPolygon = Polygon.FromRect(solidRect);
                
                // Always use polygon collision now that all actors provide polygons
                if (collidingPolygon != null)
                    hasCollision = CollisionHelper.PolygonsIntersect(bounds, collidingPolygon);

                if (hasCollision)
                {
                    collidingSolid = solid;
                    break;
                }
            }

            // Resolve collision if one was found
            if (collidingSolid != null)
            {
                // Always use polygon-based collision resolution now that all actors provide polygons
                Point? mtv = CollisionHelper.GetMinimumTranslationVector(bounds, collidingPolygon);

                if (mtv != null && (Math.Abs(mtv.X) > 0 || Math.Abs(mtv.Y) > 0))
                {
                    positionUpdate.X = mtv.X;
                    positionUpdate.Y = mtv.Y;

                    // Stop motion in the direction of collision by zeroing velocity
                    if (Math.Abs(mtv.Y) > Math.Abs(mtv.X) && Math.Abs(mtv.Y) > 0)
                    {
                        // Vertical collision - zero out vertical velocity
                        motionUpdate.DeltaY = -actorMotion.DeltaY;
                    }
                    else if (Math.Abs(mtv.X) > 0)
                    {
                        // Horizontal collision - zero out horizontal velocity
                        motionUpdate.DeltaX = -actorMotion.DeltaX;
                    }
                }
            }
            return update;
        }

        private Motion ApplyFriction(Motion motion)
        {
            var motionUpdate = new Motion();

            if (Friction <= 0.0) return motionUpdate;
            if (motion.IsMovingVertically) return motionUpdate;
            
            var physicsScale = GetPhysicsScale();
            var frictionThisFrame = Friction * physicsScale;

            motionUpdate.DeltaX = (motion.DeltaX * (1.0 - frictionThisFrame)) - motion.DeltaX;

            return motionUpdate;
        }

        private Motion ApplyGravity()
        {
            var motionUpdate = new Motion();
            var physicsScale = GetPhysicsScale();

            // Always apply gravity. Gravity always acts.
            motionUpdate.DeltaY = (Gravity * physicsScale);

            return motionUpdate;
        }
    }
}
