using WEngine_SDL.Source.Events.Handlers;
using WEngine_SDL.Source.Events.Models;

namespace WEngine_SDL.Source.Events
{
    public interface IEventEmitter
    {
        IEventEmitter OnMouseMove(Action<MouseEvent> handler);
        IEventEmitter OnMouseMove(IEventHandler<MouseEvent> handler);
        IEventEmitter OnQuit(Action<QuitEvent> handler);
        IEventEmitter OnQuit(IEventHandler<QuitEvent> handler);
        IEventEmitter OnResize(Action<ResizeEvent> handler);
        IEventEmitter OnResize(IEventHandler<ResizeEvent> handler);
        IEventEmitter OnKeyDown(Key key, Action<KeyEvent> handler);
        IEventEmitter OnKeyDown(Key key, IEventHandler<KeyEvent> handler);
        IEventEmitter OnKeyUp(Key key, Action<KeyEvent> handler);
        IEventEmitter OnKeyUp(Key key, IEventHandler<KeyEvent> handler);
    }
}
