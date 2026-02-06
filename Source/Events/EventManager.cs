using SDL2;
using WEngine_SDL.Source.Events.Handlers;
using WEngine_SDL.Source.Events.Internal;
using WEngine_SDL.Source.Events.Models;
using WEngine_SDL.Source.Models;

namespace WEngine_SDL.Source.Events
{
    /// <summary>
    /// Manages event polling and handler distribution. Supports subscribing/unsubscribing to keyboard, mouse, and window events.
    /// Handlers are stored in lists and persist until explicitly unsubscribed or cleared.
    /// </summary>
    internal class EventManager : IEventPoller
    {
        private readonly List<IEventHandler<MouseEvent>> _mouseHandlers;
        private readonly List<IEventHandler<QuitEvent>> _quitHandlers;
        private readonly List<IEventHandler<ResizeEvent>> _resizeHandlers;
        private readonly Dictionary<Key, List<IEventHandler<KeyEvent>>> _keyDownHandlers;
        private readonly Dictionary<Key, List<IEventHandler<KeyEvent>>> _keyUpHandlers;

        // Cache for SDL keycode to Key mapping to avoid repeated switch statements
        private static readonly Lazy<Dictionary<SDL.SDL_Keycode, Key>> KeycodeMap = 
            new Lazy<Dictionary<SDL.SDL_Keycode, Key>>(() => InitializeKeycodeMap());

        public EventManager()
        {
            _mouseHandlers = new List<IEventHandler<MouseEvent>>();
            _quitHandlers = new List<IEventHandler<QuitEvent>>();
            _resizeHandlers = new List<IEventHandler<ResizeEvent>>();
            _keyDownHandlers = new Dictionary<Key, List<IEventHandler<KeyEvent>>>();
            _keyUpHandlers = new Dictionary<Key, List<IEventHandler<KeyEvent>>>();
        }

        public void Clear()
        {
            _mouseHandlers.Clear();
            _quitHandlers.Clear();
            _resizeHandlers.Clear();
            _keyDownHandlers.Clear();
            _keyUpHandlers.Clear();
        }

        #region Subscribe Methods

        public IEventEmitter OnQuit(Action<QuitEvent> handler) => this.OnQuit(new ActionEventHandler<QuitEvent>(handler));
        public IEventEmitter OnQuit(IEventHandler<QuitEvent> handler)
        {
            _quitHandlers.Add(handler);
            return this;
        }

        public IEventEmitter OnResize(Action<ResizeEvent> handler) => this.OnResize(new ActionEventHandler<ResizeEvent>(handler));
        public IEventEmitter OnResize(IEventHandler<ResizeEvent> handler)
        {
            _resizeHandlers.Add(handler);
            return this;
        }

        public IEventEmitter OnKeyDown(Key key, Action<KeyEvent> handler) => this.OnKeyDown(key, new ActionEventHandler<KeyEvent>(handler));
        public IEventEmitter OnKeyDown(Key key, IEventHandler<KeyEvent> handler)
        {
            if (!_keyDownHandlers.ContainsKey(key))
            {
                _keyDownHandlers[key] = new List<IEventHandler<KeyEvent>>();
            }
            _keyDownHandlers[key].Add(handler);
            return this;
        }

        public IEventEmitter OnKeyUp(Key key, Action<KeyEvent> handler) => this.OnKeyUp(key, new ActionEventHandler<KeyEvent>(handler));
        public IEventEmitter OnKeyUp(Key key, IEventHandler<KeyEvent> handler)
        {
            if (!_keyUpHandlers.ContainsKey(key))
            {
                _keyUpHandlers[key] = new List<IEventHandler<KeyEvent>>();
            }
            _keyUpHandlers[key].Add(handler);
            return this;
        }

        public IEventEmitter OnMouseMove(Action<MouseEvent> handler) => this.OnMouseMove(new ActionEventHandler<MouseEvent>(handler));
        public IEventEmitter OnMouseMove(IEventHandler<MouseEvent> handler)
        {
            _mouseHandlers.Add(handler);
            return this;
        }

        #endregion

        #region Unsubscribe Methods

        /// <summary>
        /// Unsubscribe a quit event handler. Prevents further notifications to this handler.
        /// </summary>
        public void OffQuit(IEventHandler<QuitEvent> handler)
        {
            _quitHandlers.Remove(handler);
        }

        /// <summary>
        /// Unsubscribe a resize event handler.
        /// </summary>
        public void OffResize(IEventHandler<ResizeEvent> handler)
        {
            _resizeHandlers.Remove(handler);
        }

        /// <summary>
        /// Unsubscribe a key down event handler for a specific key.
        /// </summary>
        public void OffKeyDown(Key key, IEventHandler<KeyEvent> handler)
        {
            if (_keyDownHandlers.TryGetValue(key, out var handlers))
            {
                handlers.Remove(handler);
            }
        }

