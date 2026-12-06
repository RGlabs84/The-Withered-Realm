# The Withered Realm — Collaborative Development Roadmap

> **Last reviewed:** 6 December 2026. This is a living project checklist based on known planning and development reports. Only features verified in the playable mod are marked complete. Concept art, Meshy models and Blender assets **do not** count as an in-game implementation. Exact recipes and balance values still require sign-off.

## Legend

- [x] Implemented/tested in development according to available reports.
- [ ] Not implemented, incomplete, or awaiting additional verification.
- **Now:** priority for core development.
- **Parallel:** suitable for other contributors while creature programming proceeds.

## 01 — Biome foundations (mostly working)

- [x] Independent Weblands biome world generation
- [x] Custom environment and atmosphere initial pass
- [x] Dead trees, fallen logs, webs, skulls and environmental objects
- [x] Initial ruin, hut, tower and dolmen locations
- [x] Temporary roaming skeleton population
- [x] Initial custom Weblands configuration using suffixed YAML files
- [ ] Refine map colour/forest overlay and sky transitions
- [ ] Correct occasional floating roots/objects and ruin placement defects
- [ ] Cross-check multiple world seeds and existing-world behaviour
- [ ] Finalise permanent spawning and locations as custom creatures replace placeholders

## 02 — Duskwood harvesting (stable development baseline)

- [x] Duskwood tree, stump, falling logs and split logs
- [x] Tree/log destruction and harvest drop tables
- [x] Custom Duskwood item and inventory icon
- [x] Duskwood tree distribution and initial donor VFX clean-up
- [ ] Fine-tune root placement on uneven terrain
- [ ] Duskwood seeds, cultivator planting and growth
- [ ] Full donor Birch / multiplayer regression testing

## 03 — Root Troll (**NOW**)

- [x] Original model made
- [x] Skeleton research and initial compatible rig/weight painting
- [x] Stage 3 pose and clip validation pass
- [ ] Stage 4 animation-driven refinement, especially deep bends and difficult melee clips
- [ ] Prepare original distributable mesh; exclude recorded vanilla animations/skeleton exports
- [ ] Unity skinned mesh and runtime animation integration
- [ ] Register native-style creature prefab, AI, attack damage and hitboxes
- [ ] Configure movement, stagger, death/ragdoll and terrain interaction
- [ ] Add 0/1/2 star appearances, balanced size and stats
- [ ] Create/refine accurate creature trophy and Duskwood drops
- [ ] Implement rare biome spawning, complete in-game testing and multiplayer checks

## 04 — Gloam Ore / Gloamsteel (**NOW, parallel**)

- [ ] Review Meshy models, purple-veined charcoal ore, ingot, icons and texture rights
- [ ] Mineable ore vein/destruction and pickaxe requirement
- [ ] Ore drops and natural placement
- [ ] Gloamsteel item and Smelter conversion
- [ ] Iron-equivalent tier tuning and multiplayer testing

## 05 — Widowberries (**NOW, parallel**)

- [ ] Review Meshy bush model and edible berry icon
- [ ] Implement harvestable bush plus depleted appearance and regrowth
- [ ] Natural spawning and item registration
- [ ] Balance berry abundance and early food use
- [ ] Test taming-food and recipe uses

## 06 — Dusk Boar

- [ ] Review/optimise Dusk Boar mesh and textures
- [ ] Rig, animations, creature prefab, AI, stars and spawning
- [ ] Tamable/breedable system, suitable food and multiplayer synchronisation
- [ ] Increased **normal Boar Meat** drops
- [ ] New **Dusk Hide** resource, replacing leather scraps, and matching trophy
- [ ] Verify balance and farming economics

## 07 — Weblands Moth

- [ ] Review moth mesh and original artwork
- [ ] Rig/animate wings and flight; implement flying AI and spawning
- [ ] White web-spit projectile, **direct damage + Entangled slow**
- [ ] Web impact/trail VFX and player counterplay
- [ ] **Moth Dust** drop and matching trophy
- [ ] 0/1/2 stars and Wraith-equivalent balancing

