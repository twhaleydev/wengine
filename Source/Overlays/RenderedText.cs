using WEngine_SDL.Source.Extensions;
using WEngine_SDL.Source.Fonts;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Renderers;
using WEngine_SDL.Source.Surfaces;
using WEngine_SDL.Source.Textures;

namespace WEngine_SDL.Source.Overlays
{
    public class RenderedText : IRenderable, IDisposable
    {
        private int _width;
        private int _height;
        private bool disposedValue;

        public RenderedText(string text, Font font, Color color, Point destination)
        {
            this.Text = text;
            this.Font = font;
            this.Color = color;
            this.Destination = destination;
        }
        
        public Point Destination { get; set; }
        public string Text { get; }
        public Font Font { get; }
        public Color Color { get; }
        public Texture? Texture { get; set; }

        public ISurfacePointer CreateNewSurface()
        {
            var surface = FontSurface.Load(this.Text, this.Font, this.Color);

            _width = surface.Width;
            _height = surface.Height;

            return surface;
        }

        public IEnumerable<Rect> GetDestinations() => Rect.From(this.Destination, _width, _height).AsList();
        public Rect? GetSource() => Rect.From(Point.Zero, _width, _height);

        protected virtual void Dispose(bool disposing)
        {
          if (!disposedValue)
          {
            if (disposing)
            {
                Texture?.Dispose();
            }

            disposedValue = true;
          }
        }

        public void Dispose()
        {
          // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
          Dispose(disposing: true);
          GC.SuppressFinalize(this);
        }
  }
}
