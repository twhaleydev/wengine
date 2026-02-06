# SDL2 Setup & Dependencies

WEngine is built on top of SDL2 (Simple DirectMedia Layer), a cross-platform development library for rendering, input, and multimedia.

## Required Dependencies

### Core Libraries
- **SDL2**: Core graphics and input library
- **SDL2_image**: Image loading support (PNG, JPG, BMP, etc.)
- **SDL2_ttf**: TrueType font rendering support

### Supported Platforms
- **Windows x86/x64** (primary target)
- Linux x64 (bindings available, untested)
- macOS (bindings available, untested)

## Installation

### Windows (Automated)
SDL2 native DLLs are included in the repository:
- `SDL2.dll` - Core library
- `SDL2_image.dll` - Image loading
- `SDL2_ttf.dll` - Font rendering
- Supporting libraries: `libpng`, `zlib`, `freetype`, etc.

These are automatically copied to `bin/Debug/net8.0/` during build.

### Windows (Manual Setup)
If DLLs are missing, download from:
1. SDL2: https://github.com/libsdl-org/SDL/releases
2. SDL2_image: https://github.com/libsdl-org/SDL_image/releases
3. SDL2_ttf: https://github.com/libsdl-org/SDL_ttf/releases

Place DLLs in the project output directory or system PATH.

### Linux
```bash
sudo apt-get install libsdl2-2.0-0 libsdl2-image-2.0-0 libsdl2-ttf-2.0-0
```

### macOS
```bash
brew install sdl2 sdl2_image sdl2_ttf
```

## Architecture

WEngine provides a managed wrapper over SDL2 P/Invoke bindings (`SDL2.cs`, `SDL2_image.cs`, `SDL2_ttf.cs`).

### Core Module Structure
- **Engine.cs**: Main lifecycle manager and facade
- **Windows/Window.cs**: Window creation and rendering management
- **Renderers/Renderer.cs**: Drawing commands and texture management
- **Physics/PhysicsEnvironment.cs**: AABB collision detection and gravity simulation
- **Events/EventManager.cs**: Input polling and event distribution
- **Surfaces**: Raw SDL surface abstraction
- **Textures**: GPU texture representation
- **Fonts**: TTF font loading and rendering

### Thread Safety
⚠️ **Important**: SDL2 rendering operations are **not thread-safe**. All rendering must occur on the same thread that created the renderer. The engine enforces single-threaded rendering in `Window.Update()`.

## Version Compatibility

Tested with:
- .NET 8.0
- SDL2 2.x (2.24+)
- SDL2_image 2.x
- SDL2_ttf 2.x

## Troubleshooting

### "DLL not found" errors
- Ensure SDL DLLs are in the same directory as the executable
- Check Windows PATH environment variable
- On Linux/macOS, ensure libraries are installed via package manager

### Font rendering fails
- Verify TTF font files exist and are readable
- Check font path is relative to executable or use absolute paths
- TTF_OpenFont returns null on failure (caught as SurfaceLoadException)

### Performance issues
- SDL2 requires single-threaded rendering (see Thread Safety above)
- Use GPU acceleration flags in Renderer creation
- Consider implementing sprite batching for large numbers of objects

## Building from Source

To rebuild SDL2 bindings:
1. Download SDL2 source
2. Use the pre-generated P/Invoke declarations in `SDL2/*.cs`
3. Link against SDL2 development libraries

Most users should use the pre-built bindings and DLLs included in the repository.
