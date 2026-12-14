# Hooman Changelog

What is this world coming to that we split these up. Anyway:

## Unreleased

* The mod's settings menu works with W A S D and the controller now, not just the arrow keys. D-pad or left stick to move and change values, A to pick, B to go back. While it's open the Lamb stands still, so you're not wandering off while you fiddle with settings. The game still doesn't pause, so be somewhere safe.

## 0.3.2

### Screen readers

* The mod talks through Prism now. NVDA, JAWS, ZoomText and most other screen readers should work straight out of the box, nothing to download. If you used Tolk to get JAWS working, you don't need it anymore.
* Braille goes through Prism as well, for screen readers that take it.
* SuperNova isn't supported by Prism, so with it you get a Windows voice instead.

### What your followers are up to

* Followers near you get described as they do stuff: reading, sunbathing, dancing, playing knucklebones, chatting ("Bob is arguing with Ann"), eating, praying, snoring, and getting into trouble like throwing up or wrecking a building. This aids you in deciding who's just a screw-up, and who's deliberately screwing you over. Different screws call for different screwdrivers.
* Walk up to someone who's already busy and you hear what they're up to.
* You also hear how they react to stuff, like "Bob reacts to a body, laughing." That's how you spot their traits. That includes how they feel right after doing something, like being embarrassed after pooping in the open. Like they should be, insignificant little whelplings.
* Lots of these make a sound in the game, so you'll learn what the sounds mean as you go.
* New friends, lovers and enemies get announced.
* Work and chores are left out, because that would never stop. Unless you never have your followers do chores, in which case what are you doing with your life?
* F2, Speech: turn it off, or change how close a follower has to be. Default is 10 metres.

### Fishing

* Fishing talks now. It tells you how many fish are in the water, then every step: line in, a fish is coming, it lost interest, fish on, caught, got away.
* While you hold to charge the cast, a steady tone means letting go right now drops the hook near a fish.
* Once something bites, the tone means the needle is in the zone. High beeps mean it's too high, so let go. Low beeps mean too low, so hold.
* The game's own Auto Fish (Settings, Accessibility) still works. With it on you just get the play-by-play.

### Woolhaven

None of this is tested yet. Woolhaven only opens up well into the game, so it's all written from the game's code. Logs very welcome.

* Animals: walking up to one tells you if it's starving, injured, feral or stinky. Their command wheel talks now. 
* Ranch menus read each animal: name, level, hunger, adoration, age, what it gives you, and whether it's over the ranch's limit.
* F3 tells you the season, the day, how bad winter is, and when the next blizzard hits. Winter starting and blizzards ending get announced.
* You hear when the furnace runs dry, because that's when followers get cold and stop working. Warmth only gets read in winter now, same as on screen.
* The Woolhaven map tells you where you are in the list and which finished places lead to each spot.
* Flockade, the board game, talks. Each piece you're offered says what it is, what it does and what it beats, since the game only shows that as a picture. Tiles say where they are, what's on them, what they're up against, and whether the piece you're placing would win there.
* You hear your turn, every move the other side makes, each duel as it plays out, who took the round, and what you won or lost on the bet. F8 reads the whole board and the score.

### Other mods

* Other mods' settings now live in the F2 menu, under Other mods. Each mod gets its own page, split into the sections its author already uses. Toggles toggle, sliders slide, and anything I can't safely edit still tells you what it's set to.
* Other mods' hotkeys can be rebound from there too. Enter, then press the key you want. Escape cancels, Delete unbinds.
* If another mod grabs a key this mod uses (looking at you, Cult of QoL, with your arrow keys), that mod's key gets cleared at startup. Never moved to some other key, just cleared, and you can bind it again in Other mods. Don't want that? There's a switch.

### Minigames

* Rebuilding a bed, building a snowman, putting out fires and the drum circle now have cues. Same idea as cooking: a tone means a press will land.
* Snowman: the tone means a perfect drop on top of your last snowball, because a wonky stack falls over two snowballs later. The first one goes wherever you like.
* Putting out fires: the whole button sequence is read out at the start, then a chirp each time the cursor reaches a point.
* Drums: every note chirps as it becomes hittable, panned and pitched for its drum, so it works without stereo too.
* Knucklebones reads now. A column tells you its dice, its score, and what dropping the die in your hand there would do: what you'd score, and which of their dice get smashed. F8 reads the whole board.
* The Refinery tells you what things cost against what you have, and what's queued or refining right now.

### The intro, again

