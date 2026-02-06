using SDL2;
using WEngine_SDL.Source.Events;
using WEngine_SDL.Source.Events.Models;
using WEngine_SDL.Source.Exceptions;
using WEngine_SDL.Source.Physics;
using WEngine_SDL.Source.Resources;
using WEngine_SDL.Source.Windows;
using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source
{
    public class Engine : IDisposable
    {
        private bool _disposed;
        private bool _running;
        private bool _paused;

        private readonly FpsTimer _timer;
        private readonly PhysicsEnvironment _physics;
        private readonly IEventPoller _events;
        private readonly List<Window> _windows;
        private readonly DebugStatistics? _debugStats;
        private RuntimeTweaker? _tweaker;

        public Engine(IEventPoller events, PhysicsEnvironment physics, FpsTimer timer, DebugStatistics? debugStats = null)
        {
            if (SDL.SDL_Init(SDL.SDL_INIT_VIDEO) < 0)
            {
                var sdlError = SDL.SDL_GetError();
                throw new SdlException($"Engine initialization failed: SDL_Init returned error code. Details: {sdlError}");
            }

            _events = events;
            _physics = physics;
            _windows = new List<Window>();
            _running = true;
            _paused = false;
            _timer = timer;
            _debugStats = debugStats;
        }

        public static Engine Init(IEventPoller events, PhysicsEnvironment physics, FpsTimer clock, DebugStatistics? debugStats = null)
        {
            var engine = new Engine(events, physics, clock, debugStats)
                .EnableLinearTextureFiltering()
                .DisableThreadNaming()
                .InitializePngLoadingCapability()
                .InitializeFontLoadingCapability();

            // Enable frame-rate independent physics
            physics.SetFpsTimer(clock);

            events.OnQuit(_ => engine.Dispose());
            events.OnKeyDown(Key.EQUALS, _ => engine.TogglePause());
            return engine;
        }

        public Engine AddEventListener(IEventListener listener)
        {
            listener.Listen(_events);
            
            // Track the tweaker if provided so we can save settings on exit
            if (listener is RuntimeTweaker tweaker)
            {
                _tweaker = tweaker;
            }
            
            return this;
        }

        /// <summary>
        /// Gets or sets the target frames per second for the engine.
        /// </summary>
        public int TargetFps 
        { 
            get => _timer.TargetFps;
            set => _timer.TargetFps = value;
        }

        public void Run()
        {
            Run(true);
        }

        private void Run(bool running)
        {
            while (running && _running)
            {
                _timer.RunAtFps(() =>
                {
                    _events.Poll();

                    if (!_paused)
                    {
                        _physics.Simulate();
                        
                        // Update debug stats
                        if (_debugStats != null)
                        {
                            _debugStats.ActorCount = _physics.ActorCount;
                            _debugStats.SolidCount = _physics.SolidCount;
                            _debugStats.Gravity = _physics.Gravity;
                        }
                        
                        _windows.ForEach(w => w.Update());
                    }
                });
            }
        }

        public Window CreateWindow(string name)
        {
            var w = new Window(name);
            _windows.Add(w);

            return w;
        }

        public void Wait(int ms)
        {
            SDL.SDL_Delay((uint)ms);
        }

        public Engine EnableLinearTextureFiltering() => this.SetLinearTextureFiltering(true);
        public Engine DisableLinearTextureFiltering() => this.SetLinearTextureFiltering(false);
        public Engine SetLinearTextureFiltering(bool isEnabled)
        {
            SDL.SDL_SetHint(SDL.SDL_HINT_RENDER_SCALE_QUALITY, isEnabled ? "1" : "0");
            return this;
        }

        public Engine EnableThreadNaming() => DisableThreadNaming(false);
        public Engine DisableThreadNaming() => DisableThreadNaming(true);
        public Engine DisableThreadNaming(bool isEnabled)
        {
            SDL.SDL_SetHint(SDL.SDL_HINT_WINDOWS_DISABLE_THREAD_NAMING, isEnabled ? "1" : "0");
            return this;
        }

        public Engine InitializePngLoadingCapability()
        {
            SDL_image.IMG_Init(SDL_image.IMG_InitFlags.IMG_INIT_PNG);
            return this;
        }
        public Engine InitializeJpgLoadingCapability()
        {
            SDL_image.IMG_Init(SDL_image.IMG_InitFlags.IMG_INIT_JPG);
            return this;
        }
        public Engine InitializeFontLoadingCapability()
        {
            SDL_ttf.TTF_Init();
            return this;
        }

        public void TogglePause()
        {
            _paused = !_paused;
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
                _running = false;
                _disposed = true;
                
                // Save tweaker settings before shutting down
                _tweaker?.SaveSettings();
                
                _windows.ForEach(w => w.Dispose());

                SDL.SDL_Quit();
            }
        }
    }
}
