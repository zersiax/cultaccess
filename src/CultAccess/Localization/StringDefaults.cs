using System;
using System.Collections.Generic;

namespace CultAccess.Localization
{
    /// <summary>
    /// Compiled-in English, the guaranteed baseline behind every override file.
    ///
    /// Keys are descriptive and namespaced by feature, never numbered: a translator working
    /// through this list should be able to tell what each line is for without running the
    /// game, and a key that moves feature should be renamed rather than silently reused.
    ///
    /// Placeholders are positional so word order belongs to the translation. Where a sentence
    /// varies by count, singular and plural are separate keys rather than an assembled
    /// fragment.
    /// </summary>
    internal static class StringDefaults
    {
        internal static readonly Dictionary<string, string> English =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                // Onboarding: what the game is currently waiting for.
                { "onboarding.indoctrinate", "Next step, indoctrinate your new follower" },
                {
                    "onboarding.indoctrinate_at_platform",
                    "Next step, go to the indoctrination platform and indoctrinate your new follower"
                },
                { "onboarding.shrine", "Next step, build a Shrine" },
                {
                    "onboarding.devotion",
                    "Next step, command a follower to worship at the Shrine, then collect Devotion"
                },
                { "onboarding.unknown", "Next step, {0}" },

                // Day and night cycle.
                { "day.new", "Day {0}." },
                { "day.new_with_restored", "Day {0}. {1} available." },
                { "day.nightfall", "Night falls." },
                { "day.status", "Day {0}, {1}" },
                { "day.status_with_countdown", "Day {0}, {1}, about {2} until {3}" },
                { "duration.second", "{0} second" },
                { "duration.seconds", "{0} seconds" },

                // Enterable buildings.
                { "entrance.open", "{0}, entrance, walk in without pressing Interact" },
                { "entrance.blocked", "{0}, entrance, blocked" },
                { "entrance.arrival_open", "At {0}. Walk into the doorway to go inside." },
                { "entrance.arrival_blocked", "Reached {0}. The doorway is blocked." },

                // Dungeon entrances gated on follower count.
                { "dungeon_door.requirement_one", "requires {0} follower; you have {1}" },
                { "dungeon_door.requirement_many", "requires {0} followers; you have {1}" },

                // Settings menu: structure and shared wording.
                { "config.title", "CultAccess settings" },
                { "config.item", "item" },
                { "config.submenu", "submenu" },
                { "config.on", "on" },
                { "config.off", "off" },
                { "config.percent", "{0} percent" },
                { "config.metres", "{0} metres" },
                { "config.seconds", "{0} seconds" },
                { "config.per_second", "{0} per second" },
                { "config.page_empty", "{0}. Nothing to change here." },
                { "config.page_items_one", "1 item" },
                { "config.page_items_many", "{0} items" },
                { "config.closed", "Settings closed." },
                { "config.nothing_to_do", "Nothing to do on this item." },
                { "config.no_detail", "No further explanation for this item." },
                { "config.currently_silent", "currently silent, because a switch above it is off" },
                {
                    "config.controls",
                    "Up and down move, and left and right change a value: arrow keys, W A S D, the " +
                    "D-pad or the left stick. Enter or A opens a section or runs an action. " +
                    "Backspace or B goes back, and closes the menu from the top. {0} closes it " +
                    "from anywhere. The game keeps running but the Lamb can't move while this is " +
                    "open, so open it when you are safe."
                },

                // Settings menu: the top-level sections.
                { "config.speech", "Speech" },
                { "config.speech.detail", "What the mod says out loud, and how much of it." },
                { "config.sounds", "Sounds" },
                { "config.sounds.detail", "Every sound the mod makes, each with its own switch and volume." },
                { "config.wayfinding", "Wayfinding" },
                { "config.wayfinding.detail", "How guidance reaches you while walking, and how far the scanner looks." },
                { "config.learn_sounds", "Learn sounds" },
                { "config.learn_sounds.detail", "Hear every cue and what it means. Moving through the list plays each one." },
                { "config.diagnostics", "Diagnostics" },
                { "config.diagnostics.detail", "Log files for reporting problems. Nothing here is ever spoken." },
                { "config.other_mods", "Other mods" },
                { "config.other_mods.detail", "Settings belonging to the other mods you have installed, grouped the way their own authors grouped them. Changes are written to that mod's own configuration file straight away." },
                { "config.other_mods.plugin_detail", "Plugin identifier {0}." },
                { "config.other_mods.section_detail", "{0} settings." },
                { "config.other_mods.range", "{0} to {1}" },
                { "config.other_mods.none", "No other mods expose any settings." },
                { "config.other_mods.unnamed_section", "General" },
                { "config.other_mods.unset", "not set" },
                { "config.other_mods.unreadable", "could not be read" },
                { "plugins.conflict_one", "One key used by another mod clashes with this mod. Details under Other mods in settings." },
                { "plugins.conflict_many", "{0} keys used by other mods clash with this mod. Details under Other mods in settings." },
                { "plugins.settings_menu_key", "settings menu navigation" },
                { "config.other_mods.conflicts", "Hotkey conflicts" },
                { "config.other_mods.conflicts_detail", "{0} keys that another mod and this mod both use." },
                { "config.warn_hotkey_conflicts", "Warn about hotkey conflicts" },
                { "config.warn_hotkey_conflicts.detail", "Say at startup how many of your other mods use a key this mod also uses. The detail is always available under Other mods, and in the log." },
                { "extinguish.sequence", "Extinguish. {0} prompts: {1}." },
                { "extinguish.sequence_one", "Extinguish. {0} prompt: {1}." },
                { "extinguish.failed", "Missed. The fire is still burning." },
                { "extinguish.unknown_button", "an unknown button" },
                { "extinguish.action_number", "action {0}" },
                { "drum.result", "Drum circle finished. {0} percent. The flock looks {1}." },
                { "drum.mood_enlightened", "enlightened" },
                { "drum.mood_happy", "happy" },
                { "drum.mood_normal", "unmoved" },
                { "drum.mood_unhappy", "unhappy" },
                { "drum.mood_angry", "angry" },
                { "kb.column", "Column" },
                { "kb.column_n", "Column {0}" },
                { "kb.empty", "empty" },
                { "kb.score", "scoring {0}" },
                { "kb.full", "full, no room" },
                { "kb.place", "place the {0} for {1}" },
                { "kb.place_destroys_one", "place the {0} for {1}, and destroy one {0} opposite" },
                { "kb.place_destroys", "place the {0} for {1}, and destroy {2} {0}s opposite" },
                { "kb.you", "You" },
                { "kb.opponent", "Opponent" },
                { "kb.side", "{0}, {1}." },
                { "kb.in_hand", "In hand, a {0}." },
                { "refinery.makes", "makes {0}" },
                { "refinery.costs", "costs {0}" },
                { "refinery.ingredient", "{0} {1}, you have {2}" },
                { "refinery.cannot_afford", "cannot afford" },
                { "refinery.queued", "queued" },
                { "refinery.refining", "refining now" },
                { "refinery.refining_progress", "refining now, {0} percent" },
                { "refinery.queue_empty", "Refinery. Nothing queued." },
                { "refinery.queue", "Refinery. {0} queued: {1}." },
                { "config.key_unbound", "not bound" },
                { "config.key_bound", "{0}" },
                { "config.key_capture", "Press the key you want. Escape cancels, Delete unbinds." },
                { "config.key_cancelled", "Unchanged." },
                { "plugins.unbound_one", "One key used by another mod clashed with this mod and has been unbound. Rebind it under Other mods in settings." },
                { "plugins.unbound_many", "{0} keys used by other mods clashed with this mod and have been unbound. Rebind them under Other mods in settings." },
                { "config.unbind_conflicts", "Unbind other mods' clashing keys" },
                { "config.unbind_conflicts.detail", "When another mod has taken a key this mod uses, clear that mod's binding at startup. Only their side is touched, and only ever cleared. Rebind it under Other mods." },

