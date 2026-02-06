using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Resources;

namespace WEngine_SDL.Samples.Sandbox
{
    public class StoneFloorImage : ImageData
    {
        public StoneFloorImage() : base(Rect.From(Point.At(0, 64), 46, 46))
        {
        }

        public override string Path => Sample.GetPath("Assets\\2 Locations\\Tiles\\Tileset.png");
        public override int ImageWidth => 256;
        public override int ImageHeight => 176;
    }
}
