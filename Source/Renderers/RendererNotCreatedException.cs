using WEngine_SDL.Source.Exceptions;

namespace WEngine_SDL.Source.Renderers
{
    public class RendererNotCreatedException : SdlException
    {
        public RendererNotCreatedException() : base(prefix: "Renderer") { }
    }
}
