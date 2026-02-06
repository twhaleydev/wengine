namespace WEngine_SDL.Source.Events.Models
{
    public class ResizeEvent
    {
        public int Width { get; private set; }
        public int Height { get; private set; }

        public ResizeEvent(int width, int height)
        {
            this.Width = width;
            this.Height = height;
        }
    }
}
