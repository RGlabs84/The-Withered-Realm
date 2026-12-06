# Design Bible — The Withered Realm

> **Pre-alpha working design.** This document distinguishes confirmed design direction, proposed implementation details, and decisions still outstanding. No unverified mechanics or placeholder numerical values should be mistaken for implemented features.

## Identity and tone

- **Public project name:** The Withered Realm.
- **Biome name and internal prefix:** Weblands. Preserve `_weblands` configuration suffixes, prefab identifiers and save compatibility even if the public project branding changes.
- **Atmosphere:** Old unused Mistlands inspiration, dark Norse folklore, twisted dead woodland, spiderwebs, purple dusk, charcoal, bone, abandoned settlements and a sense of lost civilisation.
- **Colour direction:** Purple is the signature colour. Avoid blue-heavy visuals. Ore is charcoal/black with purple veins. Tree foliage (when applicable) is purple.
- **Visual target:** Recognisably Valheim: chunky, relatively low-poly and rugged, not sleek high-fantasy or overly modern.
- **Progression:** An **alternative Swamp-tier route**, with Gloamsteel aligned broadly to iron, Broodmother broadly aligned to Bonemass, and enemies comparable to their Swamp counterparts. Do not inadvertently make this a later Mistlands/Eitr replacement.
- **Crafting:** Reuse vanilla stations (Workbench, Forge, Cauldron, Cooking Station, Smelter, Fermenter, Mead Ketill, Cultivator, Hammer) rather than inventing a new mandatory crafting station.
- **Names:** Prefer straightforward material-based equipment names (e.g. Gloamsteel Sword, Gloamsteel Axe, Spider Fang Spear). Staves can have descriptive titles.
- **Compatibility:** Do not overwrite vanilla biome or world defaults globally; preserve existing worlds, vanilla creature gameplay, multiplayer synchronisation and other mods where possible.

## Confirmed resource and item families

Duskwood; Gloam Ore; Gloamsteel Ingot; Widowberries; Dusk Hide; Spider Silk; Spider Fangs; Spider Meat (raw and cooked); Moth Dust; Husk Essence; Spider Eggs (boss-summoning item, acquired from dungeon nests); and a proposed Broodmother Chitin reward that still needs gameplay specification.

No venom glands: the project explicitly chose not to add these.

### Resource provenance

| Resource | Source / intended role |
|---|---|
| Duskwood | Harvestable Duskwood trees and, later, Root Troll drops |
| Gloam Ore | Mineable dark ore vein with purple streaks |
| Gloamsteel | Smelt Gloam Ore; iron-equivalent crafting material |
| Widowberries | Pickable regrowing bushes, plus food/creature taming uses |
| Dusk Hide | Dusk Boar, **instead of** leather scraps |
| Spider Silk | Small spiders and dungeon cocoons; also nests as previously discussed (see dungeon design review) |
| Spider Fangs | Greater spiders |
| Spider Meat | Small and Greater spiders; cookable at standard Cooking Station |
| Moth Dust | Ranged Weblands Moth |
| Husk Essence | Brood Husk; magical component, purple torches and food |
| Spider Eggs | Dungeon Spider Nests, for Broodmother summoning only; not farmed or dropped by spiders |
| Chitin | Proposed Broodmother progression reward; form and use TBD |

## Creature roster

- **Root Troll:** Rare bruiser / Abomination analogue. Dark bark armour and purple accents; donor vanilla Troll skeleton and animations accessed at runtime, not shipped.
- **Dusk Boar:** Hardier boar, tameable and breedable; yields more normal Boar Meat and Dusk Hide.
- **Weblands Moth:** Ranged floating attacker / Wraith analogue; spits a **white sticky web projectile**, dealing damage and imposing the custom **Entangled** slowing status.
- **Small Spider:** Primary spider enemy / Draugr analogue; poisonous melee; tameable and breedable for Spider Silk farming through slaughter, **not** passive collection.
- **Greater Spider:** Elite spider / Draugr Elite analogue; poisonous melee; untameable; Spider Fangs and potential silk drop.
- **Brood Husk:** Desiccated, unwrapped undead humanoid, resembling residents drained and overtaken by spiders; Skeleton analogue; Husk Essence and potentially Bone Fragments. Replaces **only Weblands** temporary roaming skeletons.
- **Broodmother:** Biome boss / Bonemass analogue; poisonous melee plus damaging slowing web spit. Further attack pattern details are not finalised.

Create 0/1/2-star level variants and matching trophies, subject to gameplay and visual review.

## Dungeons and ruins

Abandoned villages, collapsed homes, wells, runestones, ruined towers, ancient woodland and spider-web-enclosed caves. Dungeon rooms to include entrances, passages/junctions, nesting/feeding chambers, treasure, Greater Spider lairs, forgotten shrines and dead ends. Use Valheim dungeon-generation systems where feasible. Destructible web barriers block routes.

**Spider Nests** are dungeon interactables producing Spider Eggs for the boss altar; eggs are removed visually when harvested. **Spider Cocoons** are distinct harvestable silk sources, with an intended yield of 3 silk (provisional). Webbed Caches contain dungeon treasure.

Vegvisir points to Broodmother altar; altar sacrifice is **exactly five Spider Eggs**. Boss trophy and new Forsaken power require integration with starting stones, including multiplayer persistence.

## Equipment and building

- Heavy Gloamsteel armour, light Spider Silk armour, and a full Dusk Hide/Boar-fur armour set: helmet, torso, leggings.
- Dusk Boar cape and Spider Silk cape. Spider Silk cape intended to give Entangled immunity; verify balance.
- Gloamsteel weapon spread, Spider Fang spear/knife, dual-fang weapon variants, light round shield and heavy tower shield. **Straight knife handles**, curved fang blades; avoid bent handles.
- Duskwood building pieces (walls, floors, roofs, beams, posts, trim, doors etc.). Simple unpatterned structural beams where requested.
- Furniture: chest, chair, table, bench, bed with boar hide throw, throne, wardrobe, spiderweb rug, boar skin rug, curtains, purple lamps and torch. **No shelf**.
- Purple standing torch: later design replaced an iron-only proposal with **Husk Essence**; final recipe is provisional and should not force an unavailable resource too early.

## Magic and consumables

- Entangled: direct-damage projectile application, slowing movement; a cape and temporary mead immunity are intended. Ensure effects and resistances are well-defined.
- **Staff of Entanglement:** White web projectile; Elemental Magic intended.
- **Staff of the Brood:** Summons allied spiders; Blood Magic intended; summons give **no loot, eggs, taming or breeding**.
- Moth Dust and Husk Essence form a paired magical resource system across staves, mead and an Eitr food. Keep early Eitr balanced.
- Core foods: Widowberries, Widowberry Glazed Boar, Widowberry Pie, Widowberry Preserve, Cooked Spider Meat, Widowberry Eitr food, and Web Resistance Mead. See [FOOD_AND_MEAD.md](FOOD_AND_MEAD.md).

## Development principles

Design references and pre-existing meshes are **not proof of playable implementation**. Track concept art, Meshy model, Blender-cleaned model, UV/textures, rig/animations, Unity integration, C# registration, game test, balance and release as separate milestones. Never upload extracted vanilla proprietary meshes, skeletons, animation recordings or game DLLs. Asset licensing must be audited individually.

See [CREATURES.md](CREATURES.md), [BROODMOTHER.md](BROODMOTHER.md), [FOOD_AND_MEAD.md](FOOD_AND_MEAD.md), [PROGRESSION.md](PROGRESSION.md) and [ASSET_PIPELINE.md](ASSET_PIPELINE.md).
