# Creature roster, behaviour and drops

> **Status:** Concepts and intended implementations, **not a claim that each creature has been implemented.** Existing art or Meshy models may be ready even where Unity integration is outstanding. Numbers below are proposals unless stated otherwise.

## Creature progression and drops

| Creature | Role / comparison | Attacks / gameplay | Intended drops | Notes |
|---|---|---|---|---|
| Root Troll | Rare bruiser, analogous to Abomination | Heavy melee swipes and slams; vanilla Troll-compatible rig | **Duskwood**, matching trophy | Star visuals: no-star charcoal, one-star dark plum, two-star near-black vivid violet cracks |
| Dusk Boar | Stronger boar | Standard boar-style melee; tameable and breedable | **Normal Boar Meat (increased yield)**, **Dusk Hide instead of leather scraps**, trophy | Proposed normal meat quantity 2/4/8 by 0/1/2 star; verify |
| Weblands Moth | Flying ranged enemy, analogous to Wraith | **White web-spit projectile** inflicts direct damage + **Entangled** slow | **Moth Dust**, trophy | Floating/ranged combat; no fire/venom-gland identity |
| Small Spider | Common poisonous melee, analogous to Draugr | Bite and poison | **Spider Silk**, **Spider Meat**, trophy | Tameable and breedable; only killing produces silk, no passive harvesting |
| Greater Spider | Elite poisonous melee, analogous to Draugr Elite | Stronger bite/poison | **Spider Fangs**, **Spider Meat**, possible low-chance silk, trophy | Untameable |
| Brood Husk | Undead humanoid, analogous to Skeleton | Skeleton-tier close combat; exact loadout TBD | **Husk Essence**, possible Bone Fragments, trophy | Once-human drained husk without mummy wrappings; replaces temporary skeletons only in Weblands |
| Broodmother | Swamp-tier biome boss | **Poisonous melee** and **damage + Entangled web spit**; further moves TBD | Boss trophy; proposed Chitin progression reward | Summoned at altar with **five Spider Eggs** |

### Root Troll

- Model and artwork exist; initial rigging, donor skeleton positioning and animation tests have been performed.
- Stage 4 animation-driven weighting, clean redistributable export, Unity integration, creature AI, attacks, hitboxes, ragdoll, star variants, trophy refinement and in-game validation remain outstanding.
- Original bark plates should behave rigidly rather than rubbery. Preserve carved face, UVs and broad silhouette.
- **Do not redistribute** vanilla Troll skeleton exports, recorded animation clips, ragdoll prefabs or ripped Valheim reference Unity projects.
- **Drops (decided 7 Dec 2026):** Duskwood as a fixed amount per star — 8 at no stars, 12 at one star, 16 at two — not vanilla's per-star multiplication. This supersedes the 8–12 range discussed earlier. Also drops a Root Troll trophy at the donor's own chance, and coins at the donor's values. **No TrollHide:** Duskwood is the Root Troll's hide equivalent.
- **Faction:** `MistlandsMonsters`. Factions are hard-coded in Valheim and cannot be extended, so every Weblands creature uses this one rather than an invented value, so that Weblands creatures do not fight each other. The temporary skeletons are `Undead` and will fight Root Trolls until Brood Husks replace them.
- **Defeat key:** sets its own `defeated_roottroll_weblands`, never the vanilla `defeated_troll`, which would unlock vanilla troll raids. The key is recorded from the first release so that Root Troll raids can be built on it later.

### Dusk Boar

A robust Weblands boar whose **hide is a new resource** for fur armour and furnishings. No leather-scrap drop. Intended to be tameable/breedable with Widowberries considered as food. More meat than an ordinary boar. Drop rates and star multipliers need gameplay testing.

### Moth

The Moth is a ranged spitter that evokes a Valheim Growth's tar attack but uses **white webbing** rather than tar. The projectile deals damage and causes a temporary **Entangled** movement slow. Create a clearly readable white impact and trailing web VFX, not purple poison gas. Its unique resource is **Moth Dust**, intended for Web Resistance Mead, staves, a magic food and Spider Silk Cape crafting. Tune damage/slow/duration against Wraith-tier combat; avoid permanent movement lock.

### Small Spider and Greater Spider

Both should be poisonous melee enemies and produce Spider Meat. Small spiders provide farmable silk when slaughtered after taming/breeding; Greater Spiders are hostile elite predators producing Spider Fangs and possibly some additional silk. No venom glands. Spider Eggs come **only from dungeon nests**, not from ordinary spiders, tamed spiders or summoned allies.

**Summoned allied spiders:** No drops, no trophy, no eggs, cannot be tamed or bred; verify multiplayer ownership/friendly fire and exploit prevention.

### Brood Husk

A humanoid undead survivor of the lost Weblands people: hollowed, desiccated, spider-infested and **not wrapped like a mummy**. A creature model has reportedly been made, but integration is not complete. Target Skeleton-equivalent difficulty, potential reused humanoid skeleton and animations, and possible ruins/village patrols. Drop **Husk Essence** as the primary unique magical ingredient and potentially standard Bone Fragments; **not Spider Silk**. Trophy must match carved/actual creature features.

### Stars and balance

Use Valheim's normal 0/1/2-star system where practical. Proposed broad stat scaling: 0/1/2 stars approximately HP ×1/×2/×3 and damage ×1/×1.5/×2, **subject to vanilla verification**. Prefer one model with level-based colour and size variations rather than separate bespoke rigs. Never assume appearance scaling is already programmed.

**Unique resource drops use fixed amounts per star, not vanilla multiplication.** Vanilla doubles a creature's drop amounts as stars rise, which inflates Weblands resources far too quickly. Each creature instead states an explicit amount for 0, 1 and 2 stars (the Root Troll's Duskwood is 8 / 12 / 16). Valheim's `CharacterDrop` cannot express this on its own, so it is applied by the mod rather than by drop-table settings.

**Every Weblands creature uses the `MistlandsMonsters` faction.** Valheim's factions are a hard-coded enum that a mod cannot extend, and creatures of different factions attack each other. Using one existing faction across the biome keeps Weblands creatures from fighting one another without inventing an enum value the game does not know. The temporary vanilla skeletons are `Undead` and are an exception until Brood Husks replace them.

**Weblands creatures never set a vanilla defeat key.** A defeat key unlocks vanilla progression and raid events, so each creature that needs one sets its own `defeated_<creature>_weblands`. These keys are written into the world save permanently, so the name is settled before a creature ships.

## Required creature acceptance checklist

- Original source asset and documented licence; game-ready mesh/texture optimisation
- Appropriate skeleton, skinning, animations and attack-event timings
- Working native-style prefab registration and ZNetView
- Spawn rules, attack and AI, hitboxes, collision, stagger, ragdoll/death
- Correct drops, star behaviour, icon/trophy
- Dedicated server and multiplayer tests
- Logs clean of errors, vanilla creature behaviour unaffected