## 08 — Small and Greater Spiders

- [ ] Review both creature models and textures
- [ ] Rig/animate movement, bites, poison and death
- [ ] Small Spider AI, stars and taming/breeding
- [ ] Greater Spider elite AI, stars and spawn rules (not tameable)
- [ ] Small Spider: **Spider Silk**, Spider Meat and trophy
- [ ] Greater Spider: **Spider Fangs**, Spider Meat, potential low-chance silk and trophy
- [ ] **No venom glands** and no ordinary spider egg drops
- [ ] Slaughtered tamed small spiders can yield silk; **no passive harvesting**
- [ ] Test combat and multiplayer

## 09 — Brood Husk

- [x] Creature concept/design selected
- [x] Original creature model reportedly made; source asset pending inventory/licence check
- [ ] Clean and optimise model, rig humanoid skeleton and validate animations
- [ ] Register undead creature, attacks, stars, trophy and death
- [ ] **Husk Essence** primary drop, optional Bone Fragments secondary
- [ ] Replace temporary roaming skeletons **in Weblands only**
- [ ] Populate ruins and abandoned villages; Skeleton-equivalent balance

## 10 — Weblands dungeons

- [ ] Study Valheim DungeonGenerator and compatible reusable cave geometry
- [ ] Build entrances, corridors, intersections, nesting and feeding rooms
- [ ] Build treasure rooms, Greater Spider lairs, forgotten shrines and dead ends
- [ ] Destructible web barriers and decorative tunnels
- [ ] **Spider Nests:** collect boss-summoning Spider Eggs; visible eggs disappear
- [ ] **Spider Cocoons:** collect Spider Silk (draft 3 silk per cocoon)
- [ ] Webbed treasure caches, dungeon enemies and loot tables
- [ ] Procedural connectivity, rare-room variation, multiplayer persistence

## 11 — Broodmother boss

- [ ] Finalise boss model, rig, animations and effects
- [ ] **Poisonous melee** attack
- [ ] **Web-spit ranged attack dealing damage and Entangled slowing**
- [ ] Additional boss attacks **not yet finalised; require creative approval**
- [ ] Boss altar and Vegvisir location discovery
- [ ] Summoning offering of **exactly 5 Spider Eggs** from dungeon nests
- [ ] Boss trophy and proposed **Chitin** reward, purpose TBD
- [ ] Custom Forsaken stone and power (final effect TBD)
- [ ] World persistence, single-player/multiplayer compatibility and Bonemass-tier tuning

## 12 — Duskwood building set (**PARALLEL**)

- [ ] Walls, partial walls, floors, roofs and doors
- [ ] Beams, posts, angled supports, simple unpatterned variants and decorative trim
- [ ] Stairs, gates and web-themed building/decorative pieces
- [ ] Optimise meshes, colliders, snap points and stability
- [ ] Icons, Hammer integration, costs and in-game testing

## 13 — Furniture and lighting (**PARALLEL**)

- [ ] Chest and wardrobe storage
- [ ] Chair, bench, table, throne and bed with boar throw
- [ ] Spiderweb rug, Dusk Boar hide rug and silk curtains
- [ ] Hanging lamp, wall light and **purple standing torch** using Husk Essence in intended recipe
- [ ] Comfort, crafting costs, storage, lighting/fuel and multiplayer
- [ ] Add purple lights to **Weblands-specific** ruins only, retain unlit examples

## 14 — Weapons and shields (**PARALLEL**)

- [ ] Gloamsteel sword, axe, mace and standard weapon variants
- [ ] Spider Fang spear, knife and dual fang weapon concept
- [ ] Straight-handled knives with curved fang blades
- [ ] Light round shield and heavy tower shield
- [ ] Models, icons, in-game holding alignment, attack animations
- [ ] Crafting / upgrades / Swamp-equivalent damage balance
- [ ] Review extra weapon classes before adopting scope

