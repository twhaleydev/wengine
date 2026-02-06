using SDL2;
using WEngine_SDL.Source.Fonts;
using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Surfaces
{
    public class FontSurface : ISurfacePointer, IDisposable
    {
        private readonly Surface _surface;
        private nint _fontPointer;
        private bool _disposed;

        public FontSurface(nint pointer)
        {
            _surface = new Surface(pointer);
            _fontPointer = IntPtr.Zero;
        }

        public static FontSurface Load(string text, Font font, Color color)
        {
            var fontPointer = SDL_ttf.TTF_OpenFont(font.Path, font.FontSize);
            if (fontPointer == IntPtr.Zero)
                throw new SurfaceLoadException();
            
            var surfacePointer = SDL_ttf.TTF_RenderText_Solid(fontPointer, text, color.ToSdl());
            var fontSurface = new FontSurface(surfacePointer);
            fontSurface._fontPointer = fontPointer; // Store for cleanup
            return fontSurface;
        }

        public int Width => _surface.Width;
        public int Height => _surface.Height;
        public nint GetFormatPointer() => _surface.GetFormatPointer();
        public nint GetPointer() => _surface.GetPointer();

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && !_disposed)
            {
                if (_fontPointer != IntPtr.Zero)
                {
                    SDL_ttf.TTF_CloseFont(_fontPointer);
                    _fontPointer = IntPtr.Zero;
                }
                _surface?.Dispose();
                _disposed = true;
            }
        }
    }
}