        /// <summary>
        /// Unsubscribe a key up event handler for a specific key.
        /// </summary>
        public void OffKeyUp(Key key, IEventHandler<KeyEvent> handler)
        {
            if (_keyUpHandlers.TryGetValue(key, out var handlers))
            {
                handlers.Remove(handler);
            }
        }

        /// <summary>
        /// Unsubscribe a mouse move event handler.
        /// </summary>
        public void OffMouseMove(IEventHandler<MouseEvent> handler)
        {
            _mouseHandlers.Remove(handler);
        }

        #endregion

        public void Poll()
        {
            var events = this.EmptyEventQueue();

            foreach (var e in events.MouseEvents)
            {
                foreach (var handler in _mouseHandlers)
                {
                    handler.HandleEvent(e);
                }
            }

            foreach (var e in events.QuitEvents)
            {
                foreach (var handler in _quitHandlers)
                {
                    handler.HandleEvent(e);
                }
            }

            foreach (var e in events.ResizeEvents)
            {
                foreach (var handler in _resizeHandlers)
                {
                    handler.HandleEvent(e);
                }
            }

            foreach (var e in events.KeyDownEvents)
            {
                if (_keyDownHandlers.TryGetValue(e.Key, out var handlers))
                {
                    handlers.ForEach(h => h.HandleEvent(e));
                }
            }

            foreach (var e in events.KeyUpEvents)
            {
                if (_keyUpHandlers.TryGetValue(e.Key, out var handlers))
                {
                    handlers.ForEach(h => h.HandleEvent(e));
                }
            }
        }

        private EventPollResults EmptyEventQueue()
        {
            EventPollResults totalResults = new EventPollResults();
            EventPollResults currentResults = this.PollEvent();
            while (!currentResults.IsEmpty)
            {
                totalResults.QuitEvents.AddRange(currentResults.QuitEvents);
                totalResults.ResizeEvents.AddRange(currentResults.ResizeEvents);
                totalResults.KeyDownEvents.AddRange(currentResults.KeyDownEvents);
                totalResults.KeyUpEvents.AddRange(currentResults.KeyUpEvents);
                totalResults.MouseEvents.AddRange(currentResults.MouseEvents);

                currentResults = this.PollEvent();
            }

            return totalResults;
        }

        private EventPollResults PollEvent() => SDL.SDL_PollEvent(out var e) != 0 ? this.CreateEvent(e) : new EventPollResults();

        private EventPollResults CreateEvent(SDL.SDL_Event e)
        {
            EventPollResults results = new EventPollResults();
            if (e.type == SDL.SDL_EventType.SDL_QUIT)
            {
                results.QuitEvents.Add(new QuitEvent());
            }
            else if (e.type == SDL.SDL_EventType.SDL_WINDOWEVENT && (e.window.windowEvent == SDL.SDL_WindowEventID.SDL_WINDOWEVENT_RESIZED || e.window.windowEvent == SDL.SDL_WindowEventID.SDL_WINDOWEVENT_SIZE_CHANGED))
            {
                results.ResizeEvents.Add(new ResizeEvent(e.window.data1, e.window.data2));
            }
            else if (e.type == SDL.SDL_EventType.SDL_MOUSEMOTION)
            {
                results.MouseEvents.Add(new MouseEvent { MousePosition = Point.At(e.motion.x, e.motion.y) });
            }
            else if (e.type == SDL.SDL_EventType.SDL_KEYUP)
            {
                AddToKeyEvents(results.KeyUpEvents, e.key.keysym.sym);
            }
            else if (e.type == SDL.SDL_EventType.SDL_KEYDOWN)
            {
                AddToKeyEvents(results.KeyDownEvents, e.key.keysym.sym);
            }

            return results;
        }

        private static void AddToKeyEvents(List<KeyEvent> events, SDL.SDL_Keycode keycode)
        {
            if (KeycodeMap.Value.TryGetValue(keycode, out var key))
            {
                events.Add(new KeyEvent(key));
            }
        }