                // Settings menu: speech.
                { "config.speech_enabled", "Speech" },
                {
                    "config.speech_enabled.detail",
                    "Master switch for everything the mod says. Sounds are unaffected. The " +
                    "settings menu keeps speaking while this is off, so there is always a way " +
                    "to switch it back on."
                },
                { "config.verbosity", "Detail level" },
                {
                    "config.verbosity.detail",
                    "How much is said about each menu item. Low says the label alone. Normal adds " +
                    "the role, the state and the position, and is the one to play with. " +
                    "Diagnostic also ends every item with the game's internal name for it, such " +
                    "as MMButton Resume. That is only for sending a bug report, so switch back " +
                    "to normal afterwards. While it is on, the mod reminds you each time the " +
                    "game starts."
                },
                { "config.verbosity_low", "low" },
                { "config.verbosity_normal", "normal" },
                { "config.verbosity_diagnostic", "diagnostic, for bug reports" },
                { "startup.loaded", "Cult Access loaded, using {0}." },
                {
                    "startup.diagnostic_verbosity",
                    "Detail level is on diagnostic, so every menu item ends with the game's " +
                    "internal name. To play normally, set it back to normal under {0}, Speech."
                },
                { "config.braille", "Braille" },
                {
                    "config.braille.detail",
                    "Mirror announcements to a refreshable braille display through your screen " +
                    "reader. Harmless with no display attached."
                },
                { "config.menu_context", "Menu names" },
                { "config.menu_context.detail", "Say the menu name when focus moves into a different menu." },
                { "config.auto_read_panels", "Read panels automatically" },
                {
                    "config.auto_read_panels.detail",
                    "Read a panel's body text as it opens. With this off, panels are read only on " +
                    "demand."
                },
                { "config.interaction_prompts", "Interaction prompts" },
                { "config.interaction_prompts.detail", "Announce the prompt when you are close enough to interact with something." },
                { "config.notifications", "Notifications" },
                {
                    "config.notifications.detail",
                    "Read item pickups and transient status cards such as follower, quest, building " +
                    "and ritual notices."
                },
                { "config.barks", "Follower chatter" },
                {
                    "config.barks.detail",
                    "Read ambient one-liners from followers as you walk past. Queued, so they never " +
                    "cut off story dialogue."
                },
                { "config.player_state", "Health and fervour" },
                {
                    "config.player_state.detail",
                    "Announce live health and fervour gains, losses and refills. Rapid changes " +
                    "settle into one final value."
                },
                { "config.day_cycle", "Day and night" },
                { "config.day_cycle.detail", "Announce each new day and what it restores, and announce nightfall." },
                { "config.chore_progress", "Chore level-ups" },
                { "config.chore_progress.detail", "Announce chore level-ups. Individual experience awards stay silent." },
                { "config.onboarding", "Tutorial next step" },
                { "config.onboarding.detail", "Say the cult tutorial's next step whenever it changes." },
                { "config.combat_state", "Combat start and room clear" },
                { "config.combat_state.detail", "Speak the enemy count when combat starts, and say when the room is clear." },

                // Settings menu: sounds.
                { "config.all_sounds", "All sounds" },
                { "config.all_sounds.detail", "Master switch for every sound the mod makes. Speech is unaffected." },
                { "config.overall_volume", "Overall volume" },
                {
                    "config.overall_volume.detail",
                    "Scales every sound at once, so the whole set can be balanced against speech " +
                    "and the game's own audio. Individual cue volumes stay relative to each other."
                },
                { "config.combat_cues", "Combat cues" },
                {
                    "config.combat_cues.detail",
                    "Short sounds for things that must arrive faster than speech: dodges, walls, " +
                    "incoming attacks and traps."
                },
                { "config.always_on", "Always-on sounds" },
                {
                    "config.always_on.detail",
                    "Continuous quiet sounds for what is near you. Every category starts off. " +
                    "Volume falls away steeply with distance, so things are audible only when they " +
                    "are close."
                },
                { "config.minigame_cues", "Minigame cues" },
                { "config.minigame_cues.detail", "Timing sounds for minigames such as cooking." },
                { "config.wayfinding_cues", "Beacon" },
                { "config.wayfinding_cues.detail", "The repeating ping that locates whatever you are tracking." },
                { "config.all_combat_cues", "All combat cues" },
                {
                    "config.all_combat_cues.detail",
                    "Section switch. Turning it off also stops the detection work behind these " +
                    "cues, so it costs nothing to leave off."
                },
                { "config.all_always_on", "All always-on sounds" },
                {
                    "config.all_always_on.detail",
                    "Section switch for the whole always-on layer, without losing the individual " +
                    "category settings underneath."
                },
                { "config.all_minigame_cues", "All minigame cues" },
                { "config.all_minigame_cues.detail", "Section switch for minigame timing sounds." },
                { "config.all_wayfinding_cues", "Beacon on" },
                { "config.all_wayfinding_cues.detail", "Section switch for the navigation beacon." },
                { "config.ambient_budget", "Most sounds per second" },
                {
                    "config.ambient_budget.detail",
                    "Hard ceiling on how many always-on sounds may play per second across every " +
                    "category. Only reached in a crowded room; when it is, incoming fire keeps " +
                    "sounding and scenery does not."
                },
                { "config.cue_on", "On" },
                { "config.cue_on.detail", "Whether this cue plays at all." },
                { "config.cue_volume", "Volume" },
                { "config.cue_volume.detail", "Loudness of this cue, before the overall volume is applied." },
                { "config.cue_range", "Range" },
                {
                    "config.cue_range.detail",
                    "How far away this can still be heard. Volume falls off steeply inside it, so " +
                    "things stay quiet until you are close; this is the distance at which they go " +
                    "silent."
                },
                { "config.cue_repeat", "Repeat" },
                {
                    "config.cue_repeat.detail",
                    "How long between repeats for one source. Shorter is more present and more " +
                    "tiring."
                },
                { "config.cue_max_at_once", "Most at once" },
                {
                    "config.cue_max_at_once.detail",
                    "How many of these may sound at the same time, nearest first. This is what " +
                    "stops a busy room becoming a wash."
                },
                { "config.play_it", "Play it" },
                { "config.play_it.detail", "Play this cue once, straight ahead." },
                { "config.hear_it_move", "Hear it move" },
                {
                    "config.hear_it_move.detail",
                    "Play this cue at the left, centre and right, then low, level and high. Left " +
                    "and right is stereo position; the pitch change is vertical aim, not distance."
                },

