// See https://aka.ms/new-console-template for more information

using WEngine_SDL.Samples.Sandbox;
using WEngine_SDL.Source;
using WEngine_SDL.Source.Events;
using WEngine_SDL.Source.Models;
using WEngine_SDL.Source.Overlays;
using WEngine_SDL.Source.Physics;
using WEngine_SDL.Source.Resources;

class Program
{
    static void Main(string[] args)
    {
        // ===== GAME CONFIGURATION =====
        const int TargetFps = 144;  // Change this to set the frame rate limit (e.g., 30, 60, 120, or 0 for unlimited)
        const string TweakerSettingsFile = "tweaker_settings.json";  // Path to save/load tweaker settings
        // =============================

        var debugStats = new DebugStatistics();
        var eventSystem = new EventManager();
        var physicsSystem = new PhysicsEnvironment();
        var freedomFont = new FreedomFont(fontSize: 24);
        var engineClock = new FpsTimer(fps: TargetFps)
        { 
            DebugStatistics = debugStats,
        };

        using var engine = Engine.Init(eventSystem, physicsSystem, engineClock, debugStats);
        using var window = engine.CreateWindow("Test Window");
        using var renderer = window.CreateRenderer(vsync: false);

        int width = renderer.GetWidth();
        int height = renderer.GetHeight();

        var background = new BackgroundTwo(width, height);
        var floor = new StoneFloor(width, height);

        var platformOne = new StoneFloor(Rect.From(Point.At(200, height - 150), 300, 300));

        var sprite = new MainCharacterOne(Point.At(50, 50), new Motion { DeltaY = 1 });

        var overlay = new DebugStatisticsOverlay(freedomFont, debugStats, sprite);
        var tweaker = new RuntimeTweaker(physicsSystem, sprite, freedomFont, TweakerSettingsFile);
        var polygonDebug = new PolygonDebugOverlay(Color.Green).AddActor(sprite);

        // Enable debug logging to diagnose oscillation issues
        physicsSystem.EnableDebugLogging(true);

        physicsSystem.AddFixture(sprite);
        physicsSystem.AddSolid(floor);
        physicsSystem.AddSolid(platformOne);

        renderer.SetDrawColor(Color.White);

        renderer.AddEntity(background);
        renderer.AddEntity(floor);
        renderer.AddEntity(platformOne);

        renderer.AddGroupedEntity(sprite);
        renderer.AddGroupedEntity(overlay);
        renderer.AddGroupedEntity(tweaker);

        renderer.AddAnimation(sprite);

        engine.AddEventListener(background);
        engine.AddEventListener(floor);
        engine.AddEventListener(sprite);
        engine.AddEventListener(overlay);
        engine.AddEventListener(tweaker);

        // Add polygon debug rendering (call after normal rendering)
        renderer.AddDebugOverlay(polygonDebug);

        engine.Run();
    }
}