* On the walk to be sacrificed, the beacon follows the route even if you looked at one of the procession folks first.
* Exits stopped claiming they can't be reached, and the pathfinder stopped bouncing you back and forth in front of doorways.
* There was some tomfoolery around the very first "The One who Waits" route that could cause the pathfinder to send you in circles there. It's pretty much a straight shot so you shouldn't need it there but if ou do, it behaves better now. Sent it to get re-educated and everything.
* The rebirth animation tells you controls are locked for a few seconds, and when you have them back.
* The dodge lesson and the chest both wait for a button and only show you a picture of it. They now say which key, your key, not the default.
* In the first fight, enemy distances are measured from you instead of from where the prisoner was standing, and leftovers from earlier rooms don't count as enemies anymore.

### Squashed bugs

* The game crashed every time you quit, which is why quitting took so long. The mod tried to clean up its sounds after the game had already thrown them away. Fixed.
* We try to be a bit smarter with what speech gets queued and what speech gets interrupted. 
* The tutorial kept telling you to indoctrinate your new follower long after you had. It only says that now while somebody is actually waiting.
* Settings that pick from a list read their value once instead of three times. Sliders read the number the game shows, instead of a made-up percentage next to it.
* Walking directions keep quiet while the pause menu or the inventory is open.
* Achievements actually read now: name, whether you've got it, and what it's for. Hidden ones stay hidden until you get them, same as on screen.
* The Comic and Discord buttons on the main menu, and Report a bug in the pause menu, have names.
* The F1 help had the controller's D-pad the wrong way round. Up and down step through targets, left and right change the filter, and now it says so.
* The pause menu stopped reading out a random ten-digit number every time you open it. That's the run's seed. F8 still reads it, labelled.
* Opening the inventory tells you what's in each section and which ones are empty, instead of a jumble of headings.
* Cooked meals are called what the cooking menu calls them. Basic Berry Bowl, not MEAL BERRIES, and objectives too.

### Settings

* The tab row reads as tabs: "Accessibility tab, 3 of 6". Arrowing up out of a tab can land you on a different tab's button than the one you're on, so now you know which.
* Q on the first tab and R on the last say so, instead of nothing.
* Settings open on the right value for the first slider, and sliders say the new number when you change them.

### Other stuff

* Autowalk mutes the pathfinder beacon while it's walking you, since it's doing the steering anyway. Enemy beeps keep going.
* A gibberish placeholder ("asdasdasd...") stopped getting read out when a room loads.
* Flickering fire in the intro isn't listed as a character anymore.
* The Store banner on the main menu reads the ad that's actually showing, once, instead of two of them mashed together.
* The DLC list says which packs you don't own, and that pressing one opens the Steam store in the Steam overlay.
* Left the detail level on diagnostic? The mod reminds you at startup now, and the setting says it's for bug reports. Normal is the one to play on.
* The route choice between rooms names your actual accept and back keys instead of always E and F.
* A lot more of what the mod says can be translated now: menu controls, the inventory, cooking and crafting.
* The game updated on December 11th. The mod loads and hooks in fine on the new version. If something stopped talking, send me a log.

## 0.2.3

* Autowalk now works during the opening walk to be sacrificed.
* If the pathfinder cannot reach something, its explanation is no longer cut off by
"Autowalk on." Autowalk stays off until there is a route.
* Taking the stick, pausing, or entering an animation releases autowalk's movement
immediately.

## 0.2.2

### Your cult, and your followers. Two new keys.

#### F3: how your cult is doing

* The game draws four bars across the top of the screen and none of them has a single word of text on it. **F3 reads all four**: faith, food, cleanliness and warmth, then how many followers you have and how many have died. They all read the same way round, so a big number is always good. Some are unlockable, those are ignored until unlocked.
Other players call these the faith, hunger and sickness bars. I named them for what a full bar means instead, because "hunger 80 percent" could just as easily mean everyone is starving.
If these bars get into "oh no bad" territory, notifications will start firing about consequences, but having this key is just an overall useful addition to actually get a clear idea of what's happening with these. Consequences include dissent, starving followers and puking in the streets. bad times.
* Faith notifications now tell you the number of faith up and down, as well as the reason why.



#### F4: one follower

\-F4 describes a single follower in full.  loyalty, food and health, what is wrong with them, what they are doing right now, their traits, who they are married to, their age and how long they have been with you. It describes whoever is selected in the target list, so focus  one with the followers pathfinder first. If your selection is not a follower it falls back to the nearest one.

* Every follower tile in the game now reads its bars. The roster, choosing a sacrifice, assigning someone to the daycare, the mating tent, beds, the healing bay, knucklebones, the confession booth. If I missed any, come yell at me.
* When you're picking a follower for something, and you can't pick that follower, you now get told why.



### Followers in the target list, and followers who come find you

* When going through targets in the follower pathfinder list you now get their shape, level, prominent things happening to them, etc., so you can decide to take action. Or not. Let the bastards suffer is a valid strat.
* There's a little speech bubble that pops over a follower's head at times when they want something. This mechanism is also used for the Twitch integration. SHOULD, keyword should, read now when that happens. Same goes for when they actively come find you. That thing gets refreshed every few seconds, i put a pretty strict gate on it so we'll have to see if we outright miss things the way they are now.