                // Settings menu: wayfinding.
                { "config.guidance_mode", "Guidance" },
                {
                    "config.guidance_mode.detail",
                    "Which channels guide you while walking guidance is running. Refusals, arrivals " +
                    "and the direction key always speak, whichever you choose."
                },
                { "config.mode_beacon_and_speech", "beacon and speech" },
                { "config.mode_beacon_only", "beacon only" },
                { "config.mode_speech_only", "speech only" },
                { "config.autowalk", "Autowalk" },
                {
                    "config.autowalk.detail",
                    "Whether the autowalk key can walk you along the route guidance is " +
                    "announcing. It never starts on its own and always needs the key pressed " +
                    "for that journey, and your own movement keys take priority while held. " +
                    "Turn this off if you would rather the mod could not move your character."
                },
                { "config.beacon_cues", "Beacon sound" },
                { "config.beacon_cues.detail", "The beacon's own switch and volume." },
                { "config.announce_interval", "Repeat guidance every" },
                {
                    "config.announce_interval.detail",
                    "How long between automatic repeats of the current walking instruction. " +
                    "Guidance is always available on demand as well."
                },
                { "config.scan_radius", "Scanner range" },
                { "config.scan_radius.detail", "How far to look for interactable things when scanning." },
                { "config.enemy_range", "Enemy range" },
                { "config.enemy_range.detail", "How far to look for enemies when listing them or locking the beacon." },
                { "config.projectile_horizon", "Projectile warning lead" },
                {
                    "config.projectile_horizon.detail",
                    "How far ahead to warn about a predicted projectile hit. Raise it if warnings " +
                    "arrive too late; lower it if they are too eager."
                },
                { "config.cooking_lead", "Cooking cue lead" },
                {
                    "config.cooking_lead.detail",
                    "How far ahead of the cooking success window the timing cue sounds. Raise it if " +
                    "you are landing burned; lower it if you are landing undercooked."
                },

                // Settings menu: diagnostics. Log only, never spoken.
                { "config.log_navigation", "Log navigation" },
                {
                    "config.log_navigation.detail",
                    "Record tracked positions, routes, blockers and beacon targets in the log file."
                },
                { "config.log_combat", "Log combat" },
                {
                    "config.log_combat.detail",
                    "Record dodge corridors, wall contacts, predicted threats, trap telegraphs and " +
                    "damage in the log file."
                },
                { "config.log_dialogue", "Log dialogue" },
                { "config.log_dialogue.detail", "Record every dialogue line the mod sees and which hook caught it." },
                { "config.log_scan", "Log scan candidates" },
                {
                    "config.log_scan.detail",
                    "Record characters that had to be named from their object name because no label " +
                    "existed."
                },
                { "config.log_bindings", "Log game key bindings" },
                { "config.log_bindings.detail", "Once per run, record every keyboard key the game itself binds." },

                // Cue names and explanations. Used by the menu and by Learn sounds.
                { "cue.beacon", "Beacon" },
                {
                    "cue.beacon.detail",
                    "A repeating ping locating whatever you are tracking. It has three fixed notes, " +
                    "not a sliding one: a high note means the target is ahead of you, which is up " +
                    "the screen, which is the way W walks; a much lower note means it is behind " +
                    "you, down the screen; and a middle note means it is off to one side, with left " +
                    "and right carried by the stereo position. None of the notes means distance. " +
                    "Only the ping rate carries distance, speeding up as you close in, so very fast " +
                    "means you are on top of it."
                },
                { "cue.wall_near", "Wall ahead" },
                {
                    "cue.wall_near.detail",
                    "A low pulse when a wall or other solid object lies in the direction you are " +
                    "moving. It speeds up as the obstacle gets closer, and stays silent for walls " +
                    "you are not walking toward."
                },
                { "cue.wall_blocked", "Wall contact" },
                { "cue.wall_blocked.detail", "A broad percussive knock the moment you make contact with solid geometry." },
                { "cue.dodge_direction", "Dodge direction" },
                {
                    "cue.dodge_direction.detail",
                    "Where a dodge is taking you. A soft band of noise, panned and pitched to the " +
                    "direction you are about to travel. Deliberately one of the quietest sounds the " +
                    "mod makes: it reports something that has already happened and there is nothing " +
                    "to react to. It plays only when you dodged with no movement held, so the " +
                    "Lamb's facing decided the direction and you had no way to know it; a dodge you " +
                    "aimed yourself stays silent."
                },
                { "cue.dodge_blocked", "Dodge into a wall" },
                {
                    "cue.dodge_blocked.detail",
                    "The dodge burst followed by a knock, meaning the path the dodge is taking you " +
                    "along runs into solid geometry. Also fires as the dodge starts."
                },
                { "cue.melee_threat", "Melee wind-up" },
                {
                    "cue.melee_threat.detail",
                    "A harsh falling buzz at an enemy's melee wind-up, positioned at the attacker, " +
                    "before its damage becomes real. Deliberately the most aggressive sound in the " +
                    "set alongside the trap: the attacker is already within reach of you, so this " +
                    "is not a sound meant to be pleasant or easy to ignore."
                },
                { "cue.projectile_threat", "Incoming shot" },
                {
                    "cue.projectile_threat.detail",
                    "A harsh double buzz for a hostile projectile whose path is predicted to hit " +
                    "you. A volley produces one warning for the most imminent shot rather than one " +
                    "per shot. It shares its urgency with the other damage warnings on purpose: " +
                    "they all mean move."
                },
                { "cue.area_threat", "Danger area" },
                {
                    "cue.area_threat.detail",
                    "A lower double buzz at a grenade landing area, played when you are predicted " +
                    "to be standing inside it. Unlike the melee and shot warnings it is positioned " +
                    "at your own feet rather than at something across the room, because that is " +
                    "where the danger is."
                },
                { "cue.static_trap", "Static trap" },
                {
                    "cue.static_trap.detail",
                    "A metallic rattle when a trap such as a spike trap has triggered under you. It " +
                    "fires at the start of the trap's own wind-up, about half a second before " +
                    "damage, and it is the loudest cue in the set. The only useful response is to " +
                    "leave."
                },
                { "cue.dodge_avoided_hit", "Dodge avoided a hit" },
                {
                    "cue.evaded.detail",
                    "Two rising notes confirming that a dodge actually rejected an incoming hit. It " +
                    "sounds once per dodge."
                },
                { "cue.timing_window", "Timing window open" },
                {
                    "cue.timing_window.detail",
                    "A steady tone held for exactly as long as a minigame success window is open, " +
                    "such as cooking. Press while you can hear it."
                },
                { "cue.timing_chirp", "Timing edge" },
                {
                    "cue.timing_chirp.detail",
                    "A short chirp as a minigame timing window is entered, for when the sustained " +
                    "tone is switched off."
                },
                { "cue.ambient_wall", "Wall tones" },
                {
                    "cue.ambient_wall.detail",
                    "A continuous ring of quiet tones for the solid geometry around you, in eight " +
                    "directions at once. The tones sustain rather than repeating, which is what " +
                    "makes a doorway findable: walking past a gap in a wall is a sound stopping, " +
                    "not a beat that failed to arrive. Follow a wall, and the opening is the moment " +
                    "that side goes quiet. How much of the direction you hear as a note rather than " +
                    "as a position around you is up to you, under Wall notes."
                },
                { "cue.ambient_item", "Items" },
                { "cue.ambient_item.detail", "Always-on ticks for dropped items and hearts lying near you." },
                { "cue.ambient_interactable", "Interactables" },
                { "cue.ambient_interactable.detail", "Always-on hums for objects near you that you could press Interact on." },
                { "cue.ambient_npc", "Characters" },
                { "cue.ambient_npc.detail", "Always-on tones for followers and other characters near you." },
                { "cue.ambient_enemy", "Enemies" },
                {
                    "cue.ambient_enemy.detail",
                    "Always-on low tones for living hostiles near you. Reaches further and repeats " +
                    "faster than the other categories."
                },
                { "cue.ambient_projectile", "Projectiles in the air" },
                {
                    "cue.ambient_projectile.detail",
                    "Always-on ticks for every hostile projectile in flight near you, for " +
                    "bullet-hell patterns where one warning per shot would arrive too late to help."
                },
                { "config.cue_update", "Update rate" },
                {
                    "config.cue_update.detail",
                    "How often the surrounding geometry is re-measured. The tones themselves never " +
                    "stop and start, so this is responsiveness while walking, not how often a sound " +
                    "plays."
                },
                { "config.sound_folder", "Where to put your own sounds" },
                {
                    "config.sound_folder.detail",
                    "Speak the folder to drop replacement sound files into. Every cue can be " +
                    "replaced by putting a file with its name there; anything you do not replace " +
                    "keeps the built-in sound."
                },
                {
                    "config.sound_folder_is",
                    "Put your own sound files in {0}. Name each file after the cue it replaces, " +
                    "ending in .wav, .ogg or .mp3. Learn sounds says the file name for the cue you " +
                    "are on."
                },
                { "config.sound_file_name", "Replacement file name: {0}" },
                {
                    "cue.dodge_avoided_hit.detail",
                    "Two rising notes meaning a dodge just saved you from damage. Dodging makes the " +
                    "Lamb briefly untouchable, and the game throws away any hit that lands during " +
                    "it; this sounds only when that actually happened, once per dodge. So it " +
                    "answers a different question from the dodge direction cue: that one says where " +
                    "you went as you go, and this one says the dodge was worth it, after the fact. " +
                    "Hearing nothing after a dodge means nothing was going to hit you anyway."
                },
                // Cult-wide bars. All four read high-is-good, because that is how the game
                // itself draws them: a full bar is a healthy cult in every case.
                { "cult.faith", "Faith" },
                { "cult.food", "Food" },
                { "cult.cleanliness", "Cleanliness" },
                { "cult.warmth", "Warmth" },
                { "cult.bar", "{0} {1} percent" },
                { "cult.bar_locked", "{0} locked at {1} percent" },
                { "cult.follower", "{0} follower" },
                { "cult.followers", "{0} followers" },
                { "cult.population_with_dead", "{0}, {1} dead" },
                { "cult.not_started", "The cult has no bars yet." },
                { "cult.unavailable", "Cult status unavailable" },
                { "cult.alert", "{0} low" },
                { "cult.low", "{0} low, {1} percent." },
                { "cult.low_with_consequence", "{0} low, {1} percent. {2}" },
                { "cult.recovered", "{0} back up, {1} percent." },
                { "cult.locked", "{0} is locked and cannot change." },
                { "cult.unlocked", "{0} can change again." },
                {
                    "cult.consequence_faith",
                    "Followers will start to dissent."
                },
                { "cult.consequence_food", "Followers will start to starve." },
                { "cult.consequence_cleanliness", "Followers will start to fall ill." },
                { "cult.faith_rose", "Faith up {0}, now {1} percent" },
                { "cult.faith_fell", "Faith down {0}, now {1} percent" },
                { "cult.faith_locked_no_change", "Faith is locked, so nothing changed" },

