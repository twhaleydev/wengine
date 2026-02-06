using WEngine_SDL.Samples.Sandbox;
using WEngine_SDL.Source.Events;
using WEngine_SDL.Source.Events.Models;
using WEngine_SDL.Source.Fonts;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Overlays;
using WEngine_SDL.Source.Physics;
using WEngine_SDL.Source.Renderers;
using WEngine_SDL.Source.Surfaces;
using WEngine_SDL.Source.Textures;

namespace WEngine_SDL.Source
{
    /// <summary>
    /// Runtime tweaker for adjusting physics and character properties while the game is running.
    /// </summary>
    public class RuntimeTweaker : IEventListener, IRenderable, IGroupedRenderable
    {
        private readonly PhysicsEnvironment _physics;
        private readonly MainCharacterOne _character;
        private readonly Font _font;
        private readonly List<Overlays.RenderedText> _renderedTexts = new();
        private readonly string? _settingsFilePath;
        
        private bool _isVisible = true;
        private bool _needsUpdate = true;
        
        private const double GravityStep = 0.1;
        private const int SpeedStep = 1;
        private const int JumpSpeedStep = 1;

        public RuntimeTweaker(PhysicsEnvironment physics, MainCharacterOne character, Font font, string? settingsFilePath = null)
        {
            _physics = physics;
            _character = character;
            _font = font;
            _settingsFilePath = settingsFilePath;
            
            // Load saved settings if available
            LoadSettings();
            
            InitializeTexts();
        }

        public void Listen(IEventEmitter emitter)
        {
            // Toggle visibility with F1
            emitter.OnKeyDown(Key.F1, _ =>
            {
                _isVisible = !_isVisible;
            });

            // Gravity controls (Bracket keys)
            emitter.OnKeyDown(Key.LEFT_BRACKET, _ =>
            {
                _physics.Gravity = Math.Max(0, _physics.Gravity - GravityStep);
                _needsUpdate = true;
            });

            emitter.OnKeyDown(Key.RIGHT_BRACKET, _ =>
            {
                _physics.Gravity = Math.Min(10.0, _physics.Gravity + GravityStep);
                _needsUpdate = true;
            });

            // Movement speed controls (W/S)
            emitter.OnKeyDown(Key.W, _ =>
            {
                _character.MovementSpeed = Math.Min(20, _character.MovementSpeed + SpeedStep);
                _needsUpdate = true;
            });

            emitter.OnKeyDown(Key.S, _ =>
            {
                _character.MovementSpeed = Math.Max(1, _character.MovementSpeed - SpeedStep);
                _needsUpdate = true;
            });

            // Jump speed controls (Q/A)
            emitter.OnKeyDown(Key.Q, _ =>
            {
                _character.JumpSpeed = Math.Min(30, _character.JumpSpeed + JumpSpeedStep);
                _needsUpdate = true;
            });

            emitter.OnKeyDown(Key.A, _ =>
            {
                _character.JumpSpeed = Math.Max(1, _character.JumpSpeed - JumpSpeedStep);
                _needsUpdate = true;
            });
        }

        private void InitializeTexts()
        {
            int x = 10;
            int y = 10;
            int lineHeight = 25;

            foreach (var text in _renderedTexts)
            {
                text.Dispose();
            }
            _renderedTexts.Clear();

            _renderedTexts.Add(new Overlays.RenderedText("=== Runtime Tweaker (F1 to toggle) ===", _font, Color.Yellow, Point.At(x, y)));
            y += lineHeight;
            _renderedTexts.Add(new Overlays.RenderedText("", _font, Color.Yellow, Point.At(x, y)));
            y += lineHeight;
            _renderedTexts.Add(new Overlays.RenderedText("", _font, Color.Yellow, Point.At(x, y)));
            y += lineHeight;
            _renderedTexts.Add(new Overlays.RenderedText("", _font, Color.Yellow, Point.At(x, y)));
        }

        private void UpdateTexts()
        {
            if (!_needsUpdate)
                return;

            _needsUpdate = false;

            // Dispose old textures before creating new ones
            foreach (var text in _renderedTexts.Skip(1)) // Skip the title
            {
                text.Texture?.Dispose();
                text.Texture = null;
            }

            // Update the text content by recreating the objects
            int x = 10;
            int y = 35; // Start after title
            int lineHeight = 25;

            _renderedTexts[1] = new Overlays.RenderedText($"Gravity: {_physics.Gravity:F1} ([ / ] keys)", _font, Color.Yellow, Point.At(x, y));
            y += lineHeight;
            _renderedTexts[2] = new Overlays.RenderedText($"Movement Speed: {_character.MovementSpeed} (W/S)", _font, Color.Yellow, Point.At(x, y));
            y += lineHeight;
            _renderedTexts[3] = new Overlays.RenderedText($"Jump Speed: {_character.JumpSpeed} (Q/A)", _font, Color.Yellow, Point.At(x, y));
        }

        public IList<IRenderable> GetRenderables()
        {
            if (!_isVisible)
            {
                return new List<IRenderable>();
            }

            UpdateTexts();

            return _renderedTexts.Cast<IRenderable>().ToList();
        }

        public Texture? Texture { get => null; set { } }
        public ISurfacePointer CreateNewSurface() => throw new NotImplementedException();
        public Rect? GetSource() => null;
        public IEnumerable<Rect> GetDestinations() => Enumerable.Empty<Rect>();

        /// <summary>
        /// Loads settings from file if available and applies them.
        /// </summary>
        private void LoadSettings()
        {
            if (string.IsNullOrEmpty(_settingsFilePath))
                return;

            var settings = TweakerSettings.LoadFromFile(_settingsFilePath);
            if (settings != null)
            {
                _physics.Gravity = settings.Gravity;
                _character.MovementSpeed = settings.MovementSpeed;
                _character.JumpSpeed = settings.JumpSpeed;
                _needsUpdate = true;
                Console.WriteLine($"Loaded tweaker settings from: {_settingsFilePath}");
            }
        }

        /// <summary>
        /// Saves the current settings to file.
        /// </summary>
        public void SaveSettings()
        {
            if (string.IsNullOrEmpty(_settingsFilePath))
                return;

            var settings = new TweakerSettings
            {
                Gravity = _physics.Gravity,
                MovementSpeed = _character.MovementSpeed,
                JumpSpeed = _character.JumpSpeed
            };

            settings.SaveToFile(_settingsFilePath);
            Console.WriteLine($"Saved tweaker settings to: {_settingsFilePath}");
        }
    }
}
