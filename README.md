# CultAccess

CultAccess makes Cult of the Lamb playable with a screen reader. Menus, dialogue, your cult, building, fighting and most minigames all talk, and a set of sounds covers what speech is too slow for.

Most screens read with a screen reader, most minigames are accessible, navigating and fighting works quite well and building does what it needs to do. Gaps exist, I'm sure, but they're minor at this point.

This file is the manual. Headings split it up, so jump between them to find what you need.

## What you need

- Cult of the Lamb on Windows. The installer finds the Steam version by itself. GOG should work too, but you'll have to point the installer at the game folder yourself.
- A screen reader. The mod comes with Prism, which talks to NVDA, JAWS, ZoomText, ZDSR, SenseReader, PC-Talker, System Access and others, so there's nothing extra to download. Narrator and SuperNova don't work through it; with those, a Windows voice reads instead.
- No screen reader running at all? A Windows voice reads, so the mod is never completely silent.
- A braille display works too, as long as your screen reader supports one. Every line goes to braille as well as speech.

## Installing

Unpack the zip anywhere and run **Install CultAccess.cmd**. It downloads BepInEx, the mod loader, and puts everything where it needs to go. INSTALL.txt has the details, including what to do if your antivirus complains.

Then start the game. Within a few seconds you should hear "Cult Access loaded, using NVDA through Prism", with your own screen reader's name in place of NVDA.

To remove the mod, delete the BepInEx\plugins\CultAccess folder inside the game folder. To remove BepInEx as well, delete the BepInEx folder and winhttp.dll.

## First steps

If you only learn a handful of keys, make it these:

- **F1**: help. Each press reads the next section, so keep pressing to hear all of it.
- **F11**: repeat the last thing said.
- **F10**: stop talking.
- **Page Down** and **Page Up**: step through the things around you.
- **Home**: get directions to whatever you've selected.
- **Delete**: let the mod walk you there instead.
- **F2**: the mod's own settings.

Whatever the game puts on screen gets read: menus as you move through them, dialogue with who's speaking, notifications, objectives and tutorials. The rest of this manual is about what the mod adds on top of that.

## All the keys

None of these clash with the game's own keys. You can change them in the config file (see the settings section).

- **F1**: help, one section per press
- **F2**: open or close the mod's settings
- **F3**: your cult's faith, food, cleanliness and warmth, and how many followers you have
- **F4**: everything about one follower
- **F5**: while placing a building, which way the nearest spot is where it fits
- **F7**: put a numbered marker in the log, for bug reports
- **F8**: read the text of whatever panel is open: tutorials, popups, the board in Knucklebones and Flockade
- **F9**: which screen reader the mod is talking to, and whether braille is on
- **F10**: stop talking
- **F11**: repeat the last thing said
- **F12**: where am I. In a menu it re-reads where you are. Out in the world it reads your health, fervour, tarot cards, the time of day, what the tutorial wants next, and a warning if one of your cult's bars is low
- **Page Down** and **Page Up**: next and previous thing around you
- **Ctrl+Page Down** and **Ctrl+Shift+Page Down**: next and previous filter
- **Home**: start or stop directions to the selected thing
- **End**: say the current direction now
- **Delete**: autowalk, on or off
- **Backslash**: look around again
- **Period**: list nearby enemies
- **Comma**: point the beacon at the next enemy

## Getting around

### Finding things

**Page Down** and **Page Up** step through what's around you. Each one is read with its name, how far away it is and in which direction. That only selects it; it doesn't move you anywhere.

The list has filters, so you're not wading through every rock to find a door. **Ctrl+Page Down** goes to the next filter and **Ctrl+Shift+Page Down** goes back:

- Everything
- Travel and exits
- Actions now: things you can actually use right now
- Facilities
- Resources
- Story and quests
- Enemies
- Followers
- Characters

Everything and Actions now only list the nearest tree, stone and food source of each kind, so resources don't bury everything else. Resources lists every single one.

**Backslash** looks around again. Do that when the world has changed and the list feels out of date. New buildings get picked up by themselves.

A few things worth knowing:

- When you're close enough to use something, the game's prompt for it is read out.
- Doors say whether they're open or locked. In dungeons you walk through an exit; there's nothing to press.
- Weapons, curses and relics waiting on a podium are named after what's on them, with their level. Weapons also give their damage and speed.
- Something you can't use yet says "currently unavailable".
- The game doesn't name every character. Those get named after the game's internal name for them, which can sound odd, but beats them not being in the list at all.

