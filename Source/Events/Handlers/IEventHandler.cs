namespace WEngine_SDL.Source.Events.Handlers
{
    public interface IEventHandler<in TEvent>
    {
        void HandleEvent(TEvent options);
    }
}
