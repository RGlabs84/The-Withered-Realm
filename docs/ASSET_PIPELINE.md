# Art and asset contribution pipeline

**Important:** The developer has made numerous Meshy models, inventory icons, concept renders and Blender edits, including assets **not yet placed in game**. These will be reviewed and uploaded in a separately organised asset collection. **This repository does not yet contain that collection.**

## Pipeline states

1. **Concept only:** Approved concept art / multi-view reference or visual prototype.
2. **Meshy generated:** Original model export, materials, UVs and texture maps available.
3. **Blender reviewed:** Clean topology, corrected scale, origin, normals, UVs, decimation and potential split meshes.
4. **Rigged / animated:** For characters and wearable armour, vertex groups, skinning, compatible skeleton, deformation tests.
5. **Unity staged:** Imported meshes, textures, materials, icons, prefabs and original scripts, with `.meta` GUIDs preserved.
6. **Registered in mod:** Working prefab, code and recipes/spawns registered.
7. **In-game tested:** Gameplay function, visual check, 0/1/2 stars where relevant, multiplayer.
8. **Release ready:** Licensing, optimisations, error logs, compatibility and documentation complete.

Do not mark a model as implemented merely because a GLB/FBX or inventory icon exists.

## Suggested publication layout

```text
models/
  creatures/RootTroll/
  creatures/BroodHusk/
  creatures/Moth/
  creatures/SmallSpider/
  creatures/GreaterSpider/
  creatures/DuskBoar/
  creatures/Broodmother/
  resources/
  furniture/
  building/
  equipment/
art/
  concept/
  icons/
  renders/
unity/
src/
config/
```

These folders are **planned locations**, not a verified inventory of local files. Avoid uploading empty placeholder files for models that have not been checked.

## Mesh budgets

Suggested **triangle** budgets, not official Valheim restrictions:

| Asset | Indicative tris |
|---|---:|
| Inventory food and small resources | 300–1,000 |
| Spider Silk bundle | 750–1,000 |
| Small furniture | 750–1,500 |
| Ornate furniture / throne | 3,000–4,000 |
| Armour helmet | 1,500–3,000 |
| Armour torso | 2,500–5,000 |
| Armour leggings | 1,500–3,000 |
| Shields | 1,500–3,000 |
| Ordinary creatures and Brood Husk | 4,000–7,000 |
| Large creature / Root Troll | 5,000–8,000 |
| Broodmother | 10,000–15,000, subject to testing |

Vertex counts can differ substantially from roughly half the triangle count due to UV seams, hard edges and Unity import splits.

## Root Troll licensing and animation

The Root Troll has original modelling work and rigging/weight painting based on a vanilla Troll donor animation reference. Create **clean public asset exports** that contain only redistributable data. Never include ripped Valheim Unity projects, proprietary skeleton exports, recorded Troll animation clips, or game DLLs. A private development copy can retain references for comparison; contributors can locally reconstruct donor references from their own game installation. Audit whether an asset embeds protected skeleton or animation data before publishing it.

## Source and contributor workflow

- Keep approved original high-resolution `.blend` files where licensing and size permit, alongside game-ready exports.
- Keep separate model, texture, icon and concept art files so contributors can use them.
- Preserve authored `.meta` files in Unity, but exclude `Library/`, `Temp/`, `Logs/`, `.vs/`, `obj/`, `bin/`, and unrelated caches.
- Use Git LFS for large binary `.blend`, `.fbx`, `.glb`, `.png` and similar files when justified by actual repo size.
- Never upload entire mod manager profiles or extracted game references.
- Verify Meshy plans/terms and any third-party image/reference licensing **before public upload**.
- Track each asset's status and remaining tasks in GitHub Issues.

## Model-specific notes

- Brood Husk has already been modelled; focus future tasks on asset review, rigging, Unity import and creature implementation rather than asking for a new concept.
- Spider Silk bundle, Widowberry Bush, Gloam Ore Vein, Gloamsteel Ingot, weapons, armour and furniture have concept/asset work in progress; audit the owner's organised collection before deciding which particular files are missing.
- Duskwood base resource is implemented; creature and metal assets are not.
