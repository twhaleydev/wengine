namespace WEngine_SDL.Source.Events.Models
{
    public class KeyEvent
    {
        public Key Key { get; private set; }

        public KeyEvent(Key key)
        {
            Key = key;
        }
    }
}
