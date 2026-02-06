namespace WEngine_SDL.Source.Events
{
    public interface IEventPoller : IEventEmitter
    {
        void Poll();
    }
}
