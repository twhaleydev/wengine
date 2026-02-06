using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Textures;

namespace WEngine_SDL.Source.Fonts
{
    public class RenderedText
    {
        public RenderedText(string text, Font font, Color color)
        {
            this.Text = text;
            this.Font = font;
            this.Color = color;
        }

        public string Text { get; }
        public Font Font { get; }
        public Color Color { get; }
        public Texture? Texture { get; set; }
    }
}
