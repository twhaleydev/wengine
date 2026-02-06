namespace WEngine_SDL.Source.Models
{
    public class DebugStatistics
    {
        public int RealFps { get; set; }
        public double FrameTimeMs { get; set; }
        
        // Physics data
        public int ActorCount { get; set; }
        public int SolidCount { get; set; }
        public double Gravity { get; set; }
        
        // Character data
        public Point CharacterPosition { get; set; } = Point.Zero;
        public double CharacterVelocityX { get; set; }
        public double CharacterVelocityY { get; set; }
        public bool CharacterIsGrounded { get; set; }
        public bool CharacterFacingLeft { get; set; }
        public string CharacterAnimationState { get; set; } = "None";
    }
}