        /// <summary>
        /// Initialize mapping from SDL keycodes to engine Key enum to replace large switch statement.
        /// </summary>
        private static Dictionary<SDL.SDL_Keycode, Key> InitializeKeycodeMap()
        {
            return new Dictionary<SDL.SDL_Keycode, Key>
            {
                { SDL.SDL_Keycode.SDLK_SPACE, Key.SPACE },
                { SDL.SDL_Keycode.SDLK_UP, Key.UP },
                { SDL.SDL_Keycode.SDLK_DOWN, Key.DOWN },
                { SDL.SDL_Keycode.SDLK_LEFT, Key.LEFT },
                { SDL.SDL_Keycode.SDLK_RIGHT, Key.RIGHT },
                { SDL.SDL_Keycode.SDLK_ESCAPE, Key.ESC },
                { SDL.SDL_Keycode.SDLK_F1, Key.F1 },
                { SDL.SDL_Keycode.SDLK_F2, Key.F2 },
                { SDL.SDL_Keycode.SDLK_F3, Key.F3 },
                { SDL.SDL_Keycode.SDLK_F4, Key.F4 },
                { SDL.SDL_Keycode.SDLK_F5, Key.F5 },
                { SDL.SDL_Keycode.SDLK_F6, Key.F6 },
                { SDL.SDL_Keycode.SDLK_F7, Key.F7 },
                { SDL.SDL_Keycode.SDLK_F8, Key.F8 },
                { SDL.SDL_Keycode.SDLK_F9, Key.F9 },
                { SDL.SDL_Keycode.SDLK_F10, Key.F10 },
                { SDL.SDL_Keycode.SDLK_F11, Key.F11 },
                { SDL.SDL_Keycode.SDLK_F12, Key.F12 },
                { SDL.SDL_Keycode.SDLK_1, Key.ONE },
                { SDL.SDL_Keycode.SDLK_2, Key.TWO },
                { SDL.SDL_Keycode.SDLK_3, Key.THREE },
                { SDL.SDL_Keycode.SDLK_4, Key.FOUR },
                { SDL.SDL_Keycode.SDLK_5, Key.FIVE },
                { SDL.SDL_Keycode.SDLK_6, Key.SIX },
                { SDL.SDL_Keycode.SDLK_7, Key.SEVEN },
                { SDL.SDL_Keycode.SDLK_8, Key.EIGHT },
                { SDL.SDL_Keycode.SDLK_9, Key.NINE },
                { SDL.SDL_Keycode.SDLK_0, Key.ZERO },
                { SDL.SDL_Keycode.SDLK_MINUS, Key.MINUS },
                { SDL.SDL_Keycode.SDLK_EQUALS, Key.EQUALS },
                { SDL.SDL_Keycode.SDLK_TAB, Key.TAB },
                { SDL.SDL_Keycode.SDLK_q, Key.Q },
                { SDL.SDL_Keycode.SDLK_w, Key.W },
                { SDL.SDL_Keycode.SDLK_e, Key.E },
                { SDL.SDL_Keycode.SDLK_r, Key.R },
                { SDL.SDL_Keycode.SDLK_t, Key.T },
                { SDL.SDL_Keycode.SDLK_y, Key.Y },
                { SDL.SDL_Keycode.SDLK_u, Key.U },
                { SDL.SDL_Keycode.SDLK_i, Key.I },
                { SDL.SDL_Keycode.SDLK_o, Key.O },
                { SDL.SDL_Keycode.SDLK_p, Key.P },
                { SDL.SDL_Keycode.SDLK_LEFTBRACKET, Key.LEFT_BRACKET },
                { SDL.SDL_Keycode.SDLK_RIGHTBRACKET, Key.RIGHT_BRACKET },
                { SDL.SDL_Keycode.SDLK_BACKSLASH, Key.BACKSLASH },
                { SDL.SDL_Keycode.SDLK_CAPSLOCK, Key.CAPS_LOCK },
                { SDL.SDL_Keycode.SDLK_a, Key.A },
                { SDL.SDL_Keycode.SDLK_s, Key.S },
                { SDL.SDL_Keycode.SDLK_d, Key.D },
                { SDL.SDL_Keycode.SDLK_f, Key.F },
                { SDL.SDL_Keycode.SDLK_g, Key.G },
                { SDL.SDL_Keycode.SDLK_h, Key.H },
                { SDL.SDL_Keycode.SDLK_j, Key.J },
                { SDL.SDL_Keycode.SDLK_k, Key.K },
                { SDL.SDL_Keycode.SDLK_l, Key.L },
                { SDL.SDL_Keycode.SDLK_SEMICOLON, Key.SEMICOLON },
                { SDL.SDL_Keycode.SDLK_QUOTE, Key.APOSTRAPHE },
                { SDL.SDL_Keycode.SDLK_RETURN, Key.ENTER },
                { SDL.SDL_Keycode.SDLK_LSHIFT, Key.SHIFT },
                { SDL.SDL_Keycode.SDLK_RSHIFT, Key.SHIFT },
                { SDL.SDL_Keycode.SDLK_z, Key.Z },
                { SDL.SDL_Keycode.SDLK_x, Key.X },
                { SDL.SDL_Keycode.SDLK_c, Key.C },
                { SDL.SDL_Keycode.SDLK_v, Key.V },
                { SDL.SDL_Keycode.SDLK_b, Key.B },
                { SDL.SDL_Keycode.SDLK_n, Key.N },
                { SDL.SDL_Keycode.SDLK_m, Key.M },
                { SDL.SDL_Keycode.SDLK_COMMA, Key.COMMA },
                { SDL.SDL_Keycode.SDLK_PERIOD, Key.PERIOD },
                { SDL.SDL_Keycode.SDLK_SLASH, Key.FORWARDSLASH },
                { SDL.SDL_Keycode.SDLK_LCTRL, Key.CTRL },
                { SDL.SDL_Keycode.SDLK_RCTRL, Key.CTRL },
                { SDL.SDL_Keycode.SDLK_LALT, Key.ALT },
                { SDL.SDL_Keycode.SDLK_RALT, Key.ALT },
            };
        }
    }
}
