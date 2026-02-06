using System.Collections;
using WEngine_SDL.Source.Events;
using WEngine_SDL.Source.Events.Models;
using WEngine_SDL.Source.Fonts;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Renderers;
using WEngine_SDL.Source.Resources;
using WEngine_SDL.Samples.Sandbox;

namespace WEngine_SDL.Source.Overlays
{
    public class DebugStatisticsOverlay : IEventListener, IGroupedRenderable
    {
        private bool _shown;

        private readonly DebugStatistics _stats;
        private readonly Font _font;
        private readonly MainCharacterOne? _character;
        
        private readonly FpsTimer _timer;
        private List<RenderedText> _current;

        public DebugStatisticsOverlay(Font font, DebugStatistics stats, MainCharacterOne? character = null)
        {
            _shown = false;
            _timer = new FpsTimer(fps: 60);
            _current = new List<RenderedText>();
            _font = font;
            _titleText = new RenderedText("=== DEBUG INFO (F12 to close) ===", font, Color.Black, Point.At(10, 10));
            _stats = stats;
            _character = character;
        }

        private readonly RenderedText _titleText;

        public void Listen(IEventEmitter emitter)
        {
            emitter.OnKeyDown(Key.F12, _ => this.Toggle());
        }

        public IList<IRenderable> GetRenderables()
        {
            _timer.RunAtFps(() => this.UpdateRenderables());
            
            if (!_shown)
                return new List<IRenderable>();

            return _current.Cast<IRenderable>().ToList();
        }

        private void Toggle()
        {
            _shown = !_shown;
        }

        private void UpdateRenderables()
        {
            // Dispose old textures before creating new ones (skip the title which is reused)
            foreach (var text in _current.Skip(1))
            {
                text.Dispose();
            }

            // Update character data if available
            if (_character != null)
            {
                _stats.CharacterPosition = _character.Position;
                _stats.CharacterVelocityX = _character.GetMotion().DeltaX;
                _stats.CharacterVelocityY = _character.GetMotion().DeltaY;
                _stats.CharacterFacingLeft = _character.FacingLeft;
                _stats.CharacterAnimationState = _character.CurrentAnimationState;
            }

            _current = new List<RenderedText> { _titleText };
            int yOffset = 35;
            const int lineHeight = 20;

            // Performance metrics
            AddDebugLine(ref yOffset, lineHeight, $"FPS: {_stats.RealFps} ({_stats.FrameTimeMs:F2}ms)");

            // Physics info
            AddDebugLine(ref yOffset, lineHeight, $"Actors: {_stats.ActorCount} | Solids: {_stats.SolidCount} | Gravity: {_stats.Gravity:F1}");

            // Character position and velocity
            AddDebugLine(ref yOffset, lineHeight, $"Pos: ({_stats.CharacterPosition.X}, {_stats.CharacterPosition.Y})");
            AddDebugLine(ref yOffset, lineHeight, $"Vel: X={_stats.CharacterVelocityX:F2} Y={_stats.CharacterVelocityY:F2}");

            // Character state
            string facingDir = _stats.CharacterFacingLeft ? "LEFT" : "RIGHT";
            string groundedStatus = _stats.CharacterIsGrounded ? "GROUNDED" : "AIRBORNE";
            AddDebugLine(ref yOffset, lineHeight, $"State: {_stats.CharacterAnimationState} | {groundedStatus} | Facing {facingDir}");
        }

        private void AddDebugLine(ref int yOffset, int lineHeight, string text)
        {
            var renderedText = new RenderedText(text, _font, Color.Black, Point.At(10, yOffset));
            _current.Add(renderedText);
            yOffset += lineHeight;
        }
    }
}
