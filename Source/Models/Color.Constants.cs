namespace WEngine_SDL.Source.Models
{
    public partial class Color
    {
        public static Color White => Rgb(0xFF, 0xFF, 0xFF);
        public static Color Black => Rgb(0x00, 0x00, 0x00);
        public static Color Red => Rgb(0xFF, 0x00, 0x00);
        public static Color Green => Rgb(0x00, 0xFF, 0x00);
        public static Color Blue => Rgb(0x00, 0x00, 0xFF);
        public static Color Yellow => Rgb(0xFF, 0xFF, 0x00);
        public static Color Magenta => Rgb(0xFF, 0x00, 0xFF);
        public static Color Cyan => Rgb(0x00, 0xFF, 0xFF);
        public static Color Transparent => Rgba(0xFF, 0xFF, 0xFF, 0x00);
    }
}
