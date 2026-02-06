using WEngine_SDL.Source.Exceptions;

namespace WEngine_SDL.Source.Textures
{
    public class TextureLoadException : SdlException
    {
        public TextureLoadException() : base(prefix: "Can not load texture.") { }
    }
}
