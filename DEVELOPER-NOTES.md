# CultAccess developer notes

This was the README until 0.3.2, when the README became the player's manual. It keeps what
a player does not need: building from source, how the mod hooks the game, why the sounds are
designed the way they are, the game bugs it works around, and the roadmap. Some of it
predates later changes; the code and `CHANGELOG-FOR-AGENTS.md` are authoritative. In
particular the controller section below has the D-pad the wrong way round: since 0.2.0, up and
down step targets and left and right step filters.

A screen-reader accessibility mod for **Cult of the Lamb** (PC / Steam), built on BepInEx 5.

Goal: make the game playable without sight — menus, dialogue, inventory, rituals, and
crucially the base-building layer.

## Status

In active development and verified in-game through the opening dungeon and the first cult
building tutorial. See the roadmap below for the remaining gaps.

## Requirements

- Cult of the Lamb, Steam, Windows x64
- A screen reader. The mod ships [Prism](https://github.com/ethindp/prism), which talks to
  NVDA, JAWS, ZoomText, ZDSR, SenseReader, PC-Talker, System Access and others itself, so
  there is nothing extra to download. Narrator and SuperNova are not reached directly; with
  those, a Windows voice reads instead.
- With no screen reader running, a Windows voice reads, so the mod never goes completely
  silent.

## Install (from source)

The build references the installed game directly, so there is nothing to restore and
no NuGet feed involved.

```sh
dotnet build src/CultAccess/CultAccess.csproj -c Release
```

That deploys `CultAccess.dll` plus the native speech libraries into
`<game>/BepInEx/plugins/CultAccess/`. If the game is not on the default path, override it:

```sh
dotnet build src/CultAccess/CultAccess.csproj -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\Cult of the Lamb"
```

For a compile-only check that does not write to the Steam install, use
`-p:DeployOnBuild=false`. The offline pure regression harness runs with:

```sh
dotnet run --project tests/CultAccess.PureTests/CultAccess.PureTests.csproj -c Release
```

BepInEx itself is already installed into the game folder. To remove everything, delete
`BepInEx/`, `doorstop_libs/`, `winhttp.dll`, `doorstop_config.ini` and `run_bepinex.sh`
from the game directory.

## Hotkeys

- **F1** — speak the mod's key assignments, one section per press
- **F2** — open or close the mod's own settings menu, including Learn sounds
- **F3** — speak the cult's faith, food, cleanliness and warmth, and the follower count; with
  Woolhaven, also the season and the next blizzard
- **F4** — describe one follower in full: the selected target, or the nearest one
- **F7** — stamp a numbered marker into the log at this instant
- **F8** — read the open panel's body text (tutorial explanations, popup prose)
- **F9** — speak which speech backend is active (setup diagnostics)
- **F10** — stop speech
- **F11** — repeat last announcement
- **F12** — re-read the current build cell, radial-wheel choice, focused menu item,
  or live health, fervour, active tarot-card count, and cult tutorial step when no menu is open.
  Adds a short reminder while a cult bar is low, and nothing while they are all healthy

Walking and navigation. Every command has two bindings, and the first set is the one to
prefer — it follows the conventions screen-reader users already know from moving through
documents and lists, and it sits in the same physical place on every keyboard layout:

- **Page Up** / **Page Down** — cycle to the previous / next nearby target
- **Ctrl+Page Down** / **Ctrl+Shift+Page Down** — cycle the target filter forward / backward:
  everything, travel and exits, actions now, facilities, resources, story and quests,
  enemies, followers, or characters
- **Home** — start or stop walking guidance to the selected target
- **End** — speak the current walking direction now
- **Delete** — autowalk: walk the route instead of steering yourself; press again to stop
- **`\`** — re-scan surroundings

The same commands are also on a punctuation cluster, which may suit you better if your hands
are already there. This is particularly useful in combat:

- **`[` (left bracket)** / **`]` (right bracket)** — previous / next nearby target
- **`/` (slash)** / **Shift+`/` (shift+slash)** — cycle the target filter forward / backward
- **`; (semicolon)`** — start or stop walking guidance
- **`' (quote)`** — speak the current walking direction

Controller. Hold the **left trigger** to turn the pad into the mod's hotkeys. A binding probe
against the game's own Rewired data found that the left trigger is the only genuinely free
element on an XInput pad — everything else already carries three or four actions — so the layer
is a hold on it and every command is a chord. While it is held the game does not see the other
buttons, so nothing fires twice; the left stick still walks you.

- **D-pad up / down** — step the target filter backward / forward
- **D-pad left / right** — previous / next target in the current filter
- **A** — start or stop walking guidance
- **B** — list nearby enemies
- **X** — point the beacon at the next enemy
- **Y** — where am I
- **Left shoulder** — re-scan
- **Right shoulder** — repeat the walking direction
- **Left stick click** — autowalk
- **Right stick click** — stop the current announcement
- **Right trigger** — repeat the last thing said
- **Back** — help
- **Start** — settings menu

When a fight starts the target filter moves to the enemies on its own and moves back when the
room is clear. That is what lets the D-pad mean the same thing all the time: left and right step
whatever filter is live, and in combat that is already the enemies. Landing on an enemy points
the beacon at it, so stepping and locking are one gesture. You can still change filter mid-fight;
nothing is locked, and the behaviour can be turned off.

Every command is rebindable in the `[ControllerLayer]` section of `dev.cultaccess.cfg`, which
also lists the valid element names. There is no in-game rebinding page yet.

**A caveat on the punctuation keys.** They are bound by the character they type, not by where
they sit. On a QWERTZ or AZERTY keyboard the key that produces a semicolon is somewhere else
entirely, so the cluster stops being a cluster. That is why the Page Up and Page Down set
exists and why it is listed first: those keys are in the same place on every layout. Both sets
are rebindable in config.

Combat:

- **`. (period)`** - list nearby enemies with distance and direction
- **`, (comma)`** - point the audio beacon at the next enemy; cycle beyond the last to turn it off

Inside the settings menu only:

- **Up** / **Down** — move between rows
- **Left** / **Right** — change the focused value
- **Enter** — open a section, or run an action such as playing a sound
- **Backspace** — go back one level, and close the menu from the top
- **Home** / **End** — jump to the first or last row

All rebindable in config, apart from the menu's own navigation keys.

**Confirmed safe.** The game's bindings live in Rewired asset data, not in code, so they
cannot be read from a decompile — `Diagnostics / LogGameBindings` dumps them from the
running game. It reports 22 keys in use:

`A B C D E ESC F J K L LeftShift N Q R S Space T Tab V W Y Z`

Every mod hotkey above avoids all of them. Worth noting what that ruled out: `E`
(Interact / AdvanceDialogue), `Q` (hold to Return to Base; historically named Ability in
the input map), `R` (Interact 2) and `T` (Interact 3 and active Fleece Ability) are all taken,
so the obvious letter choices for a navigation cluster would each have stolen a gameplay key.
Re-run the dump after any game update, since bindings can change.
(note to hoomans: you can probably safely stop reading here)

## Directions

North is **screen up**, and bearings are computed by projecting through the camera rather
than from world axes. Because the camera is fixed and top-down, "north east" means push
the stick up and right — no mental rotation. Projecting through the camera also keeps this
correct if the camera ever rotates, and avoids depending on whether the game's ground
plane is XY or XZ.

Targets come from six sources, deduped so one character never appears twice:

- **Exits** — the game's live `Door.Doors` registry. Dungeon room doors trigger by walking
  through them; they are not E interactions. The mod says `open` or `locked` from the
  attached `RoomLockController.Open` state, and points out the nearest forward exit on a
  rescan. The cult's goop gateways are also walk-through passages rather than button-driven
  interactions. While one is closed its live objective is reported as the blocker; after the
  wall lowers it is called open, guidance aims through the wall instead of at its centre, and
  crossing into the Old Faith approach refreshes the travel list automatically. The four
  dungeon entrances there start as follower-gated E interactions: `1 / 7` means one current
  follower out of seven required, not a one-follower requirement. The scanner states those
  counts in that order and will not guide to a threshold that has not been met. Once an
  entrance opens, it becomes a walk-through passage; the mod follows the game's separate
  transition collider, keeps the entrance available, and says not to press E again. Because
  that collider extends beyond DoorRoom's walkable graph, A* first guides to the reachable
  door threshold; an immediate final direct instruction then continues through the live
  transition trigger without requiring the player to stop.
- **Interactables** — anything with a use prompt, named with the game's own localised
  label and grouped by its concrete game type or owning structure: facilities, natural
  resources, story and quest targets, and travel. `Actions now` is the cross-category view
  of interactions the game's live selection and action gates confirm as usable. Both that
  view and Everything retain only the nearest usable lumber, stone, and food node so natural
  resources cannot bury other targets; the Resources category remains exhaustive. A disabled
  story conversation can still be listed as a landmark, but is explicitly called `currently
  unavailable`; only doors are ever called locked. If only Interact 2, 3, or 4 is enabled,
  the target says so instead of implying the primary interaction will work. Structure-owned
  actions include their building, for example `Build Cooking Fire` while it is a build site
  and `Cooking Fire, Cook` after completion. Placement and actual finished-prefab creation
  silently refresh the cached target catalogue once the new interaction has initialized.
  Weapon, curse, and relic podiums are named from the concrete item they contain rather than
  their generic in-range `Equip` label. Their target entry, approach prompt, and successful
  equip announcement include the item title, kind, and level; weapon prompts also include the
  same damage and speed values shown by the game. Red, blue, black, fire, and ice heart pickups
  are likewise named from their concrete inventory type: the game's icon-only interaction label
  is literally a period, so it is never exposed as the target name.
- **Followers** — named from `Brain.Info.Name`.
- **Enemies** — current entries in the game's hostile health-team registries.
- **Other characters** — Spine-rigged story NPCs, cultists in scripted scenes, bosses.
  These carry no label anywhere, so they are named from their object name as a last
  resort. An awkward name for something that gates progress beats it being invisible.
  `Diagnostics / LogScanCandidates` logs each one so bad names can be corrected. The
  Lamb's own Spine hierarchy is explicitly excluded.
- **Pending recruits** use the save-backed recruit queue plus the base's authored
  indoctrination-platform transform. The game does not create the real `Indoctrinate`
  interaction after a load until the Lamb comes within eight metres, so this target bridges
  that otherwise unnavigable approach. It appears in Actions Now and Story and Quests and
  never spawns or recruits anything itself.

Guidance follows a real route from the game's own A* graph — the same graph its NPCs walk
on, including the same default walkable-node constraint used by the game's own path-
possibility check — so it routes around walls and water instead of pointing straight
through them. Movement is planar: waypoint proximity and reroute decisions use X/Y, while
graph waypoints are projected at the Lamb's current render depth before deriving a spoken
screen direction. If the player and target are currently in disconnected graph areas, the
target remains pending and
is retried after graph updates and twice per second for moving enemies. Guidance announces
and starts automatically when the route opens. A known closed room barrier, moving barrier,
destructible tile, or spider nest on the direct line is identified with its distance and
direction; destructibles are described as possible blockers unless graph-area samples show
that the collider straddles the two disconnected areas. A straight-line bearing is only used
after an otherwise valid route exhausts its waypoints, and is always labelled `direct line`.
Spoken guidance is continuous rather than step-and-wait: the first instruction says `Go` with
a heading and segment distance, a changed heading interrupts immediately as `Turn`, and
straight-through graph points remain silent. The last segment names both its direction and
destination, while the current instruction still repeats every few seconds if needed.

### Autowalk

**Delete** walks the Lamb along that route for you, and stops again if pressed a second time.
If guidance is not already running it starts it to the selected target first, so from a chosen
target autowalk is the only key you need.

It is deliberately narrow. Autowalk decides nothing: it follows the route guidance is already
announcing, and it stops the moment guidance does. What it does better than following the
spoken words is precision — it steers at the exact route point rather than at one of the eight
compass headings the instructions are spoken in, so it arrives closer to the target.

Under the hood it supplies the game's own two movement axes rather than moving the character,
so speed, collision, facing, the analogue speed curve and the game's own invert-movement
setting all behave exactly as they do when you hold a direction yourself.

Your own movement keys always take priority while you hold them, and autowalk picks up again
when you release — that is how you step round something in the way, without having to
re-engage. It also lets go by itself for anything that is not walking: attacking, dodging,
aiming, building, the map, fishing and every scripted sequence are yours alone. It stops on
arrival, when guidance stops, when the settings menu opens, and if it spends three seconds
without covering ground, which it announces rather than leaving you standing against a wall
believing you are en route.

Autowalk never engages on its own; the key has to be pressed for that journey. The key can be
turned off entirely under Wayfinding in the settings menu, for players who would rather the
mod could not move their character at all.

## Combat cues

Combat uses short generated FMOD earcons rather than screen-reader speech for information that
must arrive within a fraction of a second. Their stereo position carries screen-left/right and
pitch carries screen-up/down, matching the navigation beacon:

- A soft band of noise marks where a dodge is taking you, deliberately one of the quietest
  sounds in the set: it reports something that has already happened, and nothing depends on
  reacting to it. It sounds only for a dodge without
  movement input, where the Lamb's current facing determines an otherwise-unknown travel
  direction; an unobstructed directed dodge stays silent, because it would only tell you what
  you just chose. The same burst followed by a percussive knock means the projected dodge
  corridor contains solid geometry.
- A mid-low pulse marks a wall or other solid collider in the current movement direction. Its repeat
  rate increases as the obstacle approaches, and a broad percussive knock marks contact. It remains
  silent for nearby walls the player is not moving toward.
- A harsh falling buzz marks a supported melee wind-up. The first adapter covers the early
  Darkwood scuttle swiper at its exact attack-coroutine commit point, before its damage
  collider activates. It is deliberately the most aggressive sound in the set alongside the
  trap: by the time it fires the attacker is already within reach of you.
- A high double buzz marks a hostile projectile whose live trajectory is predicted to intersect
  the player inside the configured warning horizon. Volleys are reduced to the most imminent
  threat instead of producing one sound per projectile.
- A lower double buzz is positioned at a grenade landing area when the player is predicted to
  be inside its damage radius.
- Two rising notes mean a dodge actually saved you. This answers a different question from the
  dodge direction cue and the two are worth keeping straight: **dodge direction** fires as the
  dodge begins and says where you are going, while **dodge avoided a hit** fires afterwards and
  says the dodge was worth making. Dodging puts the Lamb in a state the game treats as
  untouchable — `Health.DealDamage` refuses outright while it lasts — and this sounds once per
  dodge, only when a hit was actually thrown away. Hearing nothing after a dodge means nothing
  was going to hit you anyway.
- A metallic rattle marks a static trap that has triggered under you, such as a spike trap. It
  fires when the trap commits, at the start of its own half-second wind-up and before any
  damage, and it is the loudest cue in the set. There is nothing to face and nowhere to dodge
  to; the useful response is to leave.

Combat entry announces the settled enemy count and says `Room clear` when the game's own
combat-room completion event completes the encounter.

Every cue has its own switch and its own volume, in the settings menu on **F2** under Sounds,
or under `Sound Cues` in `BepInEx/config/dev.cultaccess.cfg`. `Diagnostics / LogCombat`
records each dodge corridor, wall cue, projectile prediction, grenade timing error, trap
telegraph, and actual or evaded damage source, so uncued enemy-specific attacks can be added
from real play sessions.

### Why the cues sound the way they do

Every cue is separated from every other along three axes at once — the material it is built
from, its rhythm, and its register — because pitch alone is not enough under combat audio.
Filtered noise is used by the dodge cues and nothing else. Inharmonic metallic strikes are
used by the static trap and nothing else. The dodge confirmation is two discrete notes rather
than a glide.

Level carries meaning too, and separately from timbre. Every cue that means **you are about to
take damage** — melee wind-up, incoming shot, danger area, static trap — is a harsh buzz or
rattle at the same trim, because they ask the same thing of the player and none of them should
be easier to miss than its siblings. Everything that merely **reports** something already
settled sits well below them, the dodge-direction cue lowest of all. An earlier version had
that one at warning volume, which made a report sound like an alarm.

That structure exists because of a real defect. The first cue set described the dodge as a 650
to 1350 Hz rise and the evade confirmation as a 700 to 1450 Hz rise: two sweeps a few percent
apart, in the same register, with the same envelope and the same harmonics. They were
reported as indistinguishable, and they were. The offline test harness now measures the
correlation of every pair of cues and fails the build if two converge again.

## Always-on sounds

Separately from the cues above, the mod can keep a quiet, continuous picture of what is
around you. **Every category starts switched off**, and each is enabled on its own in the
settings menu under Sounds, Always-on sounds.

- **Wall tones** — a *continuous* ring of tones for solid geometry in eight directions around
  you. This is not the same thing as the wall cue in combat: that one warns about the
  direction you are already moving, while this describes the shape of the space you are
  standing in.

  Each direction has its own note as well as its own place in the stereo field, following the
  same rule the beacon already taught: higher means further up-screen. North is the top note
  and south the bottom one, while east and west share a note and differ only in left and
  right. The notes are a pentatonic set, so any combination of directions forms a chord rather
  than a clash — which matters, because several sound at once and they never stop.

  They sustain rather than repeating, and that is the whole point. With a pulse train a
  doorway is a beat that fails to arrive, and the ear cannot tell that apart from a beat that
  is merely late until several more have passed. With a sustained tone, walking past a gap is
  a sound **stopping**. Follow a wall, and the opening is the moment that side goes quiet.

  For the same reason this category has no cap on how many directions may sound at once,
  where every other one does. A direction culled to reduce clutter is silent, and silent is
  exactly how the player is being told they can walk that way, so a cap would invent doorways.
- **Items** — dropped items and hearts lying near you.
- **Interactables** — objects near you that you could press Interact on.
- **Characters** — followers and other characters near you.
- **Enemies** — living hostiles. Reaches further and repeats faster than the rest.
- **Projectiles in the air** — every hostile projectile in flight nearby. This is the
  bullet-hell case: in a pattern dense enough that one warning per shot would arrive too late,
  a steady stream of ticks lets the shape of the fire be heard as a shape.

Volume falls away steeply with distance rather than linearly, which is what makes the layer an
orientation aid instead of a wash: at half its range a source is already well under a quarter
volume, so things are effectively inaudible until you are close to them. Each category has its
own range, repeat rate, and cap on how many things may sound at once, and there is a ceiling
on the total across all categories — reached only in a crowded room, and when it is, incoming
fire keeps sounding and scenery does not. Wall tones are exempt from both, because they
sustain rather than repeating.

## Replacing the sounds

Every cue is generated in code, so the mod works with no audio files at all. Drop a file named
after a cue into the `sounds` folder beside the plugin and it is used instead — no rebuild, no
setting to change, and anything you do not replace keeps its built-in sound.

This exists because which sounds are legible is genuinely personal. It depends on the screen
reader, the headphones, the hearing, and what the player has already trained themselves to
listen for. Shipping one fixed set and calling it accessible would be the same mistake as
shipping one fixed language, so the sounds work the same way the translations do: a guaranteed
built-in default with an editable layer on top.

`.wav`, `.ogg` and `.mp3` are accepted. Learn sounds says the file name for whichever cue you
are on, so you never have to guess, and `sounds/README.txt` lists them all. A file that is
present but cannot be loaded is named in the log and falls back to the built-in sound rather
than failing silently.

Nothing ships in that folder. There is no third-party audio in this mod and nothing to
license.

## The settings menu

**F2** opens the mod's own settings menu. It is spoken and keyboard-driven and draws nothing
on screen. Up and down move, left and right change a value, Enter opens a section or runs an
action, and Backspace goes back and closes the menu from the top.

It covers speech, every sound individually, wayfinding, and diagnostics. Everything in it is
the same setting as the corresponding line in `BepInEx/config/dev.cultaccess.cfg` — the menu
writes through to the config file, so a change made in game persists, and a change made in the
file shows up in the menu.

**The game is not paused while the menu is open.** Nothing here freezes or slows it, because
that would hand you a pause in a dungeon that a sighted player does not get. The Lamb still
responds to W A S D throughout. Open the menu when you are safe.

### Other mods

If other BepInEx mods are installed, their settings appear under **Other mods**, one page per
mod, split into the sections its author already uses. Changes go through the mod's own settings,
so it reacts as if they were made in its own menu. Their keys can be rebound there too: Enter,
then the key you want; Escape cancels, Delete unbinds. If another mod has taken a key this mod
uses, that mod's key is cleared at startup, never moved to another key, and you can bind it
again here. A switch turns that off.

### Learn sounds

A section of the settings menu that plays each cue and says what it means. Moving onto a row
speaks the name and then plays the sound, so working through the list is itself the lesson.
Enter on a row plays it again as a sweep: left, centre, right, then low, level and high.

That sweep exists to teach the one thing about this mod's audio that is most often
misunderstood. Left and right is stereo position; **the pitch change is vertical aim, not
distance**. Players reasonably assume pitch means distance, because both change together as
you approach a raised target. A few seconds of hearing it move settles it in a way that a
sentence of explanation did not.

### Wayfinding modes

Guidance can use the beacon, spoken instructions, or both, chosen under Wayfinding. The two
channels suit different moments and neither is a reduced version of the other: the beacon is
continuous and costs no listening effort, which is what you want mid-fight, while spoken
instructions name the destination and the distance, which is what you want in an unfamiliar
base.

The mode governs only the **automatic** channels. Refusals, arrivals, and anything you
explicitly asked for are always spoken, in every mode — a preference about ambient chatter is
not consent to be told nothing.

## Radial wheels

Follower command wheels announce the follower, a short choice list, and the exact keyboard
gesture the game's radial requires: hold a direction and press E without releasing it. Each
highlighted command announces its localized title, description, and unavailable state. F12
repeats the current choice, and F1 gives wheel-specific controls. Scanner, guidance,
enemy-radar, and beacon controls are suspended while this modal is open, so they cannot
operate on the world behind it.

The doctrine-category, weapon, and curse wheels use the same focusless radial machinery and
have equivalent structural reading. Doctrine categories require holding the highlighted
direction while pressing E. Weapon and curse highlights apply through the game's own
close-wheel flow. Their localized title, effect, availability, and position are announced,
and world controls remain suspended while any supported radial owns input.

## The game's settings screens, and Twitch

On PC, Settings has five tabs. CultAccess reads the instantiated tab labels and order rather
than assuming them, announces the current tab and position, and speaks the live Rewired keys
for switching tabs. On the current default bindings, Q is previous tab and R is next tab.
A and D adjust sliders and left-right choices; E toggles switches. Those key names are also
read from Rewired, and every actual value change is announced even though the game keeps
focus on the same control. Trying to move past a slider's limit does not falsely announce a
change.

The Twitch setup flow is:

1. Open Twitch Settings from the pause menu and activate Connect. The game opens browser
   authorization and waits for it to complete.
2. The Twitch channel must be live with Cult of the Lamb selected as its category. The game
   does not regard a saved authorization token alone as an active integration.
3. Activate Integration Configuration to open the Twitch extension dashboard, then activate
   and configure the Cult of the Lamb extension there.
4. Return to the game. CultAccess announces authorization and realtime-socket readiness as
   separate states, so a saved login is never misreported as a working live connection.

Connection start, success, inactive saved authorization, socket readiness/loss, sign-out,
and a prolonged browser wait are announced. Twitch follower raffles and chat follower votes
read each overlay's active/result/error text and announce changed participant or vote totals.
Totem completion and the otherwise visual reward-wheel result are announced. Help/Hinder
outcomes, Totem contributions, Twitch drops, and other localized Twitch notification cards
use the normal notification reader; follower messages use the normal dialogue/bark reader.

## Tutorials, cooking, and crafting

Tutorial overlays are real multipage cards even though the menu itself opens only once.
CultAccess reads the configured page after its transition, announces `page X of Y`, and gives
the live left/right and close keys. Every page change is read automatically; F8 repeats the
current page rather than returning to page one.

Cooking and the Tailor's crafting wheel support both of the game's accessibility modes without
changing them behind the player's back. Entering either queue announces whether Auto Cook or
Auto Craft is on before the timing challenge is committed. With the automatic setting on, the
game's own success-window logic supplies the input and CultAccess announces each result, the
remaining queue, and completion. With it off, a short rising FMOD chirp sounds as the visual
tracker enters the exact live success region; press the announced Interact key on the chirp.
Cooking failures identify undercooked/burned output, and Tailor failures report the game's
rounded-down half-material refund. The automatic settings are in Settings, Accessibility and
remain an informed, player-controlled choice.

### Fishing and the other minigames

Fishing is spoken from start to finish, since the game says none of it in words: how many fish
are in the water, the line going in, a fish approaching or losing interest, the bite, and the
catch or the escape. While you hold to charge the cast, a steady tone means that letting go now
drops the hook near a fish. Once something bites, the tone means the needle is in the zone; high
beeps mean too high, so let go, and low beeps mean too low, so hold. The game's own Auto Fish,
in Settings, Accessibility, still works, and with it on you get the play-by-play alone.

Rebuilding a bed, building a snowman, putting out fires and the drum circle use the same idea
as cooking. A snowman's tone marks a perfect drop on top of the last snowball, because a crooked
stack falls two snowballs later. Putting out fires reads the whole button sequence at the start
and chirps as the cursor reaches each point. In the drum circle every note chirps as it becomes
hittable, panned and pitched for its drum, so it works on mono output too.

Knucklebones reads each column's dice and score, and what dropping the die in your hand there
would do: your new score, and which of the opponent's dice it would destroy. F8 reads both
boards. The Refinery reads each cost against what you hold, and what is queued or refining.

## Player status and tarot cards

Health changes use the same red, spirit, blue, black, fire, and ice heart pools rendered by
the HUD. Damage interrupts with the settled current/capacity value; healing and special-heart
gains queue behind more urgent speech and identify the gained heart type. Walking over an
automatic heart pickup correlates its localized item name with that exact resulting health
change, replacing the generic state update rather than speaking both. Fervour changes are
coalesced and report both bar percentage and how many curse casts are ready. The optional
`Speech / AnnouncePlayerStateChanges` setting controls automatic updates. F12 always reads the
live health composition, fervour, and active tarot-card count while no menu is open.

Tarot reveals, two-card choices, collection entries, and multi-card fleece rewards read the
game's localized card name and effect. Choice focus includes position and the live confirm key;
locked collection entries remain hidden. Unlock screens wait until the game's Accept prompt is
actually enabled before telling the player to continue. F8 adds the selected card's lore, and
run-card additions/removals are announced from the game's own trinket events.

## Your cult, and your followers

The game keeps four cult-wide bars on the HUD — faith, food, cleanliness, and warmth — and
draws every one of them as a coloured fill with no text anywhere. **F3** reads all four, plus
the living and dead follower counts. Each is revealed by its own progression flag, so a bar the
save has not unlocked is left out rather than read as zero, and all four are stated so that a
high number is good, which is how the game itself orients them: faith over its maximum of 85,
the mean of satiation minus starvation, cleanliness as the inverse of accumulated waste, and
warmth as furnace fuel. The game has no written label for any of them; other players call them
the faith, hunger, and sickness bars.

**A bar below a quarter full is announced without being asked, with the consequence named.**
That threshold is not cosmetic. The game's own simulation steps pick a random available
follower below it and make them a dissenter, starving, or ill, at most one per in-game hour
each — and they tell sighted players by making the bar pulse. Recovery is announced too, with
hysteresis so a bar resting on the line cannot oscillate. Rituals that freeze a bar are
reported, and a frozen bar never reads as a warning, because it cannot move. Warmth
deliberately claims no consequence: its simulation step is empty. Crossings are spoken at the
base, where the bars are on screen, and logged rather than spoken elsewhere.

Faith notifications now carry their number. The game keeps a card's reason and its amount in
two separate fields; only the reason was being read, so a follower dying arrived without the
faith that went with it. Both, and the resulting level, are now one sentence.

Followers in the target list now carry what a sighted player reads off them across the base:
`Sinterklaas the level 4 Goat, ill, quest to complete`, before the usual distance and bearing.
The form and level are the game's own authored ones — the overhead name plate is off unless the
player enables it in Gameplay settings, so form is what identifies a follower at a glance. The
last clause reproduces the game's own interaction ranking, derived from the fields that label
branches on rather than from the label, which is blank at any distance. Low verbosity keeps the
previous bare name.

Followers also put a speech bubble over their head, which is an icon and a positional sound with
no text in it — so the sound already reached the player and its meaning did not. The mod now
names the follower and what they want. One who has crossed the base to find you is running a
task that records *why*, which the bubble itself does not show: hungry, homeless, ill, ready to
level up, holding a finished quest. Ambient chatter — two followers gossiping, one admiring the
Crown — stays silent here, because it changes no decision; what followers are visibly doing is
its own channel, below. Each follower repeats at most once every
45 seconds, and only inside the scan radius.

**F4** describes a single follower in full: loyalty, food and health, what is wrong with them,
what they are doing, traits, marriage, age, and time in the cult. It describes the follower
selected in the target list — step to one with the Followers filter — and falls back to the
nearest. The "what is wrong" line is the game's own biggest-need answer rather than an invented
one. Task names are humanised from the game's task types, which carry no translation of their
own.

Every follower tile in the game reads the same values. The roster, the sacrifice picker,
daycare assignment, the mating tent, beds, the healing bay, knucklebones, and the confession
booth all instantiate one card, whose loyalty, food, illness, and pleasure bars are fills with
nothing written beside them; the mod reads that card's own fills and its own visibility flags,
so what is spoken is what is drawn. The tiredness bar is computed by the game and then hidden
from everyone, so it is not spoken. Loyalty is hidden for a mutated follower and food and
health for a dead one, and both are honoured. Each tile also names the game's own reason a
follower cannot be chosen on that screen — dissenting, imprisoned, too many traits, already
married — of which there are thirty-eight.

The two pages that describe the cult itself read on the panel key. The Cult page behind the
Temple altar's Doctrine menu holds nine statistics — followers ever, murdered, starved,
sacrificed, died naturally, crusades, player deaths, kills, winters survived — as bare numbers
labelled only by the picture beside each, and only its two buttons are focusable, so those
numbers were unreachable rather than merely unlabelled. The Cult tab of the player menu reads
its name, all four bars, population and homes; its notification history is left to focus, whose
rows are individually reachable already.

### What followers are doing

Most of a follower's life is animation with nothing written anywhere: reading, sunbathing,
dancing, arguing with a neighbour, throwing up, sneaking around the base. The mod says what
nearby followers are doing as it starts ("Bob is arguing with Ann", "4 followers are dancing"),
and how they react to things, with what they are reacting to when the game says ("Bob reacts to
a body, laughing"). This is for immersion first: it is the life of the cult a sighted player
watches without trying. Many of these animations make a sound, and they are said anyway, because
hearing the words with the sound is how the sound gets learned. Work and chores are left out;
they never stop. A follower walking into range, or you walking up to one, hears what they are
already doing. New friends, lovers and enemies are announced too.

The range (10 metres by default) and an on/off switch are in **F2**, under Speech. A crowd doing
the same thing is one line, the same follower doing the same thing waits a minute, and lines
are spaced out so they never pile up; a reaction right after a follower's own action is always
kept, because it is that follower's state of mind.

### Reading a follower's mind

Reading a follower's mind opens the follower summary screen, so the two are one thing. Its
thought rows are already text; what was missing is that the follower's own traits and the
cult's are two grids of identical tiles under headings a screen reader never reaches, and that
each thought's faith value exists only as one of four arrow sprites. Cult traits now say so,
and the arrow is named as an arrow rather than as the number behind it, which the card does not
show to anyone.

## Woolhaven

Woolhaven's content sits behind a long stretch of the main game, so this part is written from
the game's code and has not yet been heard. Walking up to an animal says whether it is starving,
injured, feral or stinky, and its command wheel reads. The ranch menus read each animal's name,
level, hunger, adoration, age, what it gives you, and whether it is over the ranch's limit.
**F3** adds the season, the day, how severe winter is and when the next blizzard hits; winter
starting and blizzards ending are announced. The furnace running dry is announced, because in
winter that is when followers get cold and stop working, and warmth is read only when the game
shows it. On the Woolhaven map you hear where you are in the list and which finished places lead
to each spot.

### Flockade

Woolhaven's board game is pictures from end to end: the pieces you are offered, the board, and
the diagram of which kind beats which. Each offered piece reads its name, kind, effect, what it
beats and what it loses to (Scribe beats Shield, Sword beats Scribe, Shield beats Sword, and a
Shepherd loses to all three), then its lore. Each tile reads its side and position ("your front
top, duel 1"), what stands on it and what it faces; while you are placing a piece, it says
whether that duel would be won, lost or tied. You hear when it is your turn, every piece the
other side plays and how that leaves the duel, each duel as it is fought, the game's own round
banners with rounds won so far, and the match result with the wool won or lost. **F8** reads the
whole board, both scores, the piece in hand and how many are left in the bag.

## Inventory, quests, and progression

The Inventory page names each icon-only resource, food, and item with its owned quantity,
category, and position. Player details identify the equipped weapon, curse, relic, fleece,
crown abilities, fragment counts, levels, and localized effects. These pages are read-only;
the context announcement gives the live page-switch and close keys rather than presenting
their icons as unexplained buttons.

The quest log reads the localized quest heading and every active, completed, or failed
objective. Active entries report completion, tracking state, expiry percentage when present,
and whether E can toggle tracking. The announcement follows the game's three-tracked-quest
limit and respects objectives whose tracking button is deliberately disabled.

During the first Shrine tutorial, Ratau's gifted follower is a separate pending recruit, not
either existing named follower. Navigate to `Indoctrinate new follower`, use E when the real
`Indoctrinate` prompt appears, complete customization, then use the follower command wheel to
assign Worship. The where-am-I status distinguishes this beat from the earlier build-a-Shrine
beat even though the game's underlying onboarding enum calls both of them `Shrine`.

Ritual entries report their localized name and effect, cooldown, one-time completion state,
special follower or structure requirement, faith/warmth/sin effect, and every cost alongside
the amount currently owned. A visually concealed locked ritual remains simply `Locked ritual`;
its identity is not leaked. Story-forced and free rituals follow the button's final game-owned
availability rather than being rejected by an earlier affordability check.

Doctrine choices announce both visible alternatives, category and level, effect, unlock type,
and position. Choosing is a two-stage action: E selects the card, then CultAccess announces
whether the current Hold Actions setting requires keeping E held for three seconds or pressing
it again. The doctrine-history book reads declared choices while preserving the identities of
locked and opposing unchosen choices. F8 re-reads either the focused choice or the choice
currently awaiting confirmation.

Building and crown upgrade trees name every visible node with tier, state, description, and
the exact missing tier, structure, prerequisite, or Divine Inspiration. Their focusless unlock
overlay announces the selected node only after it is ready, gives the hold-or-press instruction
from Hold Actions, and confirms the resulting unlock.

Useful config settings:

- `Speech / Verbosity` — `Low` (labels only), `Normal` (adds role, state, position),
  `Diagnostic` (adds component and object names — use this when reporting a bad reading).
- `Speech / AnnounceMenuContext` — say the menu name when entering a new screen.
- `Speech / AnnouncePlayerStateChanges` — announce health and fervour changes. On by default.
- `Speech / Braille` — mirror announcements to a refreshable braille display. On by default.
  Braille is a separate channel from speech, not a side effect of it: each line goes to
  Prism's braille call, which NVDA, JAWS and most other screen readers take. JAWS shows only
  the first 238 characters of a line. Harmless with no display attached. Press F9 to hear
  whether the active screen reader takes braille at all.

## How it hooks the game

The game is Mono (not IL2CPP) and unobfuscated, so `Assembly-CSharp.dll` decompiles
cleanly and we can reference its real types at compile time.

Notes worth keeping, because they were not obvious:

- **Focus changes: patch the private `UINavigatorNew.NavigateTo`.** There is a tempting
  public `UINavigatorNew.OnSelectionChanged` event, but it only fires for directional
  navigation — it misses mouse hover (`NavigateToNew`) and the default selection set when
  a menu opens. `NavigateTo` is the one place `_currentSelectable` actually changes.

- **Compound widgets are proxy + control.** A focused `MMSelectable_Toggle` holds a
  reference to the real `MMToggle` living elsewhere in the hierarchy; same for
  `MMSelectable_Slider`, `MMSelectable_HorizontalSelector`, `MMSelectable_Dropdown`.
  Reading only the focused object gives you a label with no state.

- **Text is full of TMP markup.** The game colours numbers via a `.Colour()` string
  extension and inlines resource icons as `<sprite>` tags. `Util/RichText` strips markup,
  resolves confirmed resource sprites, preserves icon nouns in labels such as `Chop Lumber`,
  and suppresses the icon when nearby prose already says the same thing.

- **Localised strings are free.** I2 Localization is compiled into `Assembly-CSharp`;
  `LocalizationManager.GetTranslation(key)` gives translated text for any key.

- **Input is Rewired**, so the mod reads the keyboard directly rather than going through
  the game's binding system. Our hotkeys cannot collide with player rebinds.
  `Input/Keys` falls back to the new Input System if legacy `UnityEngine.Input` is
  disabled in the build.

- **Native DLL loading**: `Speech/NativeLoader` pins the screen-reader DLLs by absolute
  path with `LoadLibraryW` at startup, so `DllImport` resolves them from the plugin
  folder instead of requiring them in the game root.

## Base building — why this is tractable

The main worry going in was conveying a 3D isometric world non-visually. It turns out
base building is **not** free-form 3D placement. `PlacementRegion` maintains:

```csharp
Dictionary<Vector2Int, TileGridTile> GridTileLookup;   // the whole buildable area

class TileGridTile {
    Vector2Int Position;      // discrete grid coordinate
    Vector3    WorldPosition; // where it is in the scene
    bool       Occupied;
    bool       Obstructed;
}
```

There is a `PlacementTile` per visible cell carrying a `Vector2Int GridPosition` and a
validity colour (red = blocked, green = valid, orange = edit mode), plus 8-direction
neighbour helpers (`GetVector3FromDirection`) and lookups by world position
(`GetTile`, `GetClosestTileAtWorldPosition`).

So the non-visual model is a **2D grid with per-cell occupancy and validity** — the same
shape of problem as a spreadsheet, not a 3D scene.

The first implemented slice uses the game's existing build controls. Catalogue focus announces
the localized structure name and description, exact availability or reason, resource costs
with owned totals, and list position. Once placement begins, each move of the W/A/S/D grid
cursor announces screen-relative direction, raw grid coordinates, cell contents, and the
result of the same `PlacementRegion.IsValidPlacement` check used by E. Rotation and completed
new buildings are announced; F12 repeats the current cell. Edit, move, upgrade, path, ranch,
and fence modes use their specific game-owned eligibility gates. The mod observes this state
and does not move the cursor or confirm anything for the player. A successful placement also
adds its named build interaction to navigation without requiring Backslash; when construction
finishes, the catalogue refreshes only after the asynchronously loaded finished prefab and its
own actions exist.

The objective HUD is mirrored as well: new, changed, completed, and failed objectives announce
their localized group title and live objective text. Updates settle for 0.35 seconds of quiet,
so synchronous event pairs and multi-item harvest counters fold into one final message rather
than producing stale or rapid-fire intermediate announcements.

Next layers:

1. **Structure queries** — "what is here", "what is adjacent", and "nearest free valid cell
   for the selected building".
2. A **virtual grid cursor** for inspecting the base without entering placement mode.
3. **Jump navigation** — cycle between structures of a type, region edges, and the
   player's own position, so the user never has to sweep the whole grid.
4. **Audio beacons** for continuous targets (a follower, the current objective), using
   FMOD with Google Resonance Audio — both are already in the game, so HRTF-spatialised
   cues are available without adding an audio stack.

Free-roaming combat and dungeon movement are a genuinely harder problem than the base
and are deliberately deferred until the base layer is solid.

## Audio beacon

The beacon plays through **FMOD**, not Unity audio, and that is not a stylistic choice.
An AudioSource implementation was completely silent here: the diagnostic reported
`clipSamples=0` and `isPlaying=False`, the signature of a project built with Unity audio
disabled — which an FMOD-only title naturally does. Unity hands out AudioClips and
AudioSources that never make a sound. FMOD is provably running, since the game plays
through it.

Encoding, because stereo alone cannot express a 2D bearing:

- **Pan** carries left/right
- **Pitch** carries up/down, higher being further up-screen
- **Ping rate** carries distance, speeding up as you approach

Beacon volume is independent of the game's own sliders, hence its own setting. The **Learn
sounds** section of the settings menu can play it moving left to right and low to high, which
is the quickest way to internalise that the pitch change is vertical aim rather than distance.
Under Wayfinding you can also choose whether guidance uses the beacon, spoken instructions, or
both, and whether the autowalk key is available at all.
The comma-key enemy lock temporarily takes priority over a walking-guidance beacon and points
directly at the enemy transform. Turning enemy tracking off restores any route beacon that is still
active; the two systems no longer overwrite one another's target.

## Game bugs worked around

These are pre-existing defects in the game, not accessibility features. They are here
because each one obstructs the work, and each is toggleable in config.

**Intro video deadlock** (`Video / WatchdogEnabled`). `MMVideoPlayer.Update` can reach
neither of its exits when a video fails to render its first frame: the completion check
requires `videoPlayer.frame > 0`, and the skip handler is nested inside
`if (videoPlayer.isPlaying)` so the skip input is never even read. Meanwhile `Play`
enables the "Skip" prompt unconditionally. The result is a black screen with a Skip
prompt that does nothing, forever — unrecoverable, and completely opaque without sight.
`errorReceived` does not fire for this, because a null clip from a failed
`Resources.Load` is silent. The watchdog detects a video producing no frames and drives
the game's own `EndReached` to continue startup. `Video / SkipAllVideos` bypasses videos
entirely, which is reasonable since they carry no accessible content.

**Startup NullReferenceException flood** (`Workarounds / SuppressSkeletonLodSpam`).
`SkeletonAnimationLODGlobalManager.Update` dereferences `MonoSingleton<UIManager>.Instance`
without a null check, and it begins updating before `UIManager` exists. Because
`MonoSingleton.Instance` falls back to `Object.FindObjectOfType<T>()` when null, each
frame in that window costs a scene-wide scan, a thrown exception, a stack trace written
to disk, and a Unity crash-report upload. It stops on its own once `UIManager` appears.
We skip that update until then; the method body is only LOD quality selection.

## Roadmap

- [x] BepInEx plugin, speech provider stack (Prism, SAPI if Prism will not load), markup
      cleanup, hotkeys
- [x] Menu focus announcements with roles, states and positions
- [x] Verified in-game: NVDA speech audible, menu navigation reads correctly
- [x] Braille output alongside speech
- [x] Dialogue: speaker name, full line, choice summary, barks
- [x] Narration: full-screen quote cards, cutscene subtitles
- [x] Tutorial and popup body text
- [x] Walking guidance on the game's A* graph, with safe hotkeys verified against a
      runtime dump of the game's own bindings
- [x] Follower interaction wheel: entry context, live choice and modal input ownership
- [x] Objective HUD: new, updated, completed and failed objective announcements
- [x] Settings tabs and in-place slider, selector, and toggle change feedback
- [x] Twitch setup state, raffle/vote overlays, and core gameplay consequence announcements
- [x] Player health/fervour changes and on-demand status
- [x] Tarot reveal, choice, collection, reward, acquisition, and removal announcements
- [x] Inventory, quest log, rituals, sermon/weapon/curse wheels, doctrines, and upgrade trees
- [x] Base-building catalogue and live placement-grid announcements
- [ ] Base-building structure queries, inspection cursor and jump navigation
- [x] Audio beacons for navigation
- [x] Initial combat assistance: enemy radar/beacon plus dodge, wall, projectile, grenade,
      evade, combat-start, and room-clear feedback; runtime cue calibration is pending
- [x] Spoken in-game settings menu, with a switch and a volume for every individual cue
- [x] Learn sounds: a walkthrough that plays each cue, explains it, and demonstrates its
      directional encoding
- [x] Always-on proximity sounds for walls, items, interactables, characters, enemies and
      projectiles, off by default and individually configurable
- [x] Static-trap warning, and a cue vocabulary separated by material and rhythm rather than
      pitch alone
- [ ] Enemy-specific melee and beam coverage, and complete dungeon-combat coverage
- [ ] Hazard families beyond spike traps: lava, lightning, poison and the rest of the
      `Trap*` set

## Licensing / third-party

`lib/x64/prism.dll` is [Prism](https://github.com/ethindp/prism) 0.18.4, by Ethin Probst
and contributors, under the Mozilla Public License 2.0. It is not committed; the package
script says where to get it and checks it is the exact release build. Its notice and
licences are in `lib/LICENSE-PRISM.txt`, and `THIRD_PARTY_NOTICES.md` records why it ships.

`decomp/` (git-ignored) holds a decompilation of the installed game's assemblies, used
as reference only. It is not redistributable and must never be committed.
