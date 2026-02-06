using WEngine_SDL.Source.Events;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Renderers;
using WEngine_SDL.Source.Surfaces;
using WEngine_SDL.Source.Textures;

namespace WEngine_SDL.Samples.Sandbox
{
    public class BackgroundTwo : IRenderable, IEventListener
    {
        public BackgroundTwoImage Background { get; private set; } = new BackgroundTwoImage();
        public int ScreenWidth { get; set; }
        public int ScreenHeight { get; set; }
        public IEnumerable<Rect> Positions { get; private set; } = new List<Rect>();
        public Texture? Texture
        {
            get => this.Background.Texture;
            set => this.Background.Texture = value;
        }

        public BackgroundTwo(int width, int height)
        {
            SetDimensions(width, height);
        }

        public ISurfacePointer CreateNewSurface() => this.Background.CreateSurface();

        public Rect? GetSource() => this.Background.Quadrant;

        public IEnumerable<Rect> GetDestinations() => Positions;

        public void Listen(IEventEmitter emitter)
        {
            emitter.OnResize(e => SetDimensions(e.Width, e.Height));
        }

        private void CalculatePositions()
        {
            var positions = Positions?.ToList() ?? new List<Rect>();
            positions.Clear();

            var numberOfHorizontalTiles = Math.Ceiling((double)ScreenWidth / Background.Width);
            var numberOfVerticalTiles = Math.Ceiling((double)ScreenHeight / Background.Height);
            for (var i = 0; i < numberOfVerticalTiles; i++)
            {
                for (var j = 0; j < numberOfHorizontalTiles; j++)
                {
                    positions.Add(Rect.From(Point.At(x: j * Background.Width, y: i * Background.Height), Background.Width, Background.Height));
                }
            }

            Positions = positions;
        }

        private void SetDimensions(int w, int h)
        {
            ScreenWidth = w;
            ScreenHeight = h;

            CalculatePositions();
        }
    }
}