### Getting directions

Press **Home** to get directions to what you've selected, and **Home** again to stop. The mod uses the same paths the game's own characters walk, so it takes you around walls and water instead of straight into them.

Directions are screen directions: north is up the screen, so "north east" means push up and right. No turning things around in your head.

- You hear "Go" with a direction and a distance, and "Turn" the moment the direction changes. Keep moving; there's no need to stop and wait.
- The current direction repeats every few seconds anyway. **End** says it right now.
- Wander off and it finds a new route. When you get there, it says so.
- If something's in the way, like a closed barrier or a spider nest, it tells you what and where. If there's no way through yet, it waits, and starts by itself once there is.

### Autowalk

**Delete** walks you along the route instead of you steering. Press it again to stop. If directions aren't running yet, it starts them first, so with something selected, Delete is the only key you need. It follows the route more precisely than the eight directions it speaks, so it gets you closer too.

Your own movement keys always win while you hold them, and autowalk carries on when you let go. That's how you step around something in the way. It stops when you arrive, when directions stop, and when it's been stuck for three seconds, which it tells you about.

Autowalk only walks. Attacking, dodging, building, fishing and everything else is up to you, and it lets go whenever you do any of them. It never starts by itself, and you can switch the key off entirely under Wayfinding in the settings.

### The beacon

Directions can also come as a beacon: a ping that sits where your target is.

- Left and right is where it is in your headphones.
- Pitch is how far up or down the screen it is: higher means further up. Pitch is not distance! Most people assume it is at first.
- The ping speeds up as you get closer. Really fast means you're right on top of it.

Under Wayfinding in the settings you can pick the beacon, spoken directions, or both. Arrivals, problems and anything you asked for are always spoken, whatever you pick. Learn sounds, also in the settings, plays the beacon moving around so you can hear how it works.

### The punctuation keys

The same commands are on a cluster of punctuation keys, if your hands are already there. This is handy in a fight.

- **Left bracket** and **right bracket**: previous and next thing
- **Slash**: next filter, and **Shift+Slash** for the previous one
- **Semicolon**: start or stop directions
- **Apostrophe**: say the current direction

These keys go by the character they type, not where they sit. On a keyboard that isn't US English they can end up all over the place. Page Up, Page Down, Home and End are in the same spot on every keyboard, which is why they're the main set.

### On a controller

Hold the **left trigger** and the controller becomes the mod's keys. It's the only button the game leaves free. While you hold it, the game doesn't see the other buttons, so nothing happens twice, and the left stick still walks you.

- **D-pad up and down**: previous and next thing
- **D-pad left and right**: previous and next filter
- **A**: start or stop directions
- **Left stick click**: autowalk
- **Right shoulder**: say the current direction
- **Left shoulder**: look around again
- **B**: list nearby enemies
- **X**: point the beacon at the next enemy
- **Y**: where am I
- **Right trigger**: repeat the last thing said
- **Right stick click**: stop talking
- **Back**: help
- **Start**: settings

When a fight starts, the list switches to enemies by itself and switches back once the room is clear. So mid-fight, the D-pad is already stepping through enemies, and landing on one points the beacon at it. You can still change filter whenever you like.

The mod's settings menu only works with the keyboard for now: Start opens it, but the controller can't move around in it. The buttons can be changed in the ControllerLayer section of the config file.

## Fighting

- **Period** lists the enemies nearby, nearest first, with distance and direction.
- **Comma** points the beacon straight at the next enemy. Keep pressing to go through them; past the last one, the beacon turns off. While it's on an enemy, it takes over from the directions beacon.
- When a fight starts you hear how many enemies there are, and "Room clear" when it's done.
- Some enemies are spawners, making the others. Kill the spawner and everything it made dies with it, and the fight's over. Killing what it spawns does nothing, not even experience. Spawners are always listed first.

The game's own keys stay the same. By default K attacks, left Shift is a heavy attack, L shoots, Space dodges, J uses your relic and T your fleece's ability. You can check or change them in the game's settings.

### Combat sounds

Some things happen too fast for speech, so they get a sound instead.

Anything harsh means you're about to get hurt, so move:

- A single falling buzz: an enemy is winding up a melee attack.
- A high double buzz: a shot is going to hit you.
- A lower double buzz: you're standing where a grenade is about to land.
- A metallic rattle: you've set off a trap, and it'll hurt in about half a second. Get off it.

The quieter sounds tell you what just happened:

- A soft rush of noise: where your dodge took you. You only hear it when you dodge without holding a direction.
- A knock after that: the dodge ran into a wall.
- Two rising notes: your dodge actually saved you from a hit.
- A low pulse: there's a wall ahead in the direction you're moving. It speeds up as you get closer, and a broad knock means you've walked into it.

Every one of these has its own on/off switch and its own volume under Sounds in the settings, and Learn sounds plays them all with an explanation.

### Always-on sounds

On top of that you can have quiet sounds running all the time for what's around you. They all start off. Turn on the ones you want in the settings, under Sounds, then Always-on sounds.

- **Wall tones**: steady notes for walls in eight directions around you, each direction with its own note, higher for further up the screen. A gap in a wall is a note going quiet: walk along a wall and the doorway is where that side stops.
- **Items**: things lying on the ground near you.
- **Interactables**: things you could use.
- **Characters**: followers and other characters.
- **Enemies**: each enemy ticks faster the closer it is, so the fastest rhythm is the one to deal with first.
- **Projectiles in the air**: every shot flying near you. In a bullet hell this lets you hear the shape of the fire.

They fade quickly with distance, so you only really hear things that are close.

## Your cult

### The cult bars

The game shows four bars across the top of the screen, with no text on them at all. **F3** reads them: faith, food, cleanliness and warmth, plus how many followers you have. All four read the same way round, so high is always good. Bars you haven't unlocked yet are left out.

When a bar drops below a quarter, the mod tells you without being asked. That's the point where the game starts picking random followers and making them dissenters, starving or sick, so it's worth acting on. You also hear when a bar's back above it, and when a ritual freezes one. While a bar is low, **F12** reminds you.

### Your followers

Step through the Followers filter and each one is described: "Sinterklaas the level 4 Goat, ill, quest to complete", then the distance and direction. The last part is what's worth walking over for, the same way the game ranks it.

When a follower wants something, they put a speech bubble over their head: just a picture and a sound. The mod says who it is and what they want: hungry, homeless, ill, ready to level up, holding a finished quest. Each follower repeats at most once every 45 seconds, and only if they're close enough to show up in your list.

**F4** describes one follower in full: loyalty, food and health, what's wrong with them, what they're doing, their traits, who they're married to, and their age. It describes the follower selected in the list, or the nearest one if you haven't selected a follower.

### What your followers are up to

Followers near you get described as they do stuff: reading, sunbathing, dancing, playing knucklebones, chatting ("Bob is arguing with Ann"), eating, praying, snoring, and getting into trouble like throwing up or wrecking a building. Walk up to someone who's already busy and you hear what they're doing.

You also hear how they react to things, like "Bob reacts to a body, laughing", including how they feel right after doing something themselves. That's how you get to know their traits.

Lots of these make a sound in the game, so you'll learn what the sounds mean as you go. New friends, lovers and enemies get announced too. Work and chores are left out, because that would never stop.

In the settings under Speech, you can turn this off, or change how close a follower has to be. The default is 10 metres.

### Follower screens

Every screen that shows followers as cards reads the same things: the roster, picking a sacrifice, beds, the daycare, the mating tent, the healing bay and so on. Each card gives that follower's loyalty, food, illness and pleasure, and if you can't pick them on that screen, the reason why.

Reading a follower's mind shows their thoughts, their traits and the cult's traits, and for each thought, which way it pushes their faith.

### Giving commands

Talking to a follower opens the command wheel. The mod tells you who you're talking to and what you can choose. To pick a command, hold its direction and press E without letting go. Each command says what it does and whether it's available. **F12** repeats the current one and **F1** explains the wheel. The doctrine wheel works the same way. The weapon and curse wheels read their choices too, and there, whatever you've highlighted when the wheel closes is what you get.

## Menus and reading

Menus are read as you move through them. **F12** re-reads where you are, and **F8** reads any text that isn't on a button, like a tutorial's explanation.

