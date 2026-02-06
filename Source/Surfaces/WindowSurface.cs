using SDL2;
using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Surfaces
{
    public class WindowSurface : ISurfacePointer
    {
        private readonly Surface _surface;

        internal WindowSurface(nint surface)
        {
            _surface = new Surface(surface);
        }

        public void BlitBitmap(ImageSurface bmp)
        {
            var blitCode = SDL.SDL_BlitSurface(bmp.GetPointer(), IntPtr.Zero, this.GetPointer(), IntPtr.Zero);
            if (blitCode < 0)
                throw new SurfaceBlitException();
        }

        public void BlitBitmapScaled(ImageSurface bmp, Rect scalar)
        {
            var stretch = scalar.ToSdl();
            var blitCode = SDL.SDL_BlitScaled(bmp.GetPointer(), IntPtr.Zero, this.GetPointer(), ref stretch);
            if (blitCode < 0)
                throw new SurfaceBlitException();
        }

        public ImageSurface Optimize(ImageSurface bmp)
        {
            var optimizedSurfacePointer = SDL.SDL_ConvertSurface(bmp.GetPointer(), this.GetFormatPointer(), 0);
            return new ImageSurface(optimizedSurfacePointer);
        }

        public nint GetFormatPointer() => _surface.GetFormatPointer();
        public nint GetPointer() => _surface.GetPointer();
    }
}
