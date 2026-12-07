# Duskwood prefabs — transfer status

Five Unity-authored Duskwood prefabs exist in the owner's uploaded `Prefabs.zip` (7 Dec 2026):

| Source prefab | Size | Intended role |
|---|---:|---|
| `Duskwood01_Weblands.prefab` | 4,988 bytes | Duskwood item visual |
| `DuskwoodLog_Weblands.prefab` | 5,011 bytes | Falling log visual |
| `DuskwoodShortLog_Weblands.prefab` | 5,022 bytes | Split log visual |
| `DuskwoodStump_Weblands.prefab` | 5,841 bytes | Cut stump visual |
| `DuskwoodTree_Weblands.prefab` | 6,201 bytes | Harvestable tree visual |

The corresponding `.prefab.meta` files **are already committed and have been verified against the uploaded ZIP**. Four other Weblands folder metadata files (`Animations.meta`, `AssetBundles.meta`, `Models.meta`, `Textures.meta`) supplied in `Weblands(1).zip` are committed and verified too.

**The actual five `.prefab` YAML files have not yet been committed.** A attempted text transfer could not be validated, so it was not published. Do not assume this folder contains a working Unity prefab collection until those files and their referenced GLB models and materials are imported with their original GUIDs.

The public repository intentionally excludes Root Troll rigging and animation experiments until approved for gameplay integration and redistribution.