## 15 — Armour and capes (**PARALLEL**)

- [ ] Gloamsteel heavy helmet, torso and legs
- [ ] Spider Silk light helmet, torso and legs
- [ ] Dusk Hide/Boar-fur helmet, torso and legs
- [ ] Dusk Boar cape and Spider Silk cape
- [ ] Review additional concept-art armour variants without changing approved sets
- [ ] Player skeleton compatibility, skinning, visuals, icon and material pipeline
- [ ] Crafting, upgrades, defence and cape/set effects
- [ ] Intended **Entangled immunity** on Spider Silk cape; balance approval

## 16 — Magic and status effects

- [ ] Implement Entangled slow with predictable expiry, networking and VFX
- [ ] Implement Entangled immunity for mead/cape as intended
- [ ] **Staff of Entanglement:** white web projectile, Elemental Magic direction
- [ ] **Staff of the Brood:** allied spider summon, Blood Magic direction
- [ ] Prevent summon loot, egg farming, taming, breeding and exploits
- [ ] Eitr economy, skill scaling and low-tier balance

## 17 — Food and mead

- [ ] Raw Widowberries
- [ ] **Widowberry Glazed Boar** (normal Boar Meat, Widowberries, Honey)
- [ ] **Widowberry Pie** (concept; tier/recipe needs review)
- [ ] **Widowberry Preserve** (concept; tier/recipe needs review)
- [ ] **Raw Spider Meat → Cooked Spider Meat** at standard Cooking Station
- [ ] **Widowberry Eitr food** with Husk Essence + Moth Dust, regeneration concept
- [ ] **Web Resistance Mead** with Honey, Widowberries, Husk Essence + Moth Dust; Entangled immunity
- [ ] Finalise ingredients, recipes, stats, effect duration, icons, models and testing
- [ ] Ensure no late Plains ingredient silently blocks Swamp-tier alternative progression

## 18 — Lore, world enrichment and presentation

- [ ] Lore runestones and background for abandoned Weblands civilisation
- [ ] Abandoned villages, collapsed houses and wells inhabited by Brood Husks
- [ ] Spiderweb decoration and low-cost ambient purple fireflies
- [ ] Better dungeon/ruin loot and environmental storytelling
- [ ] Sound, effects, icons, visual consistency and weather polish

## 19 — Compatibility, testing and optimisation

- [ ] Distributable installation of safe `_weblands` YAML files without global overwrites
- [ ] Separate original assets and game dependency references, licence audit
- [ ] Build scripts, source dependencies and documentation
- [ ] Asset bundle performance, GPU textures, geometry and runtime instancing
- [ ] Dedicated server, multiplayer, new-world and existing-world checks
- [ ] Cross-mod compatibility and vanilla-regression tests
- [ ] Automated smoke-test and release packaging pipeline

## 20 — Community repository and release

- [x] Public GitHub repository created
- [x] Initial README, design/creature/food/boss documentation and contributor templates
- [ ] Audit and upload original C# source / Unity project / `.meta` files
- [ ] Audit and upload original Meshy models, concept renders, item icons and Blender sources
- [ ] Verify licence and per-asset rights, then add actual source-code MIT LICENSE file
- [ ] Create/expand useful GitHub Issues, triage and contributor ownership
- [ ] Confirm full local development setup and reproducible package builds
- [ ] Thunderstore-ready package, logo, changelog, versioned release and public testing

## How to choose work

**Most immediately useful technical work:** Root Troll animation/Unity integration, Gloam Ore mining/smelting, Widowberry harvesting.

**Useful parallel art work:** Brood Husk optimisation, Moth/spider rigs, furniture, Duskwood building pieces, icons, creature trophies, armour weights.

**Design approval needed:** final food stats/costs, additional boss attacks, Chitin reward, Forsaken power, additional equipment classes.

See the [design bible](docs/DESIGN_BIBLE.md) and [issue tracker](https://github.com/midgetalien/The-Withered-Realm/issues).