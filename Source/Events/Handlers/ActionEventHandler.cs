namespace WEngine_SDL.Source.Events.Handlers
{
    internal class ActionEventHandler<TEvent> : IEventHandler<TEvent>
    {
        private readonly Action<TEvent> _action;

        public ActionEventHandler(Action<TEvent> action)
        {
            _action = action;
        }

        public void HandleEvent(TEvent options)
        {
            _action.Invoke(options);
        }
    }
}
