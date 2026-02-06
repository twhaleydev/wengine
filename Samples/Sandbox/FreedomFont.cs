using WEngine_SDL.Source.Fonts;

namespace WEngine_SDL.Samples.Sandbox
{
    public class FreedomFont : Font
    {
        public FreedomFont(int fontSize) : base(fontSize)
        {
        }

        public override string Path => Sample.GetPath("Assets\\Fonts\\Anonymous_Pro.ttf");
    }
}