                // One follower: the tiles on every picker, and the follower key.
                { "follower.unknown", "Follower details unavailable" },
                { "follower.none", "No follower nearby" },
                { "follower.dead", "dead" },
                { "follower.level", "level {0}" },
                { "follower.loyalty", "loyalty {0} percent" },
                { "follower.food", "food {0} percent" },
                { "follower.health", "health {0} percent" },
                { "follower.pleasure", "pleasure {0} percent" },
                { "follower.unavailable", "unavailable, {0}" },
                { "follower.unavailable_plain", "unavailable" },
                { "follower.needs", "needs {0}" },
                { "follower.doing", "doing {0}" },
                { "follower.trait", "{0} trait" },
                { "follower.traits", "{0} traits" },
                { "follower.disciple", "disciple" },
                { "follower.married_to_you", "married to you" },
                { "follower.spouse", "married to {0}" },
                { "follower.age", "age {0}" },
                { "follower.member_new", "new to the cult" },
                { "follower.member_day", "in the cult {0} day" },
                { "follower.member_days", "in the cult {0} days" },
                { "follower.cult_trait", "cult trait" },
                { "follower.thought_up", "faith up" },
                { "follower.thought_up_lot", "faith up a lot" },
                { "follower.thought_down", "faith down" },
                { "follower.thought_down_lot", "faith down a lot" },

                { "config.cult_status", "Announce cult bar warnings" },
                {
                    "config.cult_status.detail",
                    "Say when the cult's faith, food, cleanliness or warmth drops below a " +
                    "quarter full, and when it climbs back. This is not cosmetic. Below that " +
                    "line the game picks a follower at random and turns them into a dissenter, " +
                    "or makes them starve, or makes them ill, and it warns sighted players by " +
                    "making the bar pulse. It also says when a ritual freezes a bar so it " +
                    "cannot change."
                },
                { "config.cult_in_where_am_i", "Cult warning in where am I" },
                {
                    "config.cult_in_where_am_i.detail",
                    "Add a short reminder of which cult bars are low to the where-am-I key. It " +
                    "adds nothing at all while every bar is healthy, so it usually costs no " +
                    "words. Turn it off to keep that key to your own health and fervour; the " +
                    "cult status key still reads all four bars in full."
                },

                // How a follower is identified in a list: the name first, then the form and
                // level that tell two of them apart across a base.
                { "follower.identity_species_level", "{0} the level {1} {2}" },
                { "follower.identity_species", "{0} the {1}" },
                { "follower.identity_level", "{0}, level {1}" },

                // The one thing worth walking over for. Where the game already has a word for
                // it these are only the fallback, used when the term is untranslated.
                { "follower.headline_catch", "leaving the cult, catch them" },
                { "follower.headline_sin", "sin to absolve" },
                { "follower.headline_quest", "quest to complete" },
                { "follower.headline_reward", "reward to collect" },
                { "follower.headline_attention", "wants you" },

                // A follower who has walked over to ask for something. The game types each of
                // these on the task and then shows one generic bubble for all of them.
                { "follower.complaint_hunger", "is hungry" },
                { "follower.complaint_homeless", "has nowhere to live" },
                { "follower.complaint_sick", "is ill" },
                { "follower.complaint_level_up", "is ready to level up" },
                { "follower.complaint_better_house", "wants a better house" },
                { "follower.complaint_first_meeting", "wants to introduce themselves" },
                { "follower.complaint_grateful", "is grateful" },
                { "follower.complaint_give_quest", "has a quest for you" },
                { "follower.complaint_completed_quest", "has finished a quest" },
                { "follower.complaint_failed_quest", "failed a quest" },
                { "follower.complaint_onboarding", "has something to show you" },
                { "follower.complaint_twitch", "has a message from Twitch chat" },
                { "follower.complaint_speak", "wants to talk" },

                // The speech-bubble icons, which carry no text of their own.
                { "follower.bubble_food", "wants food" },
                { "follower.bubble_home", "wants a home" },
                { "follower.bubble_help", "wants your attention" },
                { "follower.bubble_starving", "is starving" },
                { "follower.bubble_ill", "is ill" },
                { "follower.bubble_sin", "has sin to absolve" },
                { "follower.bubble_ready", "is ready" },
                { "follower.bubble_twitch", "has a message from Twitch chat" },
                { "follower.bubble_dissent", "is spreading dissent" },
                { "follower.bubble_dissent_argue", "is arguing about dissent" },
                { "follower.bubble_meat", "is upset about the meat you served" },
                { "follower.request", "{0} {1}." },
                { "follower.request_located", "{0} {1}. {2}, {3}." },

