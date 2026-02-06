using SDL2;
using System.Drawing;
using System.Runtime.InteropServices;
using WEngine_SDL.Source.Fonts;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Resources;
using WEngine_SDL.Source.Surfaces;
using WEngine_SDL.Source.Textures;
using Color = WEngine_SDL.Source.Models.Color;
using Point = WEngine_SDL.Source.Models.Point;

namespace WEngine_SDL.Source.Renderers
{
    public class Renderer : IDisposable, IPointer
    {
        private bool _disposed;

        private readonly nint _pointer;

        private readonly List<IGroupedRenderable> _entityCollections;
        private readonly List<IRenderable> _entities;
        private readonly List<IAnimatable> _animations;
        private readonly List<Overlays.PolygonDebugOverlay> _debugOverlays;

        internal Renderer(nint renderer)
        {
            _pointer = renderer;
            _entityCollections = new List<IGroupedRenderable>();
            _entities = new List<IRenderable>();
            _animations = new List<IAnimatable>();
            _debugOverlays = new List<Overlays.PolygonDebugOverlay>();
        }

        public Renderer SetViewport(Rect rect)
        {
            var vpRect = rect.ToSdl();
            SDL.SDL_RenderSetViewport(this.GetPointer(), ref vpRect);
            return this;
        }

        public Renderer Render(Rect rect)
        {
            var fillRect = rect.ToSdl();
            SDL.SDL_RenderFillRect(this.GetPointer(), ref fillRect);
            return this;
        }
        public Renderer Render(Line line)
        {
            SDL.SDL_RenderDrawLine(this.GetPointer(), line.Start.X, line.Start.Y, line.End.X, line.End.Y);
            return this;
        }
        public Renderer Render(Point point)
        {
            SDL.SDL_RenderDrawPoint(this.GetPointer(), point.X, point.Y);
            return this;
        }
        public Renderer Render(Texture texture)
        {
            return this.Render(texture, null);
        }
        public Renderer Render(Texture texture, Rect? destination)
        {
            return this.Render(texture, null, destination);
        }
        public Renderer Render(Texture texture, Rect? source, Rect? destination)
        {
            SDL.SDL_Rect src = new SDL.SDL_Rect();
            SDL.SDL_Rect dest = new SDL.SDL_Rect();

            if (source != null)
                src = source.ToSdl();
            if (destination != null)
                dest = destination.ToSdl();

            var center = texture.Center.ToSdl();

            var flip = SDL.SDL_RendererFlip.SDL_FLIP_NONE;
            if (texture.FlipHorizontal)
                flip |= SDL.SDL_RendererFlip.SDL_FLIP_HORIZONTAL;
            if (texture.FlipVertical)
                flip |= SDL.SDL_RendererFlip.SDL_FLIP_VERTICAL;

            var renderCode = SDL.SDL_RenderCopyEx(this.GetPointer(), texture.GetPointer(), ref src, ref dest, texture.Angle, ref center, flip);

            if (renderCode < 0)
                throw new RenderException();
            return this;
        }
        public Renderer Render(IRenderable entity)
        {
            entity.Texture ??= this.CreateTexture(entity.CreateNewSurface());

            var source = entity.GetSource();
            foreach (var destination in entity.GetDestinations())
            {
                this.Render(entity.Texture, source, destination);
            }
            return this;
        }
        public Renderer Render(IEnumerable<IRenderable> entities)
        {
            foreach (var entity in entities)
            {
                this.Render(entity);
            }
            return this;
        }

        public Renderer RenderEntities()
        {
            _entities.ForEach(e => this.Render(e));
            _entityCollections.ForEach(c => this.Render(c.GetRenderables()));
            return this;
        }
        public Renderer AnimateEntities()
        {
            _animations.ForEach(e => e.Animate());
            return this;
        }

        public Renderer Update()
        {
            this.Clear();
            this.AnimateEntities();
            this.RenderEntities();
            this.RenderDebugOverlays();

            SDL.SDL_RenderPresent(this.GetPointer());

            return this;
        }

        public void Clear()
        {
            SDL.SDL_RenderClear(this.GetPointer());
        }

        public void SetDrawColor(Color color)
        {
            SDL.SDL_SetRenderDrawColor(this.GetPointer(), color.R, color.G, color.B, color.A);
        }

        public Color GetDrawColor()
        {
            byte r, g, b, a;
            SDL.SDL_GetRenderDrawColor(this.GetPointer(), out r, out g, out b, out a);
            return Color.Rgba(r, g, b, a);
        }

        public Texture CreateTexture(ISurfacePointer surface)
        {
            var texturePointer = SDL.SDL_CreateTextureFromSurface(this.GetPointer(), surface.GetPointer());
            return new Texture(texturePointer);
        }

        public Renderer AddGroupedEntity(IGroupedRenderable entity)
        {
            _entityCollections.Add(entity);
            return this;
        }

        public Renderer AddEntity(IRenderable entity)
        {
            _entities.Add(entity);
            return this;
        }

        public Renderer AddAnimation(IAnimatable entity)
        {
            _animations.Add(entity);
            return this;
        }

        public Renderer AddDebugOverlay(Overlays.PolygonDebugOverlay overlay)
        {
            _debugOverlays.Add(overlay);
            return this;
        }

        private void RenderDebugOverlays()
        {
            foreach (var overlay in _debugOverlays)
            {
                overlay.RenderLines(this);
            }
        }

        public nint GetPointer() => _pointer;

        public int GetWidth()
        {
            int width;
            SDL.SDL_GetRendererOutputSize(this.GetPointer(), out width, out var _);
            return width;
        }
        public int GetHeight()
        {
            int height;
            SDL.SDL_GetRendererOutputSize(this.GetPointer(), out var _, out height);
            return height;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && !_disposed)
            {
                SDL.SDL_DestroyRenderer(this.GetPointer());
                _disposed = true;
            }
        }
    }
}
