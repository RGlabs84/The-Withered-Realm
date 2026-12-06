# Asset licensing and redistribution review

**Status: audit required. The publication of an asset does not establish permission to redistribute underlying third-party material.**

| Asset group | Ownership / status | May publish? |
|---|---|---|
| Original project C# source | Project-authored; intended MIT | Yes after licence review |
| Original concept art, renders and icons | Source and rights must be checked | Pending review |
| Meshy-generated 3D models and textures | Verify user account terms and rights for each asset | Pending review |
| Original Blender modifications to project artwork | Verify no embedded third-party geometry/skeleton/clips | Pending review |
| Valheim-extracted textures/meshes/prefabs | Iron Gate/third-party proprietary | **Do not upload** |
| Recorded vanilla Troll animation clips | Iron Gate-derived | **Do not upload** |
| Extracted vanilla skeleton/ragdoll exports | Iron Gate-derived; separately audit any clean rig export | **Do not upload without permission** |
| Valheim/BepInEx/Jötunn/other dependency DLLs | Third-party | **Do not upload** absent permission |

The repository may link to external dependencies and document how a user with their own Valheim installation obtains them; it should not ship proprietary assets.

## Review checklist for each asset

- Author/source and date identified
- Original or third-party input references documented
- Meshy licence/plan usage reviewed where applicable
- Derivative content ownership examined
- Export checked for embedded vanilla bones, actions, textures, geometry and asset references
- Licence and attribution selected
- Large-file handling (Git LFS) assessed

**Default:** Hold an asset out of the public repository when its redistribution status is unclear. An MIT `LICENSE` file applies only to software owned and released by its rightsholders; it does not relicense third-party game data or all images automatically.
