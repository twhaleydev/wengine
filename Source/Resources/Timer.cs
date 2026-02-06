using SDL2;
using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Resources
{
    public class Timer
    {
        private uint _ticksRunning;
        private uint _ticksPaused;

        private bool _started;
        private bool _paused;
        
        public Timer()
        {
            _ticksRunning = 0;
            _ticksPaused = 0;

            _started = false;
            _paused = false;
        }

        public bool IsPaused => _paused && _started;
        public bool IsStarted => _started;

        public DebugStatistics? DebugStatistics { get; set; }

        public virtual void Start()
        {
            _ticksRunning = SDL.SDL_GetTicks();
            _ticksPaused = 0;

            _started = true;
            _paused = false;
        }

        public virtual void Stop()
        {
            _ticksRunning = 0;
            _ticksPaused = 0;

            _started = false;
            _paused = false;
        }

        public virtual void Pause()
        {
            if (_started && !_paused)
            {
                _paused = true;

                _ticksPaused = SDL.SDL_GetTicks() - _ticksRunning;
                _ticksRunning = 0;
            }
        }

        public virtual void Unpause()
        {
            if (_started && _paused)
            {
                _paused = false;

                _ticksRunning = SDL.SDL_GetTicks() - _ticksPaused;
                _ticksPaused = 0;
            }
        }

        public uint GetTicks()
        {
            if (!_started)
            {
                return 0;
            }

            if (_paused)
            {
                return _ticksPaused;
            }

            return SDL.SDL_GetTicks() - _ticksRunning;
        }
    }
}
