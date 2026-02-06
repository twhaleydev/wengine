using WEngine_SDL.Source.Exceptions;

namespace WEngine_SDL.Source.Surfaces
{
    public class SurfaceLoadException : SdlException
    {
        public SurfaceLoadException() : base(prefix: "Can not load surface.") { }
    }
}