- **Tutorials** come in pages. Each page is read as you turn to it, with "page 2 of 4" and the keys to turn pages and close. F8 repeats the current page.
- **The game's settings**: W and S move, A and D change sliders and choices, and E flips switches. Every change is read out. The settings have several tabs; Q goes to the previous one and R to the next.
- **Inventory and your character's pages**: every item, with how many you have. Your weapon, curse, relic, fleece and crown abilities are named, with what they do.
- **The quest log** reads every objective. E tracks or untracks one when the game allows it.
- **Tarot cards** read their name and effect. F8 adds the card's lore.
- **Rituals** give their effect, cooldown, requirements, and every cost next to what you have.
- **Doctrines** read both choices. Pressing E selects one; the mod then tells you whether to hold E or press it again, which depends on the game's Hold Actions setting.
- **Upgrade trees**, for buildings and the crown, give each upgrade's tier and state, and exactly what's still missing.
- **Your cult's pages**: F8 reads the cult statistics, which are numbers next to pictures that nothing else can reach.
- **Health and fervour** changes are announced as they happen.
- **The map between dungeon rooms** names the keys to choose a route and to go back.

The Detail level setting, under Speech, decides how much you hear per item: Low is labels only, Normal adds what kind of control it is, its state and position. Diagnostic is for bug reports only.

## Building

The build menu reads each building's name, whether you can build it, what it costs against what you have, what it does and where it is in the list.

Once you're placing it, W A S D moves the game's grid cursor, and each step says what's on that spot and whether the building fits there. E places it, F cancels, and R rotates or removes, when you can. **F12** repeats the current spot.

Finding a spot where something fits can be a pain, because the game refuses spots for reasons you can't hear, often because of the square next door. **F5** tells you which way the nearest spot is where it does fit. It doesn't move the cursor for you; the mod never places anything itself.

## Minigames

- **Cooking and crafting at the Tailor**: if the game's Auto Cook or Auto Craft is on (game settings, Accessibility), it does the timing and the mod reads each result. With them off, a short chirp tells you when to press. You hear whether each dish came out undercooked or burned.
- **Fishing** talks from start to finish: how many fish are in the water, the line going in, a fish coming or losing interest, the bite, and the catch or the one that got away. While you hold to charge the cast, a steady tone means letting go now drops the hook near a fish. Once something bites, the tone means the needle is in the zone; high beeps mean it's too high, so let go, and low beeps mean too low, so hold. The game's own Auto Fish still works, and with it on you just get the play-by-play.
- **Rebuilding a bed, building a snowman, putting out fires and the drum circle** work like cooking: a tone means a press will land. For the snowman, the tone means a perfect drop on top of your last snowball, because a wonky stack falls over two snowballs later. Putting out fires reads the whole button sequence first, then chirps as the cursor reaches each point. In the drum circle every note chirps as it comes in, placed and pitched for its drum, so it works without stereo too.
- **Knucklebones** reads each column's dice and score, and what dropping your die there would do: your new score, and which of their dice get smashed. F8 reads both boards.
- **The Refinery** reads what things cost against what you have, and what's queued or refining.

## Woolhaven

Woolhaven only opens up well into the game, so everything here was written from the game's code and nobody has heard it yet. Reports very welcome.

- Walking up to an animal tells you if it's starving, injured, feral or stinky, and its command wheel talks.
- The ranch menus read each animal's name, level, hunger, adoration and age, what it gives you, and whether you're over the ranch's limit.
- **F3** adds the season, the day, how bad winter is and when the next blizzard hits. You hear when winter starts and when a blizzard ends.
- You hear when the furnace runs dry, because that's when followers get cold and stop working.
- The Woolhaven map tells you where you are in the list and which finished places lead to each spot.

### Flockade

Woolhaven's board game is all pictures, so the mod says everything:

- Each piece you're offered says what it is, what it does, what it beats and what it loses to: Scribe beats Shield, Sword beats Scribe, Shield beats Sword, and a Shepherd loses to all three.
- Each tile says whose it is and where ("your front top, duel 1"), what's on it and what it's up against. While you're placing a piece, it tells you whether you'd win, lose or tie that duel.
- You hear when it's your turn, every move the other side makes, each duel as it plays out, who took the round, and what you won or lost on the bet.
- **F8** reads the whole board, both scores, the piece in your hand and how many are left in the bag.

## Twitch

