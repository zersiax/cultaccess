using System;
using CultAccess.Localization;

namespace CultAccess.Status
{
    /// <summary>What a follower animation shows, in words.</summary>
    public enum FollowerActionKind
    {
        /// <summary>Something the follower is doing: "Bob is vomiting."</summary>
        Action,

        /// <summary>A face pulled, at something when the task says what: "Bob reacts to the poop, disgusted."</summary>
        Reaction,
    }

    /// <summary>One recognised animation: its words, its kind, and whether it names a partner.</summary>
    public struct FollowerAction
    {
        public string Key;
        public FollowerActionKind Kind;

        /// <summary>A conversation, said with the other follower's name when it is known.</summary>
        public bool Partner;

        public FollowerAction(string key, FollowerActionKind kind, bool partner = false)
        {
            Key = key;
            Kind = kind;
            Partner = partner;
        }
    }

    /// <summary>
    /// The follower animations to say, and how. Pure, so it is tested without the game.
    ///
    /// The aim is immersion first: what a sighted player sees followers getting up to, said as
    /// it starts. Florian, 2026-12-13: reading and sunbathing belong, and animations with a
    /// sound of their own stay in, because hearing the words with the sound teaches what the
    /// sound means. Left out: walking, standing, work and chores (constant, and the follower
    /// key already says what someone is working on), the wheel and gifts (the player's own
    /// doing, already spoken), sermon worship, and relationship changes, which are said from
    /// the game's own event. Anything not listed is only logged.
    ///
    /// Names are the follower rig's animation names, as read from track 1. Task context is
    /// matched by the task's class name, not its <c>FollowerTaskType</c>:
    /// <c>FollowerTask_ReactGhost</c> reports itself as <c>ReactGrave</c>, and
    /// <c>FollowerTask_Jeer</c> as <c>ReactOuthouse</c>.
    /// </summary>
    public static class FollowerActionText
    {
        private struct Entry
        {
            public string Animation;
            public bool Prefix;
            public string Task;
            public string Key;
            public FollowerActionKind Kind;
            public bool Partner;
        }

        private static Entry A(string animation, string key, bool prefix = false, string task = null) =>
            new Entry { Animation = animation, Prefix = prefix, Task = task, Key = key, Kind = FollowerActionKind.Action };

        /// <summary>Starts with: most names come in numbered or mood variants.</summary>
        private static Entry P(string animation, string key, string task = null) => A(animation, key, true, task);

        private static Entry R(string animation, string key) =>
            new Entry { Animation = animation, Prefix = true, Key = "follower_reaction." + key, Kind = FollowerActionKind.Reaction };

        private static Entry Talk(string animation, string key) =>
            new Entry { Animation = animation, Prefix = true, Key = key, Kind = FollowerActionKind.Action, Partner = true };

        private static Entry Quiet(string animation) => P(animation, null);

        private const string Act = "follower_action.";

