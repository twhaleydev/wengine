using SDL2;
using System.Runtime.InteropServices;

namespace WEngine_SDL.Source.Surfaces
{
    public class Surface : IDisposable, ISurfacePointer
    {
        private bool _disposed;
        private readonly nint _pointer;
        private readonly SDL.SDL_Surface _surface;
        
        public int Width => _surface.w;
        public int Height => _surface.h;

        internal Surface(nint surface)
        {
            if (surface == IntPtr.Zero)
                throw new SurfaceLoadException();

            _pointer = surface;
            _surface = Marshal.PtrToStructure<SDL.SDL_Surface>(surface);
        }

        public nint GetFormatPointer() => _surface.format;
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
                SDL.SDL_FreeSurface(_pointer);
                _disposed = true;
            }
        }
    }
}
