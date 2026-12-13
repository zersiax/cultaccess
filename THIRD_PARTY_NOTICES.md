# Third-party notices

CultAccess itself is MIT licensed; see `LICENSE`. This file covers everything else that
ships in, or is required by, the distributed package.

---

## Bundled: Prism

- File: `prism.dll`, version 0.18.4, the 64-bit release build (`dynamic/release/bin/prism.dll`
  from `prism-windows-x64.zip`), SHA-256
  `adbe41d4c01435b3093c57b72c3e337394348d7c40ec4d22b98d9e29cc149697`
- Upstream: Prism, the Platform-agnostic Reader Interface for Speech and Messages, by Ethin
  Probst and contributors
- Source code: <https://github.com/ethindp/prism>, release tag `v0.18.4`
- Licence: **Mozilla Public License, version 2.0.** Prism incorporates code under other
  licences (simdutf, {fmt}, Highway, concurrentqueue, Moderncom, dr_wav, NVGT, and NV
  Access's NVDA controller interface definitions, which NV Access permitted Prism to
  relicense under the MPL 2.0). Prism's `NOTICE` and every licence text from its release
  package ship, unchanged, in `LICENSE-PRISM.txt`, installed next to the plugin.

### Why this is bundled — a deliberate decision, not an oversight

The governing ruleset requires that bundling a screen reader bridge be an explicit,
documented choice, because authors legitimately differ on it.

The decision is to bundle, for one reason: **this mod exists specifically to be usable by
blind players.** Requiring a separate manual download and correct placement of a DLL is a
real barrier for exactly that audience, and getting it wrong produces silence, which is
indistinguishable from a broken install to someone who cannot see the screen.

Prism was chosen over the NVDA controller client and Tolk, which earlier versions used, so
that one file reaches NVDA, JAWS, ZoomText, ZDSR, SenseReader, PC-Talker, System Access and
others, and falls back to a Windows voice when no screen reader is running. Players of other
screen readers no longer have to supply Tolk themselves.

The MPL 2.0 permits distributing the library in executable form provided recipients are told
where its source code is and receive the licence, both above and in `LICENSE-PRISM.txt`. The
library is loaded by absolute path from the plugin directory, so a user may substitute their
own build by replacing the file.

CultAccess does not modify the library.

---

## Required, not bundled: BepInEx

- Role: mod loader, BepInEx 5 for Unity Mono
- Obtained from Thunderstore
- Licence: LGPL 2.1
- **Not redistributed.** The user installs BepInEx themselves. The ruleset forbids shipping
  the mod loader, and the game is patched in place inside the Steam install.

Harmony (`0Harmony.dll`) ships as part of BepInEx and is likewise not redistributed by us.
Harmony is MIT licensed.

---

## Referenced, never redistributed: Cult of the Lamb

The build references assemblies from the installed game directly rather than through NuGet,
which is what makes offline builds possible:

- `Assembly-CSharp`, the game's own code
- Unity engine modules
- FMOD Studio Unity integration
- Rewired (Guavaman Enterprises), the game's input system
- A* Pathfinding Project (Aron Granberg), the game's navigation graph
- Spine Runtimes (Esoteric Software), character animation
- Odin Serializer / Sirenix

**None of these are copied into the build output or the distributed package.** The project
file sets `<Private>false</Private>` on every game reference specifically to guarantee this.
They are resolved at runtime from the user's own legally obtained installation.

The `decomp/` directory contains a decompilation of the user's own game install. It is
git-ignored and must never be published or redistributed.

---

## Speech backends not bundled

- **SAPI** — part of Windows; nothing to redistribute. Used directly only if `prism.dll`
  cannot be loaded.
- **NVDA controller client** and **Tolk** — shipped or supported up to 0.3.1, no longer
  used. Prism talks to the screen readers itself.