        /// <summary>First match wins, so a longer name sits above a shorter one it starts with.</summary>
        private static readonly Entry[] Entries =
        {
            // Said elsewhere, or the player's own doing.
            Quiet("Worship/"),
            Quiet("Gifts/"),
            Quiet("Conversations/become-"),
            Quiet("Drunk/drunk-become-"),
            Quiet("Sick/chunder-drunk-wake"),

            // Trouble.
            P("Sick/chunder-drunk-passout", Act + "passed_out"),
            P("Sick/chunder", Act + "vomiting"),
            A("poop", Act + "pooping"),
            A("Poop/pooping-long", Act + "pooping"),
            P("Poop/stuck-in-poop", Act + "stuck_in_poop"),
            P("Riot/riot-destroy-structure", Act + "wrecking"),
            P("Jeer/jeer-at-player", Act + "jeering"),
            P("Jeer/jeer-plotting", Act + "plotting"),
            A("Jeer/jeer-act-vague", Act + "shifty"),
            A("Prison/Unlawful/sneak", Act + "sneaking"),
            P("Prison/Unlawful/pray-suspicious", Act + "praying_suspiciously"),
            A("Prison/stocks-breaking-out", Act + "breaking_out"),
            P("Insane/", Act + "on_fire", "FollowerTask_Aflame"),
            A("Insane/eat-poop", Act + "eating_poop"),
            A("Insane/be-weird", Act + "weird"),
            A("Scared/scared-scream", Act + "fleeing_you", task: "FollowerTask_RunAwayFromLamb"),
            A("Scared/scared-scream", Act + "fleeing"),
            P("Scared/scared-covering", Act + "cowering"),
            A("Scared/scared-bullied", Act + "bullied"),
            A("Scared/scared-reassured", Act + "calming_down"),
            P("Zombie/", Act + "zombie"),
            A("Conversations/react-hate", Act + "chasing", task: "FollowerTask_ChaseFollower"),
            P("Baby/Baby-zombie/baby-crawl-zombie-chase", Act + "chasing"),
            P("Existential Dread/", Act + "dread"),
            P("tantrum", Act + "tantrum"),
            A("Freezing/tantrum", Act + "tantrum"),
            A("Overheated/tantrum", Act + "tantrum"),
            A("Sin/sin-start", Act + "sin"),
            A("Sin/sin-floating", Act + "sin"),
            A("sin-floating", Act + "sin"),
            A("Drunk/drunk-trip", Act + "tripping"),
            P("Drunk/drunk-shove", Act + "shoving"),
            P("Pushed/", Act + "knocked_over"),
            P("Snow/hit-", Act + "knocked_over"),
            A("Hungry/get-hungry", Act + "getting_hungry"),
            P("Ghost/", Act + "ghost"),

            // Reactions. Their own entries come before the conversation silences below.
            R("Drunk/drunk-react-laugh", "laughing"),
            R("Drunk/drunk-react-sad", "sad"),
            R("Reactions/react-laugh", "laughing"),
            R("Reactions/react-cry", "crying"),
            R("Reactions/react-sad", "sad"),
            R("Reactions/react-grieve-sad", "grieving"),
            R("Reactions/react-grieve-happy", "grinning"),
            R("Reactions/react-sick", "disgusted"),
            R("Reactions/react-admire", "impressed"),
            R("Reactions/react-embarrassed", "embarrassed"),
            R("Reactions/react-spooked", "scared"),
            R("Reactions/react-scared", "scared"),
            R("Reactions/react-feared", "scared"),
            R("Reactions/react-worried", "worried"),
            R("Reactions/react-happy", "happy"),
            R("Reactions/react-loved", "feeling_loved"),
            R("Reactions/react-love", "lovestruck"),
            R("Reactions/react-enlightened", "enlightened"),
            R("Reactions/react-determined", "determined"),
            R("Reactions/react-bow", "bowing"),
            R("Reactions/react-intimidate", "intimidated"),
            R("Reactions/react-fasting", "hungry_fasting"),
            R("Reactions/react-brainwashed", "dazed"),

            // Conversations: one line per chat, with the other follower when the task knows them.
            Talk("Conversations/talk-nice", Act + "chatting"),
            Talk("Drunk/drunk-talk-nice", Act + "chatting"),
            Talk("Conversations/talk-mean", Act + "arguing"),
            Talk("Conversations/talk-hate", Act + "arguing"),
            Talk("Drunk/drunk-talk-mean", Act + "arguing"),
            Talk("Drunk/drunk-talk-hate", Act + "arguing"),
            Talk("Conversations/talk-love", Act + "flirting"),
            Talk("Drunk/drunk-talk-love", Act + "flirting"),
            Talk("Conversations/talk-disciple", Act + "talking_faith"),
            Talk("Conversations/talk-yngya", Act + "talking_yngya"),
            Talk("Drunk/drunk-talk-sad", Act + "moping"),
            Quiet("Conversations/"),
            Quiet("Drunk/drunk-react-"),
            Quiet("Drunk/drunk-greet-"),
            Quiet("Drunk/drunk-walkpast-"),
            P("Hugging/", Act + "hugging"),
            A("kiss", Act + "kissing"),

            // Leisure and play.
            A("Activities/activity-aerobics", Act + "aerobics"),
            A("Activities/activity-read-start", Act + "reading"),
            A("Activities/activity-read", Act + "reading"),
            A("Activities/activity-sit", Act + "sitting"),
            A("Activities/activity-sit-idle", Act + "sitting"),
            A("Activities/activity-stretch", Act + "stretching"),
            A("Activities/activity-sunbathing", Act + "sunbathing"),
            A("Activities/activity-tub-jump-in-bomb", Act + "tub_bomb"),
            A("Activities/activity-tub-jump-in", Act + "tub_in"),
            A("Activities/activity-tub-settle", Act + "tub_soak"),
            Quiet("Activities/activity-flute-end"),
            P("Activities/activity-flute", Act + "flute"),
            A("Flute/flute", Act + "flute"),
            A("Activities/activity-poet", Act + "poetry"),
            A("Activities/activity-badsleep", Act + "sleeping_badly"),
            P("meditate", Act + "meditating"),
            A("studying", Act + "studying"),
            P("dance", Act + "dancing"),
            P("Drumming/", Act + "drum_dancing"),
            P("Drunk/drunk-dance", Act + "dancing_drunk"),
            P("Drunk/drunk-sillydance", Act + "dancing_drunk"),
            P("Drunk/drunk-singing", Act + "singing_drunk"),
            P("Drunk/drunk-woozy", Act + "swaying_drunk"),
            P("prance", Act + "prancing"),
            P("knucklebones/knucklebones-playing", Act + "knucklebones"),
            A("knucklebones/play-dice", Act + "knucklebones"),
            P("knucklebones/win-game", Act + "knucklebones_won"),
            P("knucklebones/lose-game-mad", Act + "knucklebones_lost_mad"),
            P("knucklebones/lose-game", Act + "knucklebones_lost"),
            P("Fishing/fishing-catch-big", Act + "fish_big"),
            P("Fishing/fishing-catch-", Act + "fish_caught"),
            A("Fishing/fishing-start", Act + "fishing"),
            A("Fishing/fishing", Act + "fishing"),
            P("Snow/snow-angel-start", Act + "snow_angel"),
            A("Snow/snow-angel", Act + "snow_angel"),
            P("Snow/snowball-make", Act + "snowball_make"),
            P("Snow/snowball-throw", Act + "snowball_throw"),
            P("Snow/look-up", Act + "snow_looking"),
            P("Snow/idle-look-up", Act + "snow_looking"),
            P("Snow/idle-tongueout", Act + "snow_tongue"),
            A("Snow/sneeze", Act + "sneezing"),
            A("Snow/blow-on-hands", Act + "blowing_hands"),
            P("Snow/kick-snow", Act + "kicking_snow"),
            P("Furnace/furnace-warm", Act + "furnace"),
            A("Soaked/shake-off", Act + "shaking_off"),
            P("sculpt", Act + "sculpting"),
            P("Egg/egg-tend", Act + "egg"),
            A("pet-dog", Act + "petting_dog"),
            P("animal-loving", Act + "cuddling_animal"),
            A("cheer", Act + "cheering"),
            A("run-cheering", Act + "cheering"),
            A("boo", Act + "booing"),
            A("shrug", Act + "shrugging"),
            A("wave", Act + "waving_you", task: "FollowerTask_GreetPlayer"),
            A("wave", Act + "waving"),
            A("wave-angry", Act + "waving_angry"),
            A("Snow/wave-cold", Act + "waving"),
            A("Snow/run-wave", Act + "waving"),

            // Meals, drink, sleep and devotion.
            A("Food/food-finish-good", Act + "meal_good"),
            A("Food/food-finish-bad", Act + "meal_bad"),
            A("Food/food-finish-hot", Act + "meal_hot"),
            A("Food/food_eat", Act + "eating"),
            A("Food/feast-eat", Act + "feasting"),
            A("sozo-eatshroom", Act + "mushroom"),
            A("Drinking/Drinking-finish-good", Act + "drink_good"),
            A("Drinking/Drinking-finish-bad", Act + "drink_bad"),
            Quiet("Drinking/Drinking-finish"),
            P("Drinking/Drinking", Act + "drinking"),
            P("Drinking/bartender", Act + "bartending"),
            P("sleepy", Act + "yawning"),
            P("sleep_snore", Act + "snoring"),
            A("sleep_justhead_snore", Act + "snoring"),
            P("sleep_annoyed", Act + "sleeping_fitfully"),
            A("sleep_justhead_annoyed", Act + "sleeping_fitfully"),
            A("sleep_bedrest", Act + "bed_rest"),
            A("sleep", Act + "sleeping"),
            A("sleep_justhead", Act + "sleeping"),
            P("Hibernation/start", Act + "hibernating"),
            P("Hibernation/morning", Act + "waking"),
            A("morning", Act + "waking"),
            P("devotion/devotion-refuse", Act + "refusing_prayer"),
            P("devotion/devotion-", Act + "praying"),
            A("pray", Act + "praying"),
            A("pray-flame", Act + "praying"),
            A("Sick/pray-sick", Act + "praying"),
            A("Hungry/pray-hungry", Act + "praying"),
            A("Fatigued/pray-fatigued", Act + "praying"),
        };

