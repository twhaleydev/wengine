namespace WEngine_SDL.Source.Fonts
{
    public abstract class Font
    {
        protected Font(int fontSize)
        {
            this.FontSize = fontSize;
        }

        public abstract string Path { get; }
        public int FontSize { get; }
    }
}
