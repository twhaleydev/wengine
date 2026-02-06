using SDL2;
using WEngine_SDL.Source.Renderers;
using WEngine_SDL.Source.Resources;
using WEngine_SDL.Source.Surfaces;
using Timer = WEngine_SDL.Source.Resources.Timer;

namespace WEngine_SDL.Source.Windows
{
    public partial class Window : IDisposable, IPointer
    {
        private bool _disposed = false;

        private readonly nint _pointer;
        private readonly List<Renderer> _renderers;

        public Window(string title) : this(title, DefaultWidth, DefaultHeight) { }
        public Window(string title, int width, int height) : this(title, SDL.SDL_WINDOWPOS_UNDEFINED, SDL.SDL_WINDOWPOS_UNDEFINED, width, height) { }
        public Window(string title, int x, int y, int width, int height)
        {
            _pointer = SDL.SDL_CreateWindow(title, x, y, width, height, SDL.SDL_WindowFlags.SDL_WINDOW_SHOWN | SDL.SDL_WindowFlags.SDL_WINDOW_RESIZABLE | SDL.SDL_WindowFlags.SDL_WINDOW_ALLOW_HIGHDPI | SDL.SDL_WindowFlags.SDL_WINDOW_MAXIMIZED);
            if (_pointer == IntPtr.Zero)
            {
                throw new WindowNotCreatedException();
            }
            _renderers = new List<Renderer>();
        }

        public WindowSurface CreateSurface() => new WindowSurface(SDL.SDL_GetWindowSurface(this.GetPointer()));
        public Renderer CreateRenderer(bool vsync = true)
        {
            var flags = SDL.SDL_RendererFlags.SDL_RENDERER_ACCELERATED;
            if (vsync)
                flags |= SDL.SDL_RendererFlags.SDL_RENDERER_PRESENTVSYNC;

            var renderer = new Renderer(SDL.SDL_CreateRenderer(this.GetPointer(), -1, flags));
            _renderers.Add(renderer);

            return renderer;
        }

        public void Update()
        {
            foreach (var r in _renderers)
            {
                r.Update();
            }
            SDL.SDL_UpdateWindowSurface(this.GetPointer());
        }

        public int GetWidth()
        {
            SDL.SDL_GetWindowSize(this.GetPointer(), out var width, out var _);
            return width;
        }

        public int GetHeight()
        {
            SDL.SDL_GetWindowSize(this.GetPointer(), out var _, out var height);
            return height;
        }

        public void Close()
        {
            this.Dispose(true);
        }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && !_disposed)
            {
                SDL.SDL_DestroyWindow(this.GetPointer());
                _disposed = true;
            }
        }

        public nint GetPointer() => _pointer;
    }
}
