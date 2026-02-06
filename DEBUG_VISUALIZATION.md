# Polygon Debug Visualization

## Overview
A debug overlay system has been added to visualize the polygon collision shapes in real-time as the game runs.

## Components Created

### 1. PolygonDebugOverlay
**Location:** `Source/Overlays/PolygonDebugOverlay.cs`

A debug visualization tool that renders polygon collision shapes on screen.

**Features:**
- Draws polygon edges as green lines
- Draws vertices as small 2x2 squares
- Can be toggled on/off
- Customizable line color
- Supports multiple actors

**Usage:**
```csharp
// Create the overlay (default green color)
var polygonDebug = new PolygonDebugOverlay();

// Or specify a custom color
var polygonDebug = new PolygonDebugOverlay(Color.Red);

// Add actors to visualize
polygonDebug.AddActor(sprite);

// Register with renderer
renderer.AddDebugOverlay(polygonDebug);

// Toggle on/off
polygonDebug.Toggle();
```

### 2. Renderer Extensions
**Location:** `Source/Renderers/Renderer.cs`

Added support for debug overlays in the rendering pipeline:

- `AddDebugOverlay()` - Register a polygon debug overlay
- `RenderDebugOverlays()` - Automatically called during Update()
- `GetDrawColor()` - Get current SDL draw color (for saving/restoring state)

### 3. Program Integration
**Location:** `Program.cs`

The main program now creates and registers the polygon debug overlay:

```csharp
var polygonDebug = new PolygonDebugOverlay(Color.Green).AddActor(sprite);
renderer.AddDebugOverlay(polygonDebug);
```

## What You'll See

When you run the game, you'll see:

1. **Green polygon outlines** drawn around the character
2. **Small green squares** at each vertex of the polygon
3. **Dynamic shape changes** as the character transitions between animations:
   - Idle: Narrower standing shape
   - Run: Wider running shape with legs spread
   - Jump: Extended arms creating wider silhouette

## Benefits

✅ **Visual Feedback** - See exactly what the collision system is detecting  
✅ **Debug Collisions** - Understand why collisions are or aren't happening  
✅ **Verify Accuracy** - Confirm polygons match sprite shapes  
✅ **Animation Testing** - Watch shapes change with animation states  

## Toggling the Overlay

To toggle the debug visualization on/off, you can add a key binding:

```csharp
// In your event listener
emitter.OnKeyDown(Key.F3, _ => {
    polygonDebug.Toggle();
});
```

## Performance

The debug overlay has minimal performance impact:
- Only draws when enabled
- Simple line rendering using SDL primitives
- No texture creation or complex operations
