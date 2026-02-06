using WEngine_SDL.Source.Exceptions;

namespace WEngine_SDL.Source.Windows
{
    public class WindowNotCreatedException : SdlException
    {
        public WindowNotCreatedException() : base(prefix: "Window") { }
    }
}