### Stats. More stats. All the stats. Seriously too many stats.

* The Cult page behind the Temple altar — the one with the View Followers button on it — has nine statistics on it: how many followers you have ever had, how many were murdered, starved, sacrificed, died of old age, how many crusades you have run, how many times you have died, how many enemies you have killed, how many winters you have survived. These now read as they should when the panels are opened. Same goes for the followers button in the main menu.



### The Read Mind screen

This basically already worked, but now gives you more details on what a "thought row is actually doing faith and loyalty-wise.

### Other stuff

* The bleepers for items and the pathfinder were having a fight and weren't talking. I paid for marriage counseling with my Patreon earnings and they now agree on the fact that when beeping for an item that can be picked up, it should probably also be something to guide towards. Fixed.



* The pathfinder also had a beef with the wall bumper, there were cases where it would confidently smash you straight into a wall. Not outright fixed, but should be improved.
* f7 has been improved to include some more animation-related things. If you're curious about what is happening around you, the visual animation description pass is coming up, log the occurrence and throw it my way.



# 0.2.1

This is where we make assorted combat and other fixes.

* Chains breaking on a door are now announced when it happens.
* Newly unlocked locations on the map should now be announced when it happens.
* There were a few instances of pathfinding needing a manual press of backslash to repopulate. I think I caught all of them.



* Temple boss doors now indicate they should be walked through rather than calling them unavailable.





# 0.2.0

## Controller hotkeys

* Hold the left trigger and the pad becomes the mod's hotkeys. I dumped the game's own controller bindings to find out what was free, and the answer was: the left trigger, and nothing else. Every other button on the pad already does three or four things.
* D-pad controls pathfinder. A starts and stops guidance. B lists enemies, X points the beacon at the next one, Y is where am I (f12). Left shoulder re-scans, right shoulder repeats the direction. Left stick click is autowalk, right stick click shuts speech up, right trigger repeats the last thing said. Back is help, Start is the settings menu.
* When a fight starts the pathfinder filter moves to the enemies on its own, and moves back when the room is clear.  Landing on an enemy points the beacon at it, so stepping and locking are one press instead of two. You can still switch to any other filter mid-fight.
* All of it is rebindable in the ControllerLayer section of the config file. An in-game page for it will come once you have played the defaults and know which ones you actually want moved.

## Other Stuff:

* Spawners now indicate they're spawners, and move to the top of the enemy list so you can get to them quicker.
* Enemies that jump around, get up and get down, would at times confuse the beacon. Should be better now.



* Melee warnings for two more enemies. The Forest Flying Worm and the diving maggot miniboss both give you more clear audio indicators of when you're about to get wrecked.
* In bossfights with more than one stage, the mod was a little enthusiastic about indicating the room was clear. Told off and docked pay, should behave better now.
* I'm tweaking the way health loss gets reported a bit to hopefully not talk over other things too much, let me know how it goes!



## Autowalk

* Not a huge fan of it but the autowalk feature is now a thing. Delete for keyboard autowalks to currently focused pathfinder target. I find it primarily helps with really narrow passages, as we use 8 directions for instructions and at times you need slightly more than that.

## 0.1.1: Installer hotfix

* The installer would not start if you unpacked it somewhere with a space in the path, like C:\\games\\cult of the lamb. Fixed.
* Some antivirus products flag the BepInEx download. There is now a second button in the installer, "Use a BepInEx zip I downloaded myself", which hands you the current link, waits while you fetch it however you like, and then lets you pick the file. Nothing is wrong with BepInEx; a mod loader patches a game, which looks the same as something unwanted doing it.

## 0.1.0: Initial release

* A lot of menus already read: title, pause, follower indoctrination, tarrot cards, temple, rituals, upgrade trees for divine inspiration, building screen, cooking screen, travel map, etc.
I am sure there are windows that don't read yet, but as I unlock them, I add support for them If thers unlock before me, feel free to send me logs and I'll see what I can do based on those.
* Audio cues: combat cues, wall tones, cues for enemies, items, interactables and projectiles all configurable.
* Pathfinder: audio beacon, speech instructions, both.
* Combat: Cues for melee wind-ups for quite a few enemies already, projectile indicators, trap and damage area indicators, successful dodge indicator.
* Info: f12 is a catch-all for time of day and character status right now,  will likely split up down the line. Important prompting events, interaction prompts etc. speak automatically.
* Building: Info on what buildings are unlocked, what places are safe to build on. f5 tells you which way the nearest free tile is.
* Followers: Indoctrinate and command followers, re-educate dissenters, perform quests for followers (announcements need a bit of tightening here and there but work)

