# Contributing to The Withered Realm

Thank you for helping develop the Weblands.

## First steps

1. Read [README.md](README.md), [ROADMAP.md](ROADMAP.md), and [docs/DESIGN_BIBLE.md](docs/DESIGN_BIBLE.md).
2. Check [Issues](https://github.com/midgetalien/The-Withered-Realm/issues) for tasks and their dependencies.
3. Comment on an issue before starting substantial work, especially if it involves altering gameplay, recipes, assets or naming conventions.
4. For new gameplay features, explain how they fit the Swamp-equivalent progression goal.
5. Propose major design changes before implementing them; many values and creative decisions remain provisional.

## Branches and pull requests

The intention is to keep `main` stable and develop features in branches such as `feature/gloam-ore`, `feature/root-troll`, and `fix/tree-ground-placement`. Open pull requests for review. We will document an exact working build process once the existing local source and Unity project are staged.

PRs should include the issue reference, summary, game screenshots where appropriate, tests performed, dependencies and licensing information for new assets. Avoid replacing vanilla game defaults or changing internal Weblands identifiers.

## Art contributors

Include the source model, game-ready export, UV/textures, licensing details and reference art if distributable. Clearly indicate whether an asset is concept-only, Meshy-generated, Blender-cleaned, rigged, Unity-integrated, or tested in game. Use the same model and art style as our existing assets. No proprietary extracted Valheim files or third-party assets without appropriate rights.

## Code contributors

Target Jötunn, BepInEx and Expand World versions compatible with the project. Keep prefab IDs stable, game prefab registration deterministic, effects appropriate, and multiplayer/dedicated server behaviour in mind. Avoid adding unnecessary mandatory dependencies.

### Building

`Weblands.csproj` references `assembly_valheim`, `UnityEngine`, `BepInEx` and `Jotunn`. None of those may be redistributed, so they are not in this repository and **CI cannot compile the plugin**. Build against your own install instead:

```powershell
pwsh build/build.ps1                       # default Steam path, Release
pwsh build/build.ps1 -ValheimPath "D:\Games\Valheim"
```

The script copies the references into `src/Weblands/References/` (git-ignored) and runs msbuild. State the result in your pull request, naming the versions you built against, because no reviewer can reproduce it automatically.

### Automated checks

Every pull request runs `.github/scripts/check_repo.py`, which verifies that no compiled binaries or game references are committed, that large model files are routed to Git LFS, that every Unity asset keeps its `.meta` file, that the seven Expand World Data YAML files parse and keep their `_weblands` suffix, and that the plugin version is well formed. Run it locally with `python .github/scripts/check_repo.py`.

## Acceptance and testing

The project owner reviews balance, lore, creature design and breaking changes. A playable implementation requires in-game verification, not just a successful Unity import. Flag any untested behaviour in the PR.

## Community standards

Be constructive, give credit, seek permission for third-party work, and respect project decisions. Work described as proposed or TBD must not be silently changed to final.
