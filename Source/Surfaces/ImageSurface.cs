using SDL2;
using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Surfaces
{
    public class ImageSurface : ISurfacePointer
    {
        private readonly Surface _surface;

        internal ImageSurface(nint ptr)
        {
            _surface = new Surface(ptr);
        }

        public static ImageSurface Load(string path)
        {
            var image = SDL_image.IMG_Load(path);
            if (image == nint.Zero)
                throw new SurfaceLoadException();

            return new ImageSurface(image);
        }

        public ImageSurface WithColorKey(Color color)
        {
            SDL.SDL_SetColorKey(this.GetPointer(), (int)SDL.SDL_bool.SDL_TRUE, SDL.SDL_MapRGB(this.GetFormatPointer(), color.R, color.G, color.B));
            return this;
        }

        public nint GetFormatPointer() => _surface.GetFormatPointer();
        public nint GetPointer() => _surface.GetPointer();
    }
}
