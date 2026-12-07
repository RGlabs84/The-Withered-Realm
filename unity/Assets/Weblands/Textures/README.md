# Duskwood optimised textures

The owner's 7 December 2026 `Textures.zip` contains the twelve original PNG textures below, arranged as six albedo/normal pairs. **All twelve original `.png.meta` importer settings plus `Textures/Optimised.meta` have been uploaded and their Git object hashes verified against the ZIP**. All twelve original PNG binaries from `Textures.zip` were committed on 7 December 2026 and verified against the SHA-256 hashes below.

The texture PNGs must be transferred as original binaries to this directory via GitHub Desktop, preserving the filenames and GUID files. **Do not replace the PNGs with generated previews or recompressed versions.** Git LFS may track these PNGs according to the repository configuration; confirm LFS has been installed before adding them.

| Texture filename | Bytes | SHA-256 of original PNG |
|---|---:|---|
| `DuskwoodCutSurface_Albedo.png` | 283,465 | `ee898ee794fed28ae2ae1ca2f05fcd2f30b91cc7d388275b34536048319c7a4b` |
| `DuskwoodCutSurface_Normal.png` | 259,831 | `1155cecdc414411f7d00c8aa7dce178034101dcfca58bcb5d93a773c9bbb6550` |
| `DuskwoodLog_Albedo.png` | 1,867,342 | `9caf2bf128c518f8597648d760abb1a9d6f3f32ed5586fd304413e02d397b37f` |
| `DuskwoodLog_Normal.png` | 2,090,237 | `0dc1563bc42bb73e1edc8039fd12f3bf9fecd761dd1a129dd16f93d8d0364e3b` |
| `DuskwoodShortLog_Albedo.png` | 1,110,918 | `a6fcd5dc307de36d205e0cd236397619f200c475357faf524f0e8cd68ab824ba` |
| `DuskwoodShortLog_Normal.png` | 1,237,114 | `71c6130a7e1c9a5c53f80e16ad119c9fec84c63e33e13ba612828627b0fd0d99` |
| `DuskwoodStump_Albedo.png` | 1,543,691 | `73b0a9430e172bb092ad07c4fcc308a67c3e1663ef0d54b048ae3787c2961c47` |
| `DuskwoodStump_Normal.png` | 1,625,393 | `af7ee0e506b0dc042638618e9c2646b0e218cd16251cbf301352b8d5e7c3a571` |
| `DuskwoodTree_Albedo.png` | 6,845,135 | `145a8db3061c7d1a5267544f6f7e3cca5c21ca1216110988b06ba333e97d833f` |
| `DuskwoodTree_Normal.png` | 9,240,194 | `aaa216c8e960ba351298cf2c380f332bed3e6ddac8c8709046cb0c7603007e32` |
| `Duskwood_Albedo.png` | 336,652 | `0ec1c853bb5f767e8813f466b49e6e251a2162b2ae4c1d623ccae3d47a63b85a` |
| `Duskwood_Normal.png` | 376,174 | `e34220e3d2c50f4b2b4a0795bb36814d80d6c14c6e85e120bfb19d20b553fd17` |

Total original PNG bytes: 26,816,146. The Unity project uses these textures in six Duskwood materials. The `_Normal` maps are imported as normal textures, not colour textures. The original importer settings distinguish the maps; do not discard them.

These files do not include Root Troll assets.

## Verification of individual PNG uploads (7 December 2026)

The owner also supplied all 12 PNGs individually. A local pixel-by-pixel comparison against the archived `Textures.zip` originals confirmed **identical pixel data and dimensions for all twelve textures**. Four individual files (the CutSurface pair and Duskwood pair) are byte-for-byte identical; the other eight have different PNG byte encodings and file sizes, despite identical pixels.

For reproducibility, the SHA-256 hashes in the inventory above continue to refer to the **original files in `Textures.zip`**. The individual PNGs are visually equivalent but must not be mistaken for byte-identical versions. The committed PNGs are the **original `Textures.zip` files**, byte-for-byte matching the hashes above.

