using WEngine_SDL.Source.Resources;

namespace WEngine_SDL.Samples.Sandbox
{
    public class BackgroundTwoImage : ImageData
    {
        public override string Path => Sample.GetPath("Assets\\2 Locations\\Backgrounds\\2.png");
        public override int ImageWidth => 64;
        public override int ImageHeight => 64;
    }
}
