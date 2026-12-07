# Changelog

## 0.2.12 — pre-alpha

### Fixed
- Duskwood prefabs are now registered before their models are applied, so a missing or broken asset can no longer leave a world without them. Previously one failure anywhere in registration meant none of the four Duskwood world prefabs registered, and a server then deleted every saved Duskwood tree, log and stump permanently. A visual failure now costs appearance only: the prefab stays registered with its Birch or Wood donor look (#28).
- The Duskwood item registers even when its model or icon is missing, so a failure there no longer takes the trees down with it (#28).
- The plugin no longer stops loading when its asset bundle fails to load (#28).

### Documentation
- Expand World Data install notes: keeping the base spawn file, the first start with `Spawn data = On`, vegetation in already-explored worlds, and installing Weblands on the server too (#23).
- Recorded that a Valheim update Jötunn has not caught up with can delete saved Weblands objects, and that worlds should be backed up before updating (#22).
- Recorded the Root Troll's drops, faction and defeat key, and the project-wide creature rules behind them (#1, #26).
- Recorded the asset details a rebuild must never change: prefab names, `MineRock` hit-area indices and Unity `.meta` GUIDs (#27).

## Unreleased — pre-alpha

### Repository
- Public project documentation and collaboration structure created.
- Roadmap and design bible established, with dedicated notes for creature drops, Broodmother, foods/mead, progression and asset pipeline.
- Source and original asset library pending local audit and upload.

### Previously tested development progress (not yet published as repository source)
- Independent Weblands biome world generation and early environment/ruin dressing.
- Duskwood harvesting systems, item, logs, stump and world distribution in a local development build (reported stable as v0.2.11).
- Root Troll original model rigging, weighting and preliminary animation validation work; no complete in-game creature yet.

The above bullets describe known *local development* work. They are not tagged GitHub releases and must not be mistaken for files already shipped here.
