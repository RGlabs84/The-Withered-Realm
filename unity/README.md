# Unity authoring project — Weblands

The owner supplied a Unity project archive (`unity.zip`) on 7 December 2026 for review.

**Local project name:** `WeblandAssets`  
**Unity editor:** `6000.0.85f2`  
**glTF importer:** `com.unity.cloud.gltfast` version `6.21.0`

## Reviewed source archive

- `unity/Assets/Weblands/Models/`: 7 project-authored Duskwood GLB exports
- `unity/Assets/Weblands/Textures/Optimised/`: 12 Duskwood albedo/normal PNGs
- `unity/Assets/Weblands/Materials/`: 6 Duskwood materials
- `unity/Assets/Weblands/Prefabs/`: 5 Duskwood prefab wrappers
- `unity/Assets/Weblands/Icons/`: Duskwood inventory icon
- `unity/Assets/Weblands/Scripts/Editor/`: 3 Unity editor tools for bundle building, asset analysis and texture optimisation
- `unity/Assets/Scenes/`: sample scene
- `unity/Packages/`: Unity package manifest and lock
- `unity/ProjectSettings/`: project settings
- `unity/AssetBundles/`: build outputs including `weblands_assets`

The ZIP contained **133 entries**, approximately **130 MB uncompressed**, with GLBs 7–16.5 MB, tree textures up to 9.2 MB and the game-ready asset bundle around 11.3 MB.

## Current publication status

**Uploaded and verified from the owner's smaller ZIPs:** `unity/Packages/manifest.json`, `unity/Packages/packages-lock.json`, and `unity/ProjectSettings/ProjectVersion.txt` (Unity editor `6000.0.85f2`). The rest of `ProjectSettings` is being held for safe import and organisation-identifier review; its original files remain in the owner-provided ZIP.

The source archive was inspected, but **its binary models, textures, prefabs and complete `.meta` GUID set are not committed here yet**. The GitHub connection used to author documentation cannot safely perform this entire binary file/Unity metadata transfer in one operation.

**Do not treat this folder as a complete reconstructible Unity project until the original files have been imported and checked.** To transfer, clone the repository in GitHub Desktop and copy the extracted `unity/Assets`, `unity/Packages` and `unity/ProjectSettings` folders into the clone, retaining the exact relative file layout and every `.meta` file. Use Git LFS according to `.gitattributes`, confirm rights to original GLBs/textures and review the compiled `unity/AssetBundles` files before publishing.

The project-authoring assets contain Duskwood objects only; **Root Troll work is intentionally excluded** pending playable integration and a clean asset-rights audit.

## Building the asset bundle

Unity menu: `Weblands > Build AssetBundles`. Output directory `AssetBundles/` at the project root; the editor script targets Windows 64-bit and chunk-based compression. Built bundles should be checked against published project-authored assets and should not include ripped game files. The C# project embeds `weblands_assets` as a build resource.

### Review checklist

- Confirm project GUIDs are preserved after import into Unity 6000.0.85f2
- Confirm all 5 Duskwood prefabs resolve imported materials, models and texture paths
- Confirm `com.unity.cloud.gltfast` package imports GLBs correctly
- Inspect asset bundle contents for only original assets
- Confirm visual result and tree/log harvesting in a local Valheim test world
- Keep proprietary game assemblies and recorded vanilla animation references outside repository
