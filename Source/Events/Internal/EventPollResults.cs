using WEngine_SDL.Source.Events.Models;

namespace WEngine_SDL.Source.Events.Internal
{
    internal class EventPollResults
    {
        public List<QuitEvent> QuitEvents { get; set; } = new List<QuitEvent>();
        public List<ResizeEvent> ResizeEvents { get; set; } = new List<ResizeEvent>();
        public List<KeyEvent> KeyDownEvents { get; set; } = new List<KeyEvent>();
        public List<KeyEvent> KeyUpEvents { get; set; } = new List<KeyEvent>();
        public List<MouseEvent> MouseEvents { get; set; } = new List<MouseEvent>();

        public bool IsEmpty => QuitEvents.Count == 0 && ResizeEvents.Count == 0 && KeyDownEvents.Count == 0 && KeyUpEvents.Count == 0 && MouseEvents.Count == 0;
    }
}
