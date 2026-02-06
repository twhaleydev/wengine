using WEngine_SDL.Source.Exceptions;

namespace WEngine_SDL.Source.Renderers
{
    public class RenderException : SdlException
    {
        public RenderException() : base(prefix: "Render Failure") { }
    }
}
