using WEngine_SDL.Source.Fonts;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Renderers;

namespace WEngine_SDL.Source.Overlays
{
    public class MetadataOverlay : IGroupedRenderable
    {
        private readonly Font _font;

        public MetadataOverlay(Font font)
        {
            _font = font;
        }

        public Dictionary<string, string> Metadata { get; } = new Dictionary<string, string>();
        public Point Location { get; set; } = Point.Zero;

        public IList<IRenderable> GetRenderables()
        {
            var renderables = new List<IRenderable>();

            var position = Point.At(this.Location.X, this.Location.Y);
            foreach ((var key, var value) in this.Metadata)
            {
                var text = new RenderedText($"{key}: {value}", _font, Color.Black, position);
                position = Point.At(position.X, position.Y + _font.FontSize + 2);

                renderables.Add(text);
            }

            return renderables;
        }
    }
}