        /// <summary>What a reaction is to, by the task running it; null when the task does not say.</summary>
        public static string ContextKey(string taskClass)
        {
            switch (taskClass)
            {
                case "FollowerTask_ReactPoop": return "follower_context.poop";
                case "FollowerTask_ReactVomit": return "follower_context.vomit";
                case "FollowerTask_ReactCorpse": return "follower_context.body";
                case "FollowerTask_ReactGrave": return "follower_context.grave";
                case "FollowerTask_ReactGhost": return "follower_context.ghost";
                case "FollowerTask_ReactOuthouse": return "follower_context.outhouse";
                case "FollowerTask_ReactDecorations": return "follower_context.decoration";
                case "FollowerTask_ReactClothing": return "follower_context.outfit";
                case "FollowerTask_ReactPrisoner": return "follower_context.prisoner";
                case "FollowerTask_ReactFight": return "follower_context.fight";
                case "FollowerTask_ReactFollowerSteal": return "follower_context.theft";
                case "FollowerTask_ReactChild": return "follower_context.child";
                case "FollowerTask_Bathroom":
                case "FollowerTask_InstantPoop": return "follower_context.own_poop";
                default: return null;
            }
        }

        /// <summary>The recognised action for an animation under a task, or null when it is not said.</summary>
        public static FollowerAction? Match(string animation, string taskClass)
        {
            if (string.IsNullOrEmpty(animation)) return null;

            foreach (var entry in Entries)
            {
                var matches = entry.Prefix
                    ? animation.StartsWith(entry.Animation, StringComparison.Ordinal)
                    : string.Equals(animation, entry.Animation, StringComparison.Ordinal);
                if (!matches) continue;
                if (entry.Task != null && entry.Task != taskClass) continue;

                return entry.Key == null ? (FollowerAction?)null : new FollowerAction(entry.Key, entry.Kind, entry.Partner);
            }

            return null;
        }