                { "config.follower_requests", "Announce follower requests" },
                {
                    "config.follower_requests.detail",
                    "Say what a follower wants when they put a speech bubble over their head. " +
                    "That bubble is an icon and a sound with no text in it, so the sound " +
                    "already reaches you and its meaning does not. A follower who has crossed " +
                    "the base to find you is named along with the reason the game recorded, " +
                    "which is more than the bubble itself shows. Only followers inside the " +
                    "scan radius are reported, and each repeats at most once every 45 seconds " +
                    "however long they keep asking."
                },

                // The two cult pages: the Cult tab of the player menu, and the Cult page
                // behind the Doctrine menu. Each number is a bare digit on screen with only a
                // picture beside it, so each has to be named.
                { "cult.named", "{0}." },
                { "cult.home", "{0} home" },
                { "cult.homes", "{0} homes" },
                { "cult.stat_total_followers", "{0} followers ever" },
                { "cult.stat_murders", "{0} murdered" },
                { "cult.stat_starved", "{0} starved to death" },
                { "cult.stat_sacrifices", "{0} sacrificed" },
                { "cult.stat_natural_deaths", "{0} died naturally" },
                { "cult.stat_crusades", "{0} crusades" },
                { "cult.stat_player_deaths", "you have died {0} times" },
                { "cult.stat_kills", "{0} enemies killed" },
                { "cult.stat_winters", "{0} winters survived" },

                { "config.log_follower_wheel", "Log follower command wheels" },
                {
                    "config.log_follower_wheel.detail",
                    "Record what state a follower was in when their command wheel opened, which " +
                    "commands it offered, and which doctrines are unlocked. The game builds a " +
                    "different wheel for a sleeping, drunk, dissenting or zombie follower, so a " +
                    "command you cannot find may be locked or may simply be on another wheel, " +
                    "and the two look identical from the outside. Nothing is spoken."
                },

                { "cult.faith_history_up", "faith up {0}" },
                { "cult.faith_history_down", "faith down {0}" },

                { "autowalk.controller_unavailable", "Autowalk is unavailable here. Use the movement controls to walk." },
                { "autowalk.input_unavailable", "Autowalk stopped. The game's movement controls are unavailable." },
                { "autowalk.no_progress", "Autowalk stopped. Not making progress." },
                {
                    "autowalk.blocked",
                    "Autowalk stopped. Scenery to the {0} is in the way; step around it."
                },
                {
                    "autowalk.blocked_plain",
                    "Autowalk stopped. Scenery is in the way; step around it."
                },

                { "route.blocked", "Blocked that way." },

                { "config.wall_notes", "Wall notes" },
                {
                    "config.wall_notes.detail",
                    "How much of a wall tone's direction you hear as a note rather than as a " +
                    "position in the stereo field. All notes gives every screen height its own " +
                    "note. Three notes puts a high note on everything up-screen and a low note on " +
                    "everything down-screen, with one note shared by both sides, so pitch is spent " +
                    "only where panning cannot help. Two notes tells the sides apart from straight " +
                    "ahead and behind. One note leaves direction entirely to panning, which means " +
                    "north and south will sound the same."
                },
                { "config.wall_notes_all", "all notes" },
                { "config.wall_notes_one", "one note" },
                { "config.wall_notes_two", "two notes" },
                { "config.wall_notes_hrtf", "three notes" },
                { "config.melee_reaction", "Melee cue lead" },
                {
                    "config.melee_reaction.detail",
                    "How long before the ideal dodge moment the melee warning sounds, to allow for " +
                    "hearing it and pressing the button. The cue deliberately does not fire when " +
                    "the enemy starts its attack: a wind-up lasts half a second and a dodge only " +
                    "protects you for three tenths, so dodging the moment the attack begins leaves " +
                    "you exposed when it lands. The cue is timed so that dodging when you hear it " +
                    "puts you inside the impact. Raise it if you keep dodging late, lower it if you " +
                    "keep dodging early."
                },
                { "config.wall_ring", "Wall directions" },
                {
                    "config.wall_ring.detail",
                    "How many directions the wall tones listen in. Eight includes the diagonals. " +
                    "Four is north, east, south and west only, which is quieter and can make a " +
                    "doorway sharper: most walls run straight, so a diagonal usually reports the " +
                    "same wall as its neighbour from further away, and hearing it go quiet in three " +
                    "stages instead of one blurs the gap you are listening for. The diagonals are " +
                    "worth more on angled walls and inside corners. Try both against a real wall."
                },
                { "config.wall_ring_four", "four, no diagonals" },
                { "config.wall_ring_eight", "eight, with diagonals" },
                { "config.log_frame_budget", "Log frame timing" },
                {
                    "config.log_frame_budget.detail",
                    "Measure how long the mod's own work takes each frame and record a summary " +
                    "every ten seconds, but only when something took longer than four milliseconds. " +
                    "This turns a feeling that the game is lagging into a number. It cannot see the " +
                    "parts of the mod that run inside the game's own code, so if these numbers stay " +
                    "small while the game still stutters, that is worth knowing too."
                },

                // The game's own menus: tabs, and buttons it draws only as pictures.
                { "menu.tab", "{0} tab, {1} of {2}" },
                { "menu.tab_selected", "{0} tab, selected, {1} of {2}" },
                { "menu.first_tab", "First tab." },
                { "menu.last_tab", "Last tab." },
                { "menu.button.comic", "Comic" },
                { "menu.button.discord", "Join the Discord, opens your web browser" },
                { "menu.button.report_bug", "Report a bug" },
                { "menu.store", "Store" },
                { "menu.store_ad", "{0}, button, {1}. Opens your web browser." },
                { "menu.store_ad_plain", "{0}, button. Opens your web browser." },
                { "menu.dlc_owned", "{0}, owned" },
                { "menu.dlc_not_owned", "{0}, not owned, button. Opens its store page in the Steam overlay." },
                { "pause.seed", "Seed {0}" },

                // Achievements.
                { "achievement.unlocked", "{0}, unlocked, {1} of {2}" },
                { "achievement.locked", "{0}, locked, {1} of {2}" },
                { "achievement.with_description", "{0}. {1}" },

                // The inventory page's three sections.
                { "inventory.currency", "Currency and resources" },
                { "inventory.food", "Food" },
                { "inventory.items", "Items" },
                { "inventory.section_empty", "{0}, none" },
                { "inventory.section_one", "{0}, 1 kind" },
                { "inventory.section_many", "{0}, {1} kinds" },

                // Fishing.
                { "fishing.start", "Fishing. {0} fish in the water. Hold {1} to charge the cast and let go to cast. While you hold, a steady tone means letting go now lands near a fish. {2} stops." },
                { "fishing.start_auto", "Fishing. Auto Fish is on, so the game casts and reels for you. {0} stops." },
                { "fishing.line_in", "Line in the water. Wait for a bite." },
                { "fishing.fish_coming", "A fish is coming." },
                { "fishing.lost_interest", "The fish lost interest." },
                { "fishing.nothing_near", "Nothing is near the hook. Hold {0} to reel in, then cast again." },
                { "fishing.fish_on", "Fish on! Hold {0} to push the needle up and let go to let it fall. Keep it in the zone: a steady tone means inside, high beeps too high, low beeps too low." },
                { "fishing.fish_on_auto", "Fish on! Auto Fish is reeling it in." },
                { "fishing.slipping", "It's slipping away." },
                { "fishing.caught", "Caught {0}!" },
                { "fishing.a_fish", "a fish" },
                { "fishing.got_away", "It got away." },
                { "fishing.reeled_in", "Reeled in. Nothing bit." },
                { "fishing.stopped", "Stopped fishing." },

