using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Surfaces;
using WEngine_SDL.Source.Textures;

namespace WEngine_SDL.Source.Renderers
{ 
    public interface IRenderable
    {
        Texture? Texture { get; set; }

        ISurfacePointer CreateNewSurface();
        Rect? GetSource();
        IEnumerable<Rect> GetDestinations();
    }

    public interface IGroupedRenderable
    {
        IList<IRenderable> GetRenderables();
    }
}
