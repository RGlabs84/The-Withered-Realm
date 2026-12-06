# Foods, drinks and consumables

> **Design register — not implemented recipes.** Food names, intended roles and ingredients derive from project discussions. Numeric nutrition, quantities, durations, crafting stations and upgrades are **drafts** unless explicitly confirmed. Contributors must not present them as final in-game values.

## Food roster

| Item | Intended ingredients | Crafting approach | Intended purpose | Design status |
|---|---|---|---|---|
| **Widowberries** | Picked from Widowberry bushes | Harvest / eat raw | Basic forage berry and recipe base | Agreed resource; food stats TBD |
| **Widowberry Glazed Boar** | **Normal Boar Meat**, Widowberries, Honey | Cauldron / appropriate vanilla preparation | Stronger savoury Swamp-tier food | Agreed concept; proportions/stats draft |
| **Widowberry Pie** | Widowberries, flour, honey *(concept recipe)* | Cauldron preparation / Oven option to review | Stamina-oriented dessert | Concept art exists; recipe and tier fit **not approved** |
| **Widowberry Preserve** | Widowberries, Honey *(concept recipe)* | Cauldron | Berry preserve / stamina-oriented food | Concept; recipe/stats TBD |
| **Raw Spider Meat** | Loot from small or Greater Spiders | Item only | Input for cooked spider meat | Agreed creature resource |
| **Cooked Spider Meat** | Raw Spider Meat | **Standard Cooking Station**, no extra recipe | Simple early meat food | Agreed cooking approach; stats TBD |
| **Widowberry Eitr food** | Widowberries, **Husk Essence**, **Moth Dust** | Existing vanilla food station, to be selected | Early Eitr and increased Eitr regeneration | Agreed ingredient direction; exact mechanics/stats TBD |
| **Web Resistance Mead** | Honey, Widowberries, **Husk Essence**, **Moth Dust** | Mead base + Fermenter | Temporary **Entangled immunity** | Agreed ingredients/effect direction; duration and balance TBD |

### Provisional figures discussed — NOT final

The following are useful balancing *starting points*, not specifications that should be shipped without approval:

| Item | Previously floated quantities / stats |
|---|---|
| Widowberry Glazed Boar | 1 Boar Meat, 3 Widowberries, 1 Honey; draft 50 HP / 30 stamina, 25-minute duration, health regeneration 3 |
| Widowberry Pie | 5 Widowberries, 2 Barley Flour, 1 Honey; draft 25 HP / 60 stamina, 25-minute duration; **barley is Plains-tier and may violate our Swamp-adjacent tier goal** |
| Widowberry Preserve | 5 Widowberries, 2 Honey; draft 15 HP / 40 stamina, 20-minute duration |
| Cooked Spider Meat | Draft 35 HP / 15 stamina, 20-minute duration, health regeneration 2 |
| Widowberry Eitr food | 5 Widowberries, 2 Husk Essence, 2 Moth Dust; one draft floated 15 HP / 15 stamina / 35 Eitr and +50% Eitr regeneration; validate effects and tier |
| Web Resistance Mead | Draft base: 10 Honey, 5 Widowberries, 2 Husk Essence, 2 Moth Dust; draft effect duration 10 minutes |

**Do not treat visual infographics as authoritative for stats or recipes.** Some art sheets depict speculative values and were not separately approved. The gameplay implementation should wait for a single reviewed balance table.

## Mechanics and balance rules

- Normal Boar Meat, not a second custom meat type, is harvested from Dusk Boars.
- Spider Meat is a custom resource with a standard cooked counterpart, **not** a large suite of spider dishes.
- Entangled is a slowing status used by the Moth, Broodmother and potentially the web-spit magic staff.
- Spider Silk Cape is intended to offer persistent Entangled immunity; Web Resistance Mead offers a temporary alternative.
- Magical ingredients **Husk Essence and Moth Dust** are deliberately shared across mead, Eitr food and magic staves.
- Eitr should arrive in a balanced, restrained fashion suitable to alternative Swamp progression, without surpassing vanilla later-tier magic.
- Use existing crafting stations; final workstation levels must be chosen and documented.
- Icons and illustrative food models may already exist but are **not evidence of in-game item registration**.

## Open design decisions

1. Confirm final ingredient quantities, yields, nutrition, effect duration and crafting stations.
2. Decide whether Pie uses barley flour (later-tier) or a Swamp-accessible substitute; or move it deliberately to later-tier content.
3. Choose the Eitr regeneration mechanism and effect stacking.
4. Finalise Widowberry raw stats, spoil/regrowth and relative abundance.
5. Confirm which types of Entangled application the cape and mead block (status application only vs already-active slow).
6. Ensure fermented mead does not duplicate an existing Valheim effect incorrectly.

See [PROGRESSION.md](PROGRESSION.md) and [DESIGN_BIBLE.md](DESIGN_BIBLE.md).