                // Game menu controls: the role, state and keys said after each item's label.
                { "control.on", "on" },
                { "control.off", "off" },
                { "control.button", "button" },
                { "control.slider", "slider" },
                { "control.unavailable", "unavailable" },
                { "control.unlocked", "unlocked" },
                { "control.locked", "locked" },
                { "control.toggle", "{0}, {1} to toggle" },
                { "control.choice", "{0}, {1} of {2}" },
                { "control.choice_hint", "{0}, {1} and {2} change" },
                { "control.slider_hint", "{0}, {1} and {2} adjust" },
                { "control.slider_value", "slider, {0}" },
                { "control.slider_percent", "slider, {0} percent" },
                { "control.dropdown", "dropdown, {0} options" },
                { "control.key_left", "left" },
                { "control.key_right", "right" },
                { "control.key_confirm", "confirm" },
                { "control.key_back", "back" },
                { "control.key_page_left", "page left" },
                { "control.key_page_right", "page right" },
                { "control.key_interact", "Interact" },
                { "text.sentences", "{0}. {1}" },
                { "menu.no_focus", "No menu focus." },

                // The game's Settings screen.
                { "settings.title", "Settings" },
                { "settings.context", "Settings. {0}. {1} previous tab, {2} next tab" },
                { "settings.tab", "{0} tab" },
                { "settings.tab_position", "{0} tab, {1} of {2}" },
                { "settings.current_tab", "Current" },

                // The route choice between dungeon rooms. {0} is the accept key, {1} the back key.
                { "map.route_context", "Choose your next route. Use direction keys to review choices. {0} accepts" },
                {
                    "map.route_context_back",
                    "Choose your next route. Use direction keys to review choices. {0} accepts. {1} goes back"
                },

                // Reading the open panel on demand.
                { "panel.none", "No panel open." },
                { "panel.no_text", "No readable text on this panel." },
                { "panel.no_run_summary", "No run summary available yet." },
                { "panel.no_tutorial_page", "No tutorial page available yet." },

                // The inventory and the player details page.
                {
                    "inventory.context",
                    "Inventory. Direction keys review items. {0} and {1} switch player pages. {2} closes"
                },
                {
                    "inventory.player_context",
                    "Player details. Direction keys review equipment and effects. {0} and {1} switch player pages. {2} closes"
                },
                { "inventory.item", "{0}, {1} owned" },
                { "inventory.position_currency", "currency and resources item {0} of {1}" },
                { "inventory.position_food", "food item {0} of {1}" },
                { "inventory.position_items", "items item {0} of {1}" },
                { "inventory.position_choice", "choice item {0} of {1}" },
                { "inventory.read_only", "Read only" },
                { "inventory.no_weapon", "No weapon equipped" },
                { "inventory.no_curse", "No curse equipped" },
                { "inventory.no_relic", "No relic equipped" },
                { "inventory.role_weapon", "equipped weapon" },
                { "inventory.role_curse", "equipped curse" },
                { "inventory.role_relic", "equipped relic" },
                { "inventory.role_active_relic", "active relic effect" },
                { "inventory.role_fleece", "equipped fleece" },
                { "inventory.role_crown", "crown ability" },
                { "inventory.named_role", "{0}, {1}" },
                { "inventory.named_role_level", "{0}, {1}, level {2}" },
                { "inventory.named_role_state", "{0}, {1}, {2}" },
                { "inventory.fleece_number", "Fleece {0}" },
                { "inventory.talisman", "Holy Talisman fragments, {0} of {1}" },
                { "inventory.commandment_stone", "Commandment Stone, {0} of {1} fragments" },
                { "inventory.commandment_stone_done", "Commandment Stone, all standard doctrines declared" },

                // Cooking. {0} in the menu lines is the interact key.
                {
                    "cooking.menu_auto",
                    "Cooking menu. Auto Cook is on. Starting the queue completes the timing challenge automatically"
                },
                {
                    "cooking.menu_manual",
                    "Cooking menu. Auto Cook is off. Starting the queue opens a timing challenge. A rising cue marks the success window; press {0} on the cue. Auto Cook can be enabled in Settings, Accessibility"
                },
                { "cooking.count_one", "{0} meal" },
                { "cooking.count_many", "{0} meals" },
                {
                    "cooking.started_auto",
                    "Cooking started. {0}. Current, {1}. Auto Cook is on; timing will complete automatically."
                },
                {
                    "cooking.started_manual",
                    "Cooking started. {0}. Current, {1}. Auto Cook is off. A rising cue marks the success window; press {2} on the cue."
                },
                { "cooking.cooked", "Cooked {0}" },
                { "cooking.undercooked", "Undercooked {0}; produced {1}" },
                { "cooking.burned", "Burned {0}; produced {1}" },
                { "cooking.a_meal", "meal" },
                { "cooking.complete", "Cooking complete" },
                { "cooking.remaining", "{0} remaining. Next, {1}" },
                { "cooking.finished_one", "Meal finished" },

                // Tailoring. {0} in the menu lines is the interact key.
                {
                    "crafting.menu_auto",
                    "Tailor menu. Auto Craft is on. Starting the queue completes the timing wheel automatically"
                },
                {
                    "crafting.menu_manual",
                    "Tailor menu. Auto Craft is off. Starting the queue opens a timing wheel. A rising cue marks each target; press {0} on the cue. Auto Craft can be enabled in Settings, Accessibility"
                },
                { "crafting.count_one", "{0} item" },
                { "crafting.count_many", "{0} items" },
                {
                    "crafting.started_auto",
                    "Crafting started. {0}. Current, {1}. Auto Craft is on; timing targets will complete automatically."
                },
                {
                    "crafting.started_manual",
                    "Crafting started. {0}. Current, {1}. Auto Craft is off. A rising cue marks each target; press {2} on the cue."
                },
                { "crafting.crafted", "Crafted {0}" },
                {
                    "crafting.failed",
                    "Crafting failed for {0}; half of each material cost, rounded down, was returned"
                },
                { "crafting.a_clothing", "clothing" },
                { "crafting.complete", "Crafting complete" },
                { "crafting.remaining", "{0} remaining. Next, {1}" },
                { "crafting.finished_one", "Item finished" },
                { "minigame.result", "{0}. {1}." },

                // The cooking fire's recipe list.
                { "kitchen.added", "Added {0}" },
                { "kitchen.undiscovered", "Undiscovered recipe, {0}" },
                { "kitchen.available", "available" },
                { "kitchen.missing_ingredients", "not enough ingredients" },
                { "kitchen.stars_one", "{0} hunger star" },
                { "kitchen.stars_many", "{0} hunger stars" },
                { "kitchen.details_unavailable", "Recipe, details unavailable" },
                { "kitchen.ingredient", "{0} {1}, have {2}" },
                { "kitchen.needs", "needs {0}" },
                { "kitchen.position", "recipe {0} of {1}" },

                // Ranch animals (Woolhaven). The game shows these states as icons over the animal.
                { "animal.dead", "dead" },
                { "animal.starving", "starving" },
                { "animal.injured", "injured" },
                { "animal.feral", "feral" },
                { "animal.stinky", "stinky" },
                { "animal.name_level", "{0}, level {1}" },
                { "animal.bars", "hunger {0} percent, adoration {1} percent" },
                { "animal.bars_age", "{0}, {1}" },
                { "animal.age", "age {0}" },
                { "animal.prompt_with_warnings", "{0}, {1}" },

