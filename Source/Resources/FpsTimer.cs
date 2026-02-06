using SDL2;

namespace WEngine_SDL.Source.Resources
{
    public class FpsTimer : Timer
    {
        private uint _lastTicks;
        private long _frames;

        public FpsTimer(int fps)
        {
            this.TargetFps = fps;
        }

        public int RealFps { get; set; }
        public double FrameTimeMs { get; set; }
        public int TargetFps { get; set; }
        public double FixedDeltaTime => this.TargetFps > 0 ? 1.0 / this.TargetFps : 0.0166;
        
        /// <summary>
        /// Delta time normalized to 60 FPS physics.
        /// Used to make physics frame-rate independent.
        /// </summary>
        public double PhysicsDeltaTime { get; set; } = 1.0 / 60.0;

        public override void Start()
        {
            base.Start();
            _lastTicks = this.GetTicks();
        }
         
        public void RunAtFps(Action action)
        {
            if (!this.IsStarted)
                this.Start();

            uint currentTicks = this.GetTicks();

            if (this.TargetFps <= 0)
            {
                // Unlimited FPS
                action?.Invoke();
                uint frameEnd = this.GetTicks();
                this.FrameTimeMs = frameEnd - currentTicks;
                this.CalculateRealFps();
                return;
            }

            double targetFrameTimeMs = 1000.0 / this.TargetFps;
            uint elapsedSinceLastFrame = currentTicks - _lastTicks;

            // Only run frame when enough time has passed
            if (elapsedSinceLastFrame >= targetFrameTimeMs)
            {
                // Calculate physics delta time scaled to 60 FPS reference
                // At 60 FPS (16.67ms), scale = 1.0
                // At 144 FPS (6.94ms), scale = ~0.416 (runs 2.4x more often but moves less per frame)
                double elapsedSeconds = elapsedSinceLastFrame / 1000.0;
                double referenceFrameTime = 1.0 / 60.0; // 60 FPS baseline
                this.PhysicsDeltaTime = elapsedSeconds / referenceFrameTime;
                
                action?.Invoke();
                uint frameEnd = this.GetTicks();
                this.FrameTimeMs = frameEnd - _lastTicks;
                _lastTicks = frameEnd;
                this.CalculateRealFps();
            }
        }

        private void CalculateRealFps()
        {
            this.RealFps = (int)Math.Round((double)++_frames / (this.GetTicks() / 1000), 2);

            if (this.DebugStatistics != null)
            {
                this.DebugStatistics.RealFps = this.RealFps;
                this.DebugStatistics.FrameTimeMs = this.FrameTimeMs;
            }
        }
    }
}
