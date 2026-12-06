# Broodmother — boss specification

> **Concept and design intent. The boss is not implemented.** Avoid treating unapproved attack ideas or balance figures as final requirements.

## Identity

The **Broodmother** is the boss of the Weblands, intended as an **alternative Swamp-tier boss** broadly comparable to Bonemass. The encounter should feel like a Norse nightmare, an ancient spider presence ruling over a web-choked forgotten land.

## Agreed summoning and discovery

1. Find a Weblands dungeon.
2. Harvest **Spider Eggs** from interactive **Spider Nests**. Nests lose visible eggs when collected.
3. Locate a **Vegvisir** revealing the Broodmother's boss altar.
4. Offer **exactly five Spider Eggs** at the altar to summon the boss.

Ordinary spiders, tameable spiders and staff-summoned spiders **must never drop Spider Eggs**. Nests and cocoons are different interactables; cocoons are a silk source, not an egg source.

## Intended attack toolkit

| Attack | Design requirement | Status |
|---|---|---|
| **Poisonous melee attack** | Close-range boss melee inflicts poison damage/effect. Exact swing and timings TBD. | Agreed concept |
| **Web-spit ranged attack** | Projectile impacts for **direct damage** and applies the custom **Entangled** movement slow. Distinct, legible web visuals. | Agreed concept |
| Additional attacks / phases | Not yet settled. Proposals must be reviewed before modelling or implementation. | Open design decision |

**Important:** Do not invent an approved spider-summoning phase, shockwave, ground burst, arena mechanic or other signature move based on generic boss assumptions. These can be suggested in an issue for design approval, but are **not current agreed specifications**.

## Encounter implementation requirements

- Boss model, rig, animations, telegraphs, audio, poison and web VFX
- Reliable status effect application and expiry; player counterplay with Web Resistance Mead and the proposed Spider Silk Cape
- Aggro, pathing, terrain and arena interaction consistent with Valheim
- Boss altar, Vegvisir, location generation, sacrifice interaction and correct item consumption
- Multiplayer aggro, damage, latency and summoning synchronization
- Boss death cleanup, loot/trophy and achievement-style progression
- **Proposed Chitin resource:** a progression concept exists and its model/icon are being developed, but precise reward amount, recipes and purpose need agreement
- Boss trophy usable on a **new custom Forsaken stone** at the starting monument, without replacing or breaking vanilla stones
- Forsaken power unlock, selection, activation, cooldown and persistence in existing worlds/multiplayer
- Boss and Forsaken power tuned for Swamp-adjacent difficulty

### Forsaken power (proposal, not final)

An earlier idea combines resistance/immunity to Entangled, poison resistance and a small mobility benefit, using a typical Forsaken power duration/cooldown. This has **not** been finalised; treat as a decision needed before implementation.

## Contributor tasks

See [ROADMAP.md](../ROADMAP.md) and the corresponding GitHub issues. When proposing additional attacks, include combat readability, balance, animation effort and how poison/web resistance will matter.
