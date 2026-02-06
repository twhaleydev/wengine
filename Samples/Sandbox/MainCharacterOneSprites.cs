using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Resources;

namespace WEngine_SDL.Samples.Sandbox
{
    public class MainCharacterOneRunSprite : Sprite
    {
        public MainCharacterOneRunSprite() : base(initialQuadrant: Rect.From(Point.At(32, 1), 32, 32))
        {
        }

        public override string Path => Sample.GetPath("Assets\\1 Main Characters\\1\\Run.png");
        public override int ImageWidth => 384;
        public override int ImageHeight => 31;
        public override int DesiredScalar => 2;
        public override Color? ColorKey => Color.Black;
    }

    public class MainCharacterOneIdleSprite : Sprite
    {
        public MainCharacterOneIdleSprite() : base(Rect.From(Point.At(0, 1), 32, 32)) { }

        public override string Path => Sample.GetPath("Assets\\1 Main Characters\\1\\Idle.png");
        public override int ImageWidth => 352;
        public override int ImageHeight => 31;
        public override int DesiredScalar => 2;
        public override Color? ColorKey => Color.Black;
    }

    public class MainCharacterOneJumpSprite : Sprite
    {
        public MainCharacterOneJumpSprite() : base(Rect.From(Point.At(0, 1), 32, 32)) { }

        public override string Path => Sample.GetPath("Assets\\1 Main Characters\\1\\Jump.png");
        public override int ImageWidth => 32;
        public override int ImageHeight => 31;
        public override int DesiredScalar => 2;
        public override Color? ColorKey => Color.Black;
    }
}
