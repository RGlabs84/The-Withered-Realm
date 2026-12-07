# Duskwood 3D models

The 7 December 2026 owner upload `Models.zip` contains seven binary GLB models and their corresponding Unity glTFast importer `.meta` files.

**Seven `.glb.meta` files have been uploaded and verified byte-for-byte** against the ZIP. **The binary `.glb` files have NOT been uploaded** through the text-only GitHub connector. They need a direct binary Git transfer (GitHub Desktop with Git LFS setup) before this Unity project can resolve the models.

| GLB filename | Bytes | SHA-256 of original GLB |
|---|---:|---|
| `DuskWood.glb` | 8,627,176 | `e0426412231af0e7cbf46fb59dc10f8e64816d2285d94d477bbe3bc1d14abaad` |
| `DuskWoodLog.glb` | 14,114,652 | `33e1ba896efe8cbd0e8fce93cf919786ad776eb8b611af57767e07d31d06a0e0` |
| `DuskWoodshortlog.glb` | 7,769,444 | `8adf36f519a00dc0146d670c2ecbb2b8cbbca19636738739f9eeaaa0083fdc32` |
| `DuskWoodshortstump.glb` | 10,902,672 | `8985d73dcf9b6ebd37713c0bcddb94d8e5a37679e065b848d487f92d8f0d0cf3` |
| `DuskwoodStump_Refined.glb` | 16,497,188 | `26b53237b932c66c31a313039f470e4a835d1b8414321cab06da5698abb73659` |
| `DuskWoodTree.glb` | 16,441,428 | `de8e076fa70b98b5ca4028e51a7743b69328ca179ce27073418975270c8ba9c6` |
| `Duskwood_Bare_Refined.glb` | 16,000,804 | `1116eb35d0eff28b6831f83d129f950cb19242e0f0336291fc7420bb6ef8463d` |

These files use the importer script GUID `715df9372183c47e389bb6e19fbc3b52` installed by glTFast (see `unity/Packages/manifest.json`). The refined stump import report mentions `KHR_materials_specular`, an extension to check if it renders differently across import versions.

Do not add unpublished Root Troll development models to this directory without separate approval.
