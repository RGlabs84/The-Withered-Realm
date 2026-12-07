# The Withered Realm

**An open-source Valheim biome expansion — the Weblands.**

> **Status:** Pre-alpha / active development. Documentation captures our current design direction; most content is not yet available as a playable release.

The Weblands reimagines the atmosphere of Valheim's original unused Mistlands: dead and ancient woodland, spreading spiderwebs, purple twilight, forgotten Norse ruins, and creatures caught between nature and the supernatural. **The Withered Realm** is the mod title; **Weblands** is the biome and remains the identifier used internally in code and configuration.

Our ambition is an **alternative Swamp-tier progression route**, with Gloamsteel as an iron-equivalent material, rather than a replacement for Mistlands progression.

## Current progress

- **Implemented and tested in development:** Independent biome generation with dead trees, webs, skulls, ambient generation and ruins; Duskwood trees, logs, stumps, drops, and Duskwood resource item.
- **In development:** Root Troll — original model, rigging and animation validation work; not yet integrated as a complete in-game creature.
- **Planned:** Gloam Ore and Gloamsteel, Widowberries, Dusk Boars, Moths, Spiders, Brood Husks, dungeons, Broodmother, recipes, weapons, armour, furniture, and more.

See [ROADMAP.md](ROADMAP.md) for the complete feature checklist and [docs/DESIGN_BIBLE.md](docs/DESIGN_BIBLE.md) for the gameplay direction. More specific design notes live in [docs/CREATURES.md](docs/CREATURES.md), [docs/FOOD_AND_MEAD.md](docs/FOOD_AND_MEAD.md), [docs/BROODMOTHER.md](docs/BROODMOTHER.md), and [docs/PROGRESSION.md](docs/PROGRESSION.md).

## Installation and required dependencies

**Important:** A full playable GitHub release has not yet been uploaded. When a tested package is available, players will need **BepInEx, Jötunn and Expand World Data**. They must also enable **seven** EWD data categories in their local config; otherwise the biome, locations, vegetation or spawns may be missing. See [Installation and Requirements](docs/INSTALLATION.md) for the exact versions used during development, required YAML paths, and the seven `On` settings.

## Join the project

We welcome help with C#, Unity, asset bundles, Blender modelling, rigging, textures, environment and dungeon design, testing, balancing, documentation and concept art. Check [GitHub Issues](https://github.com/midgetalien/The-Withered-Realm/issues), read [CONTRIBUTING.md](CONTRIBUTING.md), and discuss scope before making major design changes.

**Asset status:** The original C# plugin source is uploaded; the required original Unity asset bundle is withheld pending asset review. The developer is organising a library of original Meshy models, renders, icons and concept art. These are **not uploaded yet**. Some finished models have not been integrated into the game. See [docs/ASSET_PIPELINE.md](docs/ASSET_PIPELINE.md) and [ASSET_LICENSES.md](ASSET_LICENSES.md).

## Development stack

Valheim on PC; C# / BepInEx / Jötunn; Expand World / Expand World Data; Unity asset bundles; Blender; Meshy for asset generation. The original C# source is now available in [src/Weblands](src/Weblands), but the Unity project and licensed asset bundle remain to be uploaded and verified. Exact compatible versions and local installation procedures are not yet independently verified.

No vanilla game files, ripped assets, proprietary DLLs or recorded vanilla animation clips should be redistributed in this repository.

## Licence

Original source code is intended to be MIT-licensed. **An MIT licence does not automatically cover imported, generated or third-party art assets.** Redistribution rights for each asset must be verified and listed in [ASSET_LICENSES.md](ASSET_LICENSES.md) before publication. The repository includes an MIT licence for original software; individual art and third-party materials remain subject to the separate asset-rights review.

This is a fan-made community project and is not affiliated with or endorsed by Iron Gate or Coffee Stain Publishing.
