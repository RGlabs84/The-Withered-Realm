# Weblands C# plugin source

This is the original project source provided by the developer. It includes custom Duskwood resource and destructible-tree behaviour built against Valheim, Jötunn and BepInEx.

## Source layout

- `DuskwoodItems.cs`: Duskwood inventory item and visual
- `DuskwoodTrees.cs`: Duskwood tree, stump, falling log and split logs, harvest/drop behaviour
- `WeblandsPlugin.cs`: plugin entrypoint and embedded asset-bundle loading
- `Properties/AssemblyInfo.cs`: assembly metadata
- `Weblands.csproj`, `Weblands.slnx`: Visual Studio project and solution

## Not yet committed

- **`weblands_assets`**, an 11.3 MB Unity asset bundle supplied with the code: held for asset ownership and bundle content review before public publication. The project contains `<EmbeddedResource Include="weblands_assets" />`, so **the current checkout cannot compile a working mod until the approved bundle is placed beside `Weblands.csproj`**.
- **`References/`**: Valheim, Unity engine, Jötunn, Harmony and BepInEx dependency DLLs are third-party and must be obtained locally. The project contains local `References\*.dll` hint paths. We have not verified builds on another machine.
- No complete gameplay release or tested distribution ZIP is included here.

## Usage

Clone the repository, obtain required dependencies from their rightful publishers/your local Valheim installation, and supply an authorised asset bundle built from approved project-owned Unity assets. Do **not** commit proprietary DLLs, extracted game files or recorded vanilla animations.

The source reports `PluginVersion = "0.2.8"` even though a local packaged test build was identified as **v0.2.11**. Do not silently change the plugin version until a controlled new build/release.
