# LearnOpenGL

A collection of C# / OpenTK projects demonstrating 3D transformations, coordinate systems, shaders, and 3D mesh/heightmap rendering with OpenGL.

## Projects

| Project | Type | OpenGL Version | Description |
| --- | --- | --- | --- |
| **`OpenGLUtilities`** | Class Library | OpenGL 3.3+ | Reusable 3D math and scene helpers: `Camera`, `EulerAngles`, `Volume`, `Cube`, `ExtensionGL`, and composable 3D transforms (`Transform3D`, `TranslateTransform3D`, `ScaleTransform3D`, `QuaternionRotateTransform3D`, `Transform3DGroup`). |
| **`CoordinateSystem`** | WinForms (`GLControl`) | OpenGL 3.3 Core | Interactive 3D cube viewer demonstrating model/view/projection matrices and mouse-driven rotate, scale, and translate transforms using `OpenGLUtilities`. |
| **`Render3DObject`** | OpenTK `GameWindow` | OpenGL 4.0 Core | First-person 3D viewer supporting heightmap meshes (`queen.png` / `heightmap.png`) with an automatic fallback to a solid cube when heightmap images are not present. |

## Prerequisites

- **Windows** with **.NET Framework 4.5.2** (or newer)
- **Visual Studio** (or Build Tools with MSBuild)
- GPU / driver supporting **OpenGL 3.3+** (`CoordinateSystem`) and **OpenGL 4.0+** (`Render3DObject`)
- NuGet packages (restored automatically):
  - `OpenTK` 3.0.1
  - `OpenTK.GLControl` 3.0.1

## Building & Running

### Visual Studio
1. Open `LearnOpenGL.sln` in Visual Studio.
2. Restore NuGet packages if prompted.
3. Set either **`CoordinateSystem`** or **`Render3DObject`** as the Startup Project and press **F5**.

### Command Line (MSBuild)
```powershell
msbuild LearnOpenGL.sln -t:Restore -p:RestorePackagesConfig=true
msbuild LearnOpenGL.sln -t:Rebuild -p:Configuration=Debug
```

Built executables will be located at:
- `CoordinateSystem\bin\Debug\CoordinateSystem.exe`
- `Render3DObject\bin\Debug\Render3DObject.exe`

## Controls

### `CoordinateSystem`
- **Left-drag**: Rotate object
- **Hold `Ctrl` + Left-drag**: Translate object on its view-aligned plane
- **Hold `Shift` + Left-drag (vertical)**: Scale object

### `Render3DObject`
- **Mouse move**: Look around (first-person camera)
- **`W` / `S`**: Move forward / backward
- **`A` / `D`**: Strafe left / right
- **`Q` / `E`**: Move up / down
- **`T` / `G`**: Rotate object pitch (+/-)
- **`U` / `J`**: Rotate object yaw (+/-)
- **`Y` / `H`**: Rotate object roll (+/-)
- **`F` / `N`**: Fullscreen / Normal window mode
- **`Esc`**: Exit

> **Optional Heightmaps:** Place a `queen.png` or `heightmap.png` image in `Render3DObject`'s working directory (e.g., `Render3DObject\bin\Debug\`) to render it as a 3D heightmap mesh. If neither file is found, `Render3DObject` falls back to rendering a solid cube.

## Project Structure

```text
LearnOpenGL/
├── LearnOpenGL.sln
├── OpenGLUtilities/          # Shared OpenGL & 3D transform library
│   ├── Camera.cs
│   ├── Cube.cs
│   ├── EulerAngles.cs
│   ├── ExtensionGL.cs
│   ├── QuaternionRotateTransform3D.cs
│   ├── ScaleTransform3D.cs
│   ├── Transform3D.cs
│   ├── Transform3DGroup.cs
│   ├── TranslateTransform3D.cs
│   └── Volume.cs
├── CoordinateSystem/         # WinForms GLControl interactive 3D transform demo
│   ├── MainForm.cs
│   ├── ChangeMode.cs
│   ├── Icons/
│   └── Shaders/
│       ├── vs.glsl
│       └── fs.glsl
└── Render3DObject/           # OpenTK GameWindow 3D object & heightmap viewer
    ├── Program.cs
    └── Components/
        ├── Camera.cs
        ├── EulerAngles.cs
        ├── MainWindow.cs
        ├── RenderObject.cs
        ├── ShapeFactory.cs
        ├── Surface.cs
        └── Vertex.cs
```
