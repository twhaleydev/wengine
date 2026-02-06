using WEngine_SDL.Source.Events;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Physics;
using WEngine_SDL.Source.Renderers;
using WEngine_SDL.Source.Surfaces;
using WEngine_SDL.Source.Textures;

namespace WEngine_SDL.Samples.Sandbox
{
    public class StoneFloor : IRenderable, IEventListener, ICollider
    {
        public int Width => FloorTile.Width;
        public int Height => FloorTile.Height;
        public StoneFloorImage FloorTile { get; private set; } = new StoneFloorImage();
        public IEnumerable<Rect> Positions { get; private set; } = Enumerable.Empty<Rect>();
        public Rect Boundary { get; private set; } = Rect.From(Point.Zero, 0, 0);
        public Texture? Texture
        {
            get => this.FloorTile.Texture;
            set => this.FloorTile.Texture = value;
        }

        public StoneFloor(int width, int height)
        {
            CalculatePositions(width, height);
        }
        public StoneFloor(Rect position)
        {
            this.CalculatePositions(position);
        }

        public Rect GetSolidRect() => Boundary;

        public void Listen(IEventEmitter emitter)
        {
            emitter.OnResize(e => CalculatePositions(e.Width, e.Height));
        }
        public ISurfacePointer CreateNewSurface() => this.FloorTile.CreateSurface();
        public Rect? GetSource() => this.FloorTile.Quadrant;
        public IEnumerable<Rect> GetDestinations() => this.Positions;

        private Rect ConvertToRect(int width, int height) => Rect.From(Point.At(0, height - Height), width, Height);
        private void CalculatePositions(int width, int height) => CalculatePositions(ConvertToRect(width, height));
        private void CalculatePositions(Rect space)
        {
            var positions = Positions?.ToList() ?? new List<Rect>();
            positions.Clear();

            var numberOfCells = (int)Math.Ceiling((double)space.Width / Width);
            for (var i = 0; i < numberOfCells; i++)
            {
                positions.Add(Rect.From(Point.At(x: space.Location.X + i * Width, y: space.Location.Y), this.FloorTile.Width, this.FloorTile.Height));
            }

            Boundary = Rect.From(space.Location, numberOfCells * this.FloorTile.Width, this.FloorTile.Height);
            Positions = positions;
        }
    }
}