                // The follower and animal command wheel. {0} in the key lines is the confirm key.
                { "wheel.follower_heading", "Assign work to {0}." },
                { "wheel.follower_heading_unnamed", "Assign follower work." },
                { "wheel.animal_heading", "Commands for {0}." },
                { "wheel.controls", "Hold W, A, S, or D to select. Press {0} while continuing to hold the direction." },
                { "wheel.back", "{0} goes back." },
                { "wheel.required", "A choice is required." },
                { "wheel.released", "No option selected. Keep a direction held while pressing {0}." },
                {
                    "wheel.no_selection",
                    "No option selected. Hold W, A, S, or D, then press {0} while continuing to hold the direction."
                },
                {
                    "wheel.help_follower",
                    "Follower command wheel. Hold W, A, S, or D to hear and select an option. Press {0} while continuing to hold that direction. {1} repeats the current option. {2}"
                },
                {
                    "wheel.help_animal",
                    "Animal command wheel. Hold W, A, S, or D to hear and select an option. Press {0} while continuing to hold that direction. {1} repeats the current option. {2}"
                },
                { "wheel.help_required", "This choice cannot be cancelled." },
                { "wheel.choices_one", "{0} choice" },
                { "wheel.choices_many", "{0} choices" },
                { "wheel.choices", "{0}." },
                { "wheel.choices_named", "{0}: {1}." },

                // Ranch menus (Woolhaven).
                { "ranch.empty_slot", "Empty slot" },
                { "ranch.over_capacity", "over capacity" },
                { "ranch.yields", "harvest {0}, meat {1}" },
                { "ranch.favourite_food", "favourite food {0}" },
                { "ranch.assign_locked", "{0}, locked" },
                { "ranch.assign_owned", "{0}, {1} owned" },
                { "ranch.assign_none", "{0}, none owned" },
                { "ranch.position", "{0} of {1}" },

                // Warmth and the furnace (Woolhaven).
                {
                    "cult.consequence_warmth",
                    "Warmth is the furnace's fuel. If it runs out in winter, followers can get cold and stop working."
                },
                { "cult.furnace_empty", "The furnace is out of fuel. Followers can get cold and stop working." },
                { "cult.furnace_refilled", "The furnace has fuel again." },

                // Seasons and blizzards (Woolhaven). {0} in the day lines is the season's name.
                { "season.day", "{0}, day {1} of {2}." },
                { "season.day_severity", "{0}, day {1} of {2}, severity {3}." },
                { "season.clause", "{0} {1}" },
                { "season.blizzard_now", "A blizzard is raging." },
                { "season.blizzard_none", "No blizzard in the next {0} days." },
                { "season.blizzard_due", "A blizzard is due now." },
                { "season.blizzard_within_day", "A blizzard is coming within a day." },
                { "season.blizzard_in_one", "Next blizzard in about {0} day." },
                { "season.blizzard_in_many", "Next blizzard in about {0} days." },
                { "season.winter_began", "{0} has begun." },
                { "season.severity", "Severity {0}." },
                { "season.blizzard_ended", "The blizzard has passed." },

                // World map and the Woolhaven map.
                { "map.available", "available" },
                { "map.completed", "completed" },
                { "map.locked", "locked" },
                { "map.unrevealed", "not yet revealed" },
                { "map.preview", "preview" },
                { "map.position", "location {0} of {1}" },
                { "map.paths_from", "path from {0}" },

                // Follower actions: what nearby followers visibly do. {0} in the line frames is a follower's name or a count.
                { "config.follower_actions", "Describe follower actions" },
                {
                    "config.follower_actions.detail",
                    "Say what nearby followers are visibly doing: reading, sunbathing, dancing, chatting, eating, praying, vomiting, sneaking around, and how they react to things. Many of these make a sound, and hearing the words with it teaches what the sound means. Work and chores are left out. Several followers doing the same thing at once are said as one line, and the same follower is not described again for a while."
                },
                { "config.follower_action_range", "Follower action range" },
                {
                    "config.follower_action_range.detail",
                    "How close a follower must be for their actions to be described. Lower it if descriptions come too often."
                },
                { "follower_action.one", "{0} is {1}." },
                { "follower_action.many", "{0} followers are {1}." },
                { "follower_action.react_one", "{0} reacts to {1}, {2}." },
                { "follower_action.react_many", "{0} followers react to {1}, {2}." },
                { "follower_action.friends", "{0} and {1} are now friends." },
                { "follower_action.lovers", "{0} and {1} are now lovers." },
                { "follower_action.enemies", "{0} and {1} are now enemies." },
                { "follower_action.one_with", "{0} is {1} with {2}." },
                { "follower_action.aerobics", "doing aerobics" },
                { "follower_action.arguing", "arguing" },
                { "follower_action.bartending", "mixing drinks" },
                { "follower_action.bed_rest", "resting in bed" },
                { "follower_action.blowing_hands", "blowing on their hands" },
                { "follower_action.booing", "booing" },
                { "follower_action.bullied", "being bullied" },
                { "follower_action.calming_down", "calming down" },
                { "follower_action.chatting", "chatting" },
                { "follower_action.cheering", "cheering" },
                { "follower_action.cowering", "cowering" },
                { "follower_action.cuddling_animal", "cuddling an animal" },
                { "follower_action.dancing", "dancing" },
                { "follower_action.dancing_drunk", "dancing drunkenly" },
                { "follower_action.drink_bad", "grimacing at their drink" },
                { "follower_action.drink_good", "savouring their drink" },
                { "follower_action.drinking", "drinking" },
                { "follower_action.drum_dancing", "dancing to the drums" },
                { "follower_action.eating", "eating" },
                { "follower_action.eating_poop", "eating poop" },
                { "follower_action.egg", "tending an egg" },
                { "follower_action.feasting", "feasting" },
                { "follower_action.fish_big", "landing a big fish" },
                { "follower_action.fish_caught", "landing a fish" },
                { "follower_action.fishing", "fishing" },
                { "follower_action.flirting", "flirting" },
                { "follower_action.flute", "playing the flute" },
                { "follower_action.furnace", "warming up by the furnace" },
                { "follower_action.getting_hungry", "getting hungry" },
                { "follower_action.ghost", "drifting about as a ghost" },
                { "follower_action.hibernating", "settling in to hibernate" },
                { "follower_action.hugging", "hugging" },
                { "follower_action.kicking_snow", "kicking the snow" },
                { "follower_action.kissing", "kissing" },
                { "follower_action.knocked_over", "knocked over" },
                { "follower_action.knucklebones", "playing knucklebones" },
                { "follower_action.knucklebones_lost", "losing at knucklebones" },
                { "follower_action.knucklebones_lost_mad", "losing at knucklebones, and furious about it" },
                { "follower_action.knucklebones_won", "winning at knucklebones" },
                { "follower_action.meal_bad", "grimacing at their meal" },
                { "follower_action.meal_good", "enjoying their meal" },
                { "follower_action.meal_hot", "gasping at a spicy meal" },
                { "follower_action.meditating", "meditating" },
                { "follower_action.moping", "moping" },
                { "follower_action.mushroom", "eating a mushroom" },
                { "follower_action.petting_dog", "petting a dog" },
                { "follower_action.poetry", "reciting poetry" },
                { "follower_action.prancing", "prancing about" },
                { "follower_action.praying", "praying" },
                { "follower_action.reading", "reading" },
                { "follower_action.refusing_prayer", "refusing to pray" },
                { "follower_action.sculpting", "sculpting" },
                { "follower_action.shaking_off", "shaking off the water" },
                { "follower_action.shoving", "shoving someone" },
                { "follower_action.shrugging", "shrugging" },
                { "follower_action.singing_drunk", "singing drunkenly" },
                { "follower_action.sitting", "sitting and relaxing" },
                { "follower_action.sleeping", "sleeping" },
                { "follower_action.sleeping_badly", "sleeping badly" },
                { "follower_action.sleeping_fitfully", "sleeping fitfully" },
                { "follower_action.sneezing", "sneezing" },
                { "follower_action.snoring", "snoring" },
                { "follower_action.snow_angel", "making a snow angel" },
                { "follower_action.snow_looking", "looking up at the falling snow" },
                { "follower_action.snow_tongue", "catching snowflakes on their tongue" },
                { "follower_action.snowball_make", "making a snowball" },
                { "follower_action.snowball_throw", "throwing a snowball" },
                { "follower_action.stretching", "stretching" },
                { "follower_action.studying", "studying" },
                { "follower_action.sunbathing", "sunbathing" },
                { "follower_action.swaying_drunk", "swaying drunkenly" },
                { "follower_action.talking_faith", "talking about the faith" },
                { "follower_action.talking_yngya", "talking about Yngya" },
                { "follower_action.tub_bomb", "cannonballing into the tub" },
                { "follower_action.tub_in", "climbing into the tub" },
                { "follower_action.tub_soak", "soaking in the tub" },
                { "follower_action.waking", "waking up" },
                { "follower_action.waving", "waving" },
                { "follower_action.waving_angry", "waving angrily" },
                { "follower_action.waving_you", "waving at you" },
                { "follower_action.weird", "acting strangely" },
                { "follower_action.yawning", "yawning" },
                { "follower_reaction.bowing", "bowing" },
                { "follower_reaction.dazed", "dazed" },
                { "follower_reaction.determined", "determined" },
                { "follower_reaction.enlightened", "enlightened" },
                { "follower_reaction.feeling_loved", "feeling loved" },
                { "follower_reaction.happy", "happy" },
                { "follower_reaction.hungry_fasting", "hungry from fasting" },
                { "follower_reaction.intimidated", "intimidated" },
                { "follower_reaction.lovestruck", "lovestruck" },

