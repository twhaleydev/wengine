using WEngine_SDL.Source.Exceptions;

namespace WEngine_SDL.Source.Surfaces
{
    public class SurfaceBlitException : SdlException
    {
        public SurfaceBlitException() : base(prefix: "Can not blit surface.") { }
    }
}
