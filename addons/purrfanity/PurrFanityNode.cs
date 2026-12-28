using Godot;

namespace PurrFanity
{
    // The PurrFanity autoload, for GDScript: PurrFanity.Filter("what the hell")
    public partial class PurrFanityNode : Node
    {
        // GDScript can't leave out C# default arguments, so each call comes in three lengths

        /// <summary>
        /// Filters into a new string, empty when blocked.
        /// </summary>
        public string Filter(string text) => Filter(text, "", "");

        public string Filter(string text, string language) => Filter(text, language, "");

        public string Filter(string text, string language, string profile)
        {
            return Profanity.Filter(text, Profile(profile), Language(language));
        }

        /// <summary>
        /// True when the text has anything that gets filtered.
        /// </summary>
        public bool Contains(string text) => Contains(text, "", "");

        public bool Contains(string text, string language) => Contains(text, language, "");

        public bool Contains(string text, string language, string profile)
        {
            return Profanity.Contains(text, Profile(profile), Language(language));
        }

        /// <summary>
        /// filtered, blocked, categories, and matches with word, index, length, category and language for each.
        /// </summary>
        public Godot.Collections.Dictionary Check(string text) => Check(text, "", "");

        public Godot.Collections.Dictionary Check(string text, string language) => Check(text, language, "");

        public Godot.Collections.Dictionary Check(string text, string language, string profile)
        {
            var result = Profanity.Check(text, Profile(profile), Language(language));
            var matches = new Godot.Collections.Array();

            for (var i = 0; i < result.matches.Count; i++)
            {
                var match = result.matches[i];

                matches.Add(new Godot.Collections.Dictionary
                {
                    { "word", match.word },
                    { "index", match.index },
                    { "length", match.length },
                    { "category", (long)match.category },
                    { "language", match.language ?? string.Empty }
                });
            }

            return new Godot.Collections.Dictionary
            {
                { "filtered", result.filtered ?? string.Empty },
                { "blocked", result.blocked },
                { "categories", (long)result.categories },
                { "matches", matches }
            };
        }

        public ProfanityProfile GetProfile(string name)
        {
            return Profanity.GetProfile(name);
        }

        private static ProfanityProfile Profile(string name)
        {
            return string.IsNullOrEmpty(name) ? null : Profanity.GetProfile(name);
        }

        private static string Language(string code)
        {
            return string.IsNullOrEmpty(code) ? null : code;
        }
    }
}