                // Flockade
                { "flockade.kind.shield", "Shield" },
                { "flockade.kind.scribe", "Scribe" },
                { "flockade.kind.sword", "Sword" },
                { "flockade.kind.shepherd", "Shepherd" },
                { "flockade.matchup", "Beats {0}, loses to {1}." },
                { "flockade.matchup_shepherd", "Loses to every other kind." },
                { "flockade.piece", "{0}, {1}" },
                { "flockade.piece_locked", "Locked piece." },
                { "flockade.pos.front", "front" },
                { "flockade.pos.back", "back" },
                { "flockade.pos.middle", "middle" },
                { "flockade.pos.top", "top" },
                { "flockade.pos.bottom", "bottom" },
                { "flockade.pos.line", "line {0}" },
                { "flockade.pos.row", "row {0}" },
                { "flockade.pos.both", "{0} {1}" },
                { "flockade.pos.tile", "tile {0}" },
                { "flockade.tile_yours", "Your {0}, duel {1}" },
                { "flockade.tile_theirs", "Their {0}, duel {1}" },
                { "flockade.empty", "empty" },
                { "flockade.replacing", "replacing the piece there" },
                { "flockade.placing", "placing {0} here" },
                { "flockade.against", "against {0}" },
                { "flockade.against_empty", "against an empty tile" },
                { "flockade.you_would_win", "you'd win this duel" },
                { "flockade.you_would_lose", "you'd lose this duel" },
                { "flockade.would_tie", "this duel would tie" },
                { "flockade.choice_n", "Choice {0} of {1}." },
                { "flockade.bag", "Bag, {0} pieces left" },
                { "flockade.your_turn", "Your turn." },
                { "flockade.turn_of", "{0}'s turn." },
                { "flockade.opponent_plays", "{0} plays {1} on their {2}" },
                { "flockade.opponent_plays_yours", "{0} plays {1} on your {2}" },
                { "flockade.against_yours", "against your {0}" },
                { "flockade.against_your_empty", "against your empty tile" },
                { "flockade.duel_won", "Duel {0}: your {1} beats their {2}." },
                { "flockade.duel_lost", "Duel {0}: their {2} beats your {1}." },
                { "flockade.duel_tied", "Duel {0}: your {1} and their {2} tie." },
                { "flockade.duel_none", "Duel {0}: no fight." },
                { "flockade.duels_end", "The duels end here." },
                { "flockade.round", "Round {0}." },
                { "flockade.points", "Points: you {0}, {1} {2}." },
                { "flockade.rounds", "Rounds won: you {0}, {1} {2}, first to {3}." },
                { "flockade.pair", "{0}: your {1} against their {2}" },
                { "flockade.in_hand", "In hand: {0}." },
                { "flockade.bet_won", "You win {0} wool." },
                { "flockade.bet_lost", "You lose {0} wool." },
                { "follower_action.passed_out", "passed out drunk" },
                { "follower_action.vomiting", "vomiting" },
                { "follower_action.pooping", "pooping on the ground" },
                { "follower_action.stuck_in_poop", "stuck in poop" },
                { "follower_action.wrecking", "wrecking a building" },
                { "follower_action.jeering", "jeering at you" },
                { "follower_action.plotting", "plotting something" },
                { "follower_action.shifty", "acting shifty" },
                { "follower_action.sneaking", "sneaking around" },
                { "follower_action.praying_suspiciously", "praying suspiciously" },
                { "follower_action.breaking_out", "trying to break out of the stocks" },
                { "follower_action.on_fire", "on fire" },
                { "follower_action.fleeing_you", "running away from you" },
                { "follower_action.fleeing", "running away in fear" },
                { "follower_action.zombie", "shambling around as a zombie" },
                { "follower_action.chasing", "chasing another follower" },
                { "follower_action.dread", "gripped by existential dread" },
                { "follower_action.tantrum", "throwing a tantrum" },
                { "follower_action.sin", "floating, full of sin" },
                { "follower_action.tripping", "stumbling about drunk" },
                { "follower_reaction.laughing", "laughing" },
                { "follower_reaction.crying", "crying" },
                { "follower_reaction.sad", "sad" },
                { "follower_reaction.grieving", "grieving" },
                { "follower_reaction.grinning", "grinning" },
                { "follower_reaction.disgusted", "disgusted" },
                { "follower_reaction.impressed", "impressed" },
                { "follower_reaction.embarrassed", "embarrassed" },
                { "follower_reaction.scared", "scared" },
                { "follower_reaction.worried", "worried" },
                { "follower_context.poop", "the poop" },
                { "follower_context.vomit", "the vomit" },
                { "follower_context.body", "a body" },
                { "follower_context.grave", "a grave" },
                { "follower_context.ghost", "a ghost" },
                { "follower_context.outhouse", "a full outhouse" },
                { "follower_context.decoration", "a decoration" },
                { "follower_context.outfit", "an outfit" },
                { "follower_context.prisoner", "a prisoner" },
                { "follower_context.fight", "a fight" },
                { "follower_context.theft", "a theft" },
                { "follower_context.child", "a child" },
                { "follower_context.own_poop", "their own poop" },
            };
    }
}
