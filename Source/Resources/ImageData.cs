using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Surfaces;
using WEngine_SDL.Source.Textures;

namespace WEngine_SDL.Source.Resources
{
    public abstract class ImageData
    {
        protected ImageData()
        {
            this.Quadrant = Rect.From(Point.Zero, this.ImageWidth, this.ImageHeight);
        }
        protected ImageData(Rect initialQuadrant)
        {
            this.Quadrant = initialQuadrant;
        }

        public abstract string Path { get; }
        public abstract int ImageWidth { get; }
        public abstract int ImageHeight { get; }
        
        public virtual int DesiredScalar { get; } = 1;
        public virtual Color? ColorKey { get; } = null;
        
        public Rect Quadrant { get; private set; }
        public Texture? Texture { get; set; }

        public int Width => this.Quadrant.Width;
        public int Height => this.Quadrant.Height;
        public int ScaledWidth => this.Width * this.DesiredScalar;
        public int ScaledHeight => this.Height * this.DesiredScalar;

        public void FlipHorizontally(bool isFlipped)
        {
            if (this.Texture != null)
                this.Texture.FlipHorizontal = isFlipped;
        }
        public void FlipVertically(bool isFlipped)
        {
            if (Texture != null)
                this.Texture.FlipVertical = isFlipped;
        }

        public ImageSurface CreateSurface() => ImageSurface.Load(this.Path);
    }
}