        /// <summary>
        /// The spoken line. <paramref name="name"/> is used for one follower; for several the
        /// count is said instead, as when a ritual sets a crowd off at once.
        /// <paramref name="partner"/> is the other follower in a conversation, or null.
        /// </summary>
        public static string Line(FollowerAction action, string taskClass, string name, int count, string partner = null)
        {
            var words = Strings.Get(action.Key);
            var context = action.Kind == FollowerActionKind.Reaction ? ContextKey(taskClass) : null;
            if (context != null)
            {
                return count > 1
                    ? Strings.Format("follower_action.react_many", count, Strings.Get(context), words)
                    : Strings.Format("follower_action.react_one", name, Strings.Get(context), words);
            }

            if (count > 1) return Strings.Format("follower_action.many", count, words);
            return string.IsNullOrEmpty(partner)
                ? Strings.Format("follower_action.one", name, words)
                : Strings.Format("follower_action.one_with", name, words, partner);
        }

        /// <summary>"Bob and Ann are now lovers."</summary>
        public static string Relationship(string first, string second, string state)
        {
            switch (state)
            {
                case "Friends": return Strings.Format("follower_action.friends", first, second);
                case "Lovers": return Strings.Format("follower_action.lovers", first, second);
                case "Enemies": return Strings.Format("follower_action.enemies", first, second);
                default: return string.Empty;
            }
        }
    }
}
