"""
Fail the build when a Harmony patch names a method its target type does not declare.

Why this exists. Harmony resolves attribute targets as *declared* methods, so a patch that
names a method only inherited from a base class is an undefined target. It throws during
PatchAll, and PatchAll processes classes in sequence, so every patch class after the bad one
used to be silently skipped. This project has paid for that three times:

  - twice, before startup finished, it disabled every hotkey (PRINCIPLES.md, principle 9);
  - on 2026-09-28 a snowman-minigame patch named OnDisable, which is declared on UIMenuBase
    rather than on the minigame, and autowalk's input patch was among the classes skipped.
    Autowalk engaged six times that session and moved the Lamb not one centimetre.

The plugin now isolates each patch class, so a bad target costs only its own class. That limits
the damage; this stops the damage reaching a play session at all. A check that costs a second
at build time is worth more than a log line read the morning after.

Reads the decompiled game source in decomp/, which is local-only. Without it the check says so
and passes, so a fresh clone still builds.

Exit 0 when every target is declared, 1 otherwise.
"""
import glob
import io
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

# [HarmonyPatch(typeof(Type), "Method" ...)] and [HarmonyPatch(typeof(Type), nameof(Type.Method) ...)]
PATCH = re.compile(
    r'\[HarmonyPatch\(typeof\(([\w.]+)\),\s*(?:"(\w+)"|nameof\([\w.]+\.(\w+)\))')


def read(path):
    return io.open(path, encoding="utf-8", errors="replace").read()


def declares(source, name):
    """True when `source` declares a member Harmony would resolve as `name`."""
    # Property accessors are patched as get_X / set_X but written in source as a property X.
    if name.startswith(("get_", "set_")):
        prop = re.escape(name[4:])
        return re.search(
            r'^\s*(?:public|private|protected|internal)[^\n(;=]*\b' + prop + r'\b\s*(?:\{|=>|$)',
            source, re.M) is not None

    return re.search(
        r'^\s*(?:public|private|protected|internal)[^\n(=;]*\b' + re.escape(name) + r'\s*\(',
        source, re.M) is not None


def main():
    decomp = os.path.join(ROOT, "decomp")
    if not os.path.isdir(decomp):
        print("Patch target check skipped: no decomp/ folder (it is local-only).")
        return 0

    index = {}
    for path in glob.glob(os.path.join(decomp, "**", "*.cs"), recursive=True):
        index.setdefault(os.path.basename(path)[:-3].split(".")[-1], []).append(path)

    targets = set()
    for path in glob.glob(os.path.join(ROOT, "src", "CultAccess", "**", "*.cs"), recursive=True):
        for match in PATCH.finditer(read(path)):
            type_name = match.group(1).split(".")[-1]
            method = match.group(2) or match.group(3)
            targets.add((type_name, method, os.path.relpath(path, ROOT)))

    bad, unresolved = [], []
    for type_name, method, source in sorted(targets):
        files = index.get(type_name)
        if not files:
            unresolved.append((type_name, method, source))
            continue
        if not any(declares(read(f), method) for f in files):
            bad.append((type_name, method, source))

    if unresolved:
        # A type we cannot find a file for is reported, not failed: nested and generic types
        # live inside another file, and failing on those would teach people to ignore this.
        print(f"Patch target check: {len(unresolved)} target type(s) not found by file name:")
        for type_name, method, source in unresolved:
            print(f"  {type_name}.{method}  ({source})")

    if bad:
        print(f"Patch target check FAILED: {len(bad)} patch(es) name a method their type "
              "does not declare.")
        print("Harmony cannot resolve an inherited method on a subclass. Patch the declaring")
        print("type and filter by instance, or pick a method this type overrides.")
        for type_name, method, source in bad:
            print(f"  {type_name}.{method}  ({source})")
        return 1

    print(f"Patch target check passed: {len(targets)} targets, all declared.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