Twitch Settings is in the pause menu. Connect opens your browser to log in. The integration only goes live once your channel is streaming with Cult of the Lamb as the category; then Integration Configuration opens the Twitch extension's dashboard. The mod tells you when you're logged in and when the live connection is actually up, which aren't the same thing. Raffles, votes, the totem and the reward wheel are all read.

## The settings menu

**F2** opens the mod's settings, and closes them again. On a controller it's left trigger and **Start**. They're all spoken, and nothing is drawn on screen.

- **Up** and **Down** move.
- **Left** and **Right** change a value.
- That's the arrow keys, **W A S D**, the D-pad or the left stick, whichever you like.
- **Enter**, or **A** on a controller, opens a section, or does something, like playing a sound.
- **Backspace**, or **B**, goes back, and closes the menu from the top.
- **Home** and **End** jump to the first and last item.

**The game keeps running while the settings are open, but the Lamb can't move.** Pausing would give you a break in the middle of a dungeon that nobody else gets. Open them somewhere safe.

What's in there:

- **Speech**: speech on or off, the detail level, braille, and what gets announced: follower chatter, notifications, health and fervour, day and night, follower requests and actions, warnings about your cult's bars, and so on.
- **Sounds**: every sound with its own switch and volume, in four groups: combat cues, always-on sounds, minigame cues, and the beacon.
- **Wayfinding**: beacon, speech or both, autowalk on or off, how often directions repeat, and how far the mod looks around for things and for enemies.
- **Learn sounds**: see below.
- **Diagnostics**: extra logging, for when I ask for it.
- **Other mods**: only there if you've got other mods installed.

Everything in here is saved to the config file, BepInEx\config\dev.cultaccess.cfg in the game folder, which you can also edit by hand. The mod's own keys can only be changed in that file for now.

### Learn sounds

This plays each sound and says what it means. Moving onto one says its name and plays it, so going down the list is the lesson. Enter plays it again as a sweep: left, middle, right, then low, level, high. That sweep is the quickest way to get that pitch means up and down the screen, not distance.

### Using your own sounds

Every sound is made by the mod itself, but you can swap any of them for your own. Put a file named after the sound in the sounds folder next to the mod (BepInEx\plugins\CultAccess\sounds) and it's used instead; there's no setting to change. WAV, OGG and MP3 all work. Learn sounds tells you the file name for each sound, and sounds\README.txt lists them all. If a file won't load, the log says so and you get the built-in sound.

### Other mods

If you run other BepInEx mods, their settings show up under Other mods, one page per mod. Their keys can be changed there too: press Enter, then the key you want. Escape cancels, Delete unbinds.

If another mod grabs a key this mod uses (looking at you, Cult of QoL, with your arrow keys), that mod's key gets cleared when the game starts. It's never moved to another key; just cleared, and you can bind it again under Other mods. Don't want that? There's a switch.

## Languages

Everything the game itself says is read in your game's language. The mod's own lines follow the game's language too, but the translations only cover about a sixth of them so far, so a lot is still in English.

The translations are plain text files in the lang folder next to the mod. You can fix or add a language there without rebuilding anything.

## When something goes wrong

- **F9** says which screen reader the mod is talking to, and whether braille is on.
- **F7** puts a numbered marker in the log. Press it the moment something happens that the mod didn't tell you about, and the exact moment can be found later.
- The log is BepInEx\LogOutput.log in the game folder. It's overwritten every time the game starts, so copy it somewhere first if something interesting happened.
- Something read wrong? Set the detail level to Diagnostic, do it again, and send the log. Set it back to Normal afterwards.
- If the mod tells you at startup that your audio isn't stereo, believe it. Windows sometimes reports surround sound on headphones, and the game's positional sounds then go to speakers that don't exist.
- Stuck on a black screen when the game starts? Sometimes the intro video never gets going and the game's own Skip does nothing. The mod pushes it along after a few seconds. If you'd rather skip videos altogether, set SkipAllVideos to true in the Video section of the config file.

"It said nothing when I did X" is a perfectly good report: silence is a bug in this kind of mod.

## Credits and licences

CultAccess is free under the MIT licence; see LICENSE. Speech goes through Prism by Ethin Probst and contributors, under the Mozilla Public License 2.0; its licences are in LICENSE-PRISM.txt, next to the mod. BepInEx is downloaded by the installer, not included. THIRD_PARTY_NOTICES.md covers the rest.
