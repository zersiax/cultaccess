using System;
using CultAccess.Localization;

namespace CultAccess.Status
{
    /// <summary>What a follower animation shows, in words.</summary>
    public enum FollowerActionKind
    {
        /// <summary>Something the follower is doing: "Bob is vomiting."</summary>
        Action,

        /// <summary>A face pulled at something: "Bob reacts to the poop, disgusted."</summary>
        Reaction,
    }

    /// <summary>One recognised animation: its words, and whether it is a reaction.</summary>
    public struct FollowerAction
    {
        public string Key;
        public FollowerActionKind Kind;

        public FollowerAction(string key, FollowerActionKind kind)
        {
            Key = key;
            Kind = kind;
        }
    }

    /// <summary>
    /// The follower animations worth saying, and how to say them. Pure, so it is tested
    /// without the game.
    ///
    /// Every follower body animation goes through <c>Follower.SetBodyAnimation</c> with a name
    /// such as "Sick/chunder" or "Reactions/react-laugh", and the follower's current task says
    /// why. The list is deliberately short. It keeps what a sighted player would notice and
    /// could act on or learn from: trouble (vomiting, wrecking a building, sneaking around)
    /// and reactions that give away a follower's traits (laughing at a body rather than
    /// crying). It leaves out work, sleep, eating, leisure and rituals, which happen all day
    /// or are already spoken. Anything not listed is only logged.
    ///
    /// Task context is matched by the task's class name, not its <c>FollowerTaskType</c>:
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
        }

        private static Entry A(string animation, string key, bool prefix = false, string task = null) =>
            new Entry { Animation = animation, Prefix = prefix, Task = task, Key = key, Kind = FollowerActionKind.Action };

        private static Entry R(string animation, string key, bool prefix = false) =>
            new Entry { Animation = animation, Prefix = prefix, Key = key, Kind = FollowerActionKind.Reaction };

        /// <summary>First match wins. A null key is a deliberate silence.</summary>
        private static readonly Entry[] Entries =
        {
            A("Sick/chunder-drunk-wake", null, prefix: true),
            A("Sick/chunder-drunk-passout", "follower_action.passed_out", prefix: true),
            A("Sick/chunder", "follower_action.vomiting", prefix: true),
            A("poop", "follower_action.pooping"),
            A("Poop/pooping-long", "follower_action.pooping"),
            A("Poop/stuck-in-poop", "follower_action.stuck_in_poop", prefix: true),
            A("Riot/riot-destroy-structure", "follower_action.wrecking", prefix: true),
            A("Jeer/jeer-at-player", "follower_action.jeering", prefix: true),
            A("Jeer/jeer-plotting", "follower_action.plotting"),
            A("Jeer/jeer-act-vague", "follower_action.shifty"),
            A("Prison/Unlawful/sneak", "follower_action.sneaking"),
            A("Prison/Unlawful/pray-suspicious", "follower_action.praying_suspiciously", prefix: true),
            A("Prison/stocks-breaking-out", "follower_action.breaking_out"),
            A("Insane/", "follower_action.on_fire", prefix: true, task: "FollowerTask_Aflame"),
            A("Scared/scared-scream", "follower_action.fleeing_you", task: "FollowerTask_RunAwayFromLamb"),
            A("Scared/scared-scream", "follower_action.fleeing"),
            A("Zombie/", "follower_action.zombie", prefix: true),
            A("Conversations/react-hate", "follower_action.chasing", task: "FollowerTask_ChaseFollower"),
            A("Baby/Baby-zombie/baby-crawl-zombie-chase", "follower_action.chasing", prefix: true),
            A("Existential Dread/", "follower_action.dread", prefix: true),
            A("tantrum", "follower_action.tantrum", prefix: true),
            A("Sin/sin-start", "follower_action.sin"),
            A("Sin/sin-floating", "follower_action.sin"),
            A("sin-floating", "follower_action.sin"),
            A("Drunk/drunk-trip", "follower_action.tripping"),

            R("Reactions/react-laugh", "follower_reaction.laughing"),
            R("Drunk/drunk-react-laugh", "follower_reaction.laughing"),
            R("Reactions/react-cry", "follower_reaction.crying"),
            R("Reactions/react-sad", "follower_reaction.sad"),
            R("Reactions/react-grieve-sad", "follower_reaction.grieving"),
            R("Reactions/react-grieve-happy", "follower_reaction.grinning"),
            R("Reactions/react-sick", "follower_reaction.disgusted"),
            R("Reactions/react-admire", "follower_reaction.impressed", prefix: true),
            R("Reactions/react-embarrassed", "follower_reaction.embarrassed"),
            R("Reactions/react-spooked", "follower_reaction.scared"),
            R("Reactions/react-scared", "follower_reaction.scared", prefix: true),
            R("Reactions/react-worried", "follower_reaction.worried", prefix: true),
        };

        /// <summary>
        /// What a reaction is to, by the task running it. A reaction outside these tasks is
        /// not spoken: "Bob is laughing" with nothing to laugh at says little, and the same
        /// faces play inside fights, thefts and snowball games.
        /// </summary>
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

        /// <summary>
        /// The recognised action for an animation under a task, or null when it is not worth
        /// saying. A reaction comes back only with something to react to.
        /// </summary>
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

                if (entry.Key == null) return null;
                if (entry.Kind == FollowerActionKind.Reaction && ContextKey(taskClass) == null) return null;
                return new FollowerAction(entry.Key, entry.Kind);
            }

            return null;
        }

        /// <summary>
        /// The spoken line. <paramref name="name"/> is used for one follower; for several the
        /// count is said instead, as when a ritual sets a crowd off at once.
        /// </summary>
        public static string Line(FollowerAction action, string taskClass, string name, int count)
        {
            var words = Strings.Get(action.Key);
            if (action.Kind == FollowerActionKind.Reaction)
            {
                var context = Strings.Get(ContextKey(taskClass) ?? "follower_context.poop");
                return count > 1
                    ? Strings.Format("follower_action.react_many", count, context, words)
                    : Strings.Format("follower_action.react_one", name, context, words);
            }

            return count > 1
                ? Strings.Format("follower_action.many", count, words)
                : Strings.Format("follower_action.one", name, words);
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
