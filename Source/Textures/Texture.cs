using SDL2;
using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Textures
{
    public class Texture : IPointer, IDisposable
    {
        private readonly nint _pointer;
        private bool _disposed;

        internal Texture(nint pointer)
        {
            if (pointer == IntPtr.Zero)
                throw new TextureLoadException();

            _pointer = pointer;
        }

        public double Angle { get; set; } = 0;
        public Point Center { get; set; } = Point.Zero;
        public bool FlipHorizontal { get; set; } = false;
        public bool FlipVertical { get; set; } = false;

        public nint GetPointer() => _pointer;

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && !_disposed)
            {
                SDL.SDL_DestroyTexture(_pointer);
                _disposed = true;
            }
        }
    }
}
