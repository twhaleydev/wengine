using SDL2;

namespace WEngine_SDL.Source.Exceptions
{
    public class SdlException : Exception
    {
        public SdlException() : base(SDL.SDL_GetError()) { }
        public SdlException(string prefix) : base($"[{prefix}] ➤ {SDL.SDL_GetError()}") { }
    }
}
