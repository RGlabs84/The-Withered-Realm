#!/usr/bin/env python3
"""Repository checks for The Withered Realm.

These run in CI. They cannot compile the plugin, because building it needs
Valheim, BepInEx and Jotunn assemblies that must not be redistributed here
(see docs/ASSET_PIPELINE.md). Everything that can be checked without the
game is checked here instead.
"""

import os
import re
import subprocess
import sys

LFS_SUFFIXES = (".blend", ".fbx", ".glb", ".psd", ".tga", ".exr")
FORBIDDEN_SUFFIXES = (".dll", ".exe", ".pdb", ".so", ".dylib")
FORBIDDEN_DIRS = ("References", "ValheimReference", "ValheimRipper",
                  "AssetRipper", "Library", "Temp", "obj", ".vs")
UNITY_ASSETS = os.path.join("unity", "Assets")
EWD_CONFIG = os.path.join("config", "expand_world")
EXPECTED_YAML = 7

errors = []
notes = []


def walk(root):
    for base, dirs, files in os.walk(root):
        dirs[:] = [d for d in dirs if d != ".git"]
        for name in files:
            yield os.path.join(base, name)


def check_forbidden():
    for path in walk("."):
        rel = os.path.relpath(path, ".").replace(os.sep, "/")
        parts = rel.split("/")
        for bad in FORBIDDEN_DIRS:
            if bad in parts[:-1]:
                errors.append(f"{rel}: lives under a forbidden directory ({bad}/)")
                break
        if rel.lower().endswith(FORBIDDEN_SUFFIXES):
            errors.append(f"{rel}: compiled binaries must not be committed; "
                          "ship them as release assets instead")


def check_lfs():
    """Binaries must be routed to Git LFS by .gitattributes.

    This asks git about the attribute rather than reading the file, so it
    gives the same answer in CI (where LFS content is not fetched) and in a
    working copy (where it is).
    """
    paths = [p for p in walk(".") if p.lower().endswith(LFS_SUFFIXES)]
    if not paths:
        notes.append("Git LFS: no tracked binaries found")
        return
    for chunk in (paths[i:i + 200] for i in range(0, len(paths), 200)):
        out = subprocess.run(["git", "check-attr", "filter", "--"] + chunk,
                             capture_output=True, text=True, check=True).stdout
        for line in out.splitlines():
            path, _, value = line.rpartition(": filter: ")
            if value.strip() != "lfs":
                rel = os.path.relpath(path, ".").replace(os.sep, "/")
                errors.append(f"{rel}: not routed to Git LFS; add a rule for "
                              "its extension in .gitattributes")
    notes.append(f"Git LFS: {len(paths)} tracked binaries checked")


def is_folder_meta(path):
    try:
        with open(path, encoding="utf-8-sig") as handle:
            return "folderAsset: yes" in handle.read(400)
    except OSError:
        return False


def check_unity_meta():
    """Every imported Unity asset needs its .meta, or its GUID is lost.

    Markdown files are repository documentation rather than imported assets,
    and a folder .meta with no folder is an empty folder that git cannot
    store, so both are allowed.
    """
    if not os.path.isdir(UNITY_ASSETS):
        return
    assets, metas = set(), set()
    for base, dirs, files in os.walk(UNITY_ASSETS):
        dirs[:] = [d for d in dirs if d != ".git"]
        for name in dirs:
            assets.add(os.path.join(base, name))
        for name in files:
            path = os.path.join(base, name)
            if name.endswith(".meta"):
                metas.add(path[: -len(".meta")])
            elif not name.lower().endswith(".md"):
                assets.add(path)
    for path in sorted(assets - metas):
        rel = path.replace(os.sep, "/")
        errors.append(f"{rel}: Unity asset has no .meta file, so its GUID "
                      "is not preserved")
    empty_folders = 0
    for path in sorted(metas - assets):
        meta = path + ".meta"
        if is_folder_meta(meta):
            empty_folders += 1
            continue
        rel = meta.replace(os.sep, "/")
        errors.append(f"{rel}: orphan .meta file; its asset is missing")
    notes.append(f"Unity: {len(assets)} assets paired with .meta files, "
                 f"{empty_folders} empty-folder .meta kept")


def check_ewd_yaml():
    import yaml
    if not os.path.isdir(EWD_CONFIG):
        errors.append(f"{EWD_CONFIG}: missing")
        return
    names = sorted(n for n in os.listdir(EWD_CONFIG) if n.endswith(".yaml"))
    for name in names:
        path = os.path.join(EWD_CONFIG, name)
        if not name.endswith("_weblands.yaml"):
            errors.append(f"{path}: Expand World Data files must keep the "
                          "_weblands suffix so they can coexist with other mods")
        try:
            with open(path, encoding="utf-8") as handle:
                yaml.safe_load(handle)
        except yaml.YAMLError as exc:
            errors.append(f"{path}: invalid YAML: {exc}")
    if len(names) != EXPECTED_YAML:
        errors.append(f"{EWD_CONFIG}: expected {EXPECTED_YAML} YAML files, "
                      f"found {len(names)}")
    notes.append(f"Expand World Data: {len(names)} YAML files parsed")


def check_plugin_version():
    path = os.path.join("src", "Weblands", "WeblandsPlugin.cs")
    if not os.path.isfile(path):
        errors.append(f"{path}: missing")
        return
    with open(path, encoding="utf-8-sig") as handle:
        text = handle.read()
    match = re.search(r'PluginVersion\s*=\s*"([^"]+)"', text)
    if not match:
        errors.append(f"{path}: PluginVersion not found")
        return
    version = match.group(1)
    if not re.fullmatch(r"\d+\.\d+\.\d+", version):
        errors.append(f"{path}: PluginVersion '{version}' is not x.y.z")
    notes.append(f"Plugin version: {version}")


def main():
    check_forbidden()
    check_lfs()
    check_unity_meta()
    check_ewd_yaml()
    check_plugin_version()

    for note in notes:
        print(f"  {note}")
    if errors:
        print()
        for error in errors:
            print(f"error: {error}")
        print(f"\n{len(errors)} problem(s) found.")
        return 1
    print("\nAll checks passed.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
