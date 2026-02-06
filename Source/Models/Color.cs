using SDL2;

namespace WEngine_SDL.Source.Models
{
    public partial class Color
    {
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }
        public byte A { get; set; }


        public static Color Rgb(byte r,  byte g, byte b) => Rgba(r, g, b, 0xFF);
        public static Color Rgba(byte r, byte g, byte b, byte a) => new Color
        {
            R = r,
            G = g,
            B = b,
            A = a
        };
        public static Color Hex(string hex)
        {
            hex = hex.Trim().TrimStart('#').ToUpper();

            var rgb = Convert.ToInt32(hex, 16);
            var red = (byte)((rgb >> 16) & 255);
            var green = (byte)((rgb >> 8) & 255);
            var blue = (byte)(rgb & 255);

            return Rgb(red, green, blue);
        }

        internal SDL.SDL_Color ToSdl()
        {
            SDL.SDL_Color color;
            color.r = this.R;
            color.g = this.G;
            color.b = this.B;
            color.a = this.A;

            return color;
        }
    }
}
