using Godot;

namespace PurrFanity
{
    // The PurrFanity autoload, for GDScript: PurrFanity.Filter("what the hell")
    // A profile can be passed by name ("streamer") or as the resource itself
    public partial class PurrFanityNode : Node
    {
        // A [PurrFiltered] method in C# was skipped because its text was blocked. result is like Check's
        [Signal]
        public delegate void CallBlockedEventHandler(GodotObject target, string method, Godot.Collections.Dictionary result);

        public override void _EnterTree()
        {
            Profanity.onCallBlocked += OnCallBlocked;
        }

        public override void _ExitTree()
        {
            Profanity.onCallBlocked -= OnCallBlocked;
        }

        // GDScript can't leave out C# default arguments, so each call comes in three lengths

        /// <summary>
        /// Filters into a new string, empty when blocked.
        /// </summary>
        public string Filter(string text) => Filter(text, "", default);

        public string Filter(string text, string language) => Filter(text, language, default);

        public string Filter(string text, string language, Variant profile)
        {
            return Profanity.Filter(text, Profile(profile), Language(language));
        }

        /// <summary>
        /// True when the text has anything that gets filtered.
        /// </summary>
        public bool Contains(string text) => Contains(text, "", default);

        public bool Contains(string text, string language) => Contains(text, language, default);

        public bool Contains(string text, string language, Variant profile)
        {
            return Profanity.Contains(text, Profile(profile), Language(language));
        }

        /// <summary>
        /// filtered, blocked, categories, and matches with word, index, length, category and language for each.
        /// </summary>
        public Godot.Collections.Dictionary Check(string text) => Check(text, "", default);

        public Godot.Collections.Dictionary Check(string text, string language) => Check(text, language, default);

        public Godot.Collections.Dictionary Check(string text, string language, Variant profile)
        {
            return ToDictionary(Profanity.Check(text, Profile(profile), Language(language)));
        }

        /// <summary>
        /// A registered profile, or res://purrfanity/name.tres. Falls back to the default profile.
        /// </summary>
        public ProfanityProfile GetProfile(string name)
        {
            return Profanity.GetProfile(name);
        }

        public ProfanityProfile GetDefaultProfile()
        {
            return Profanity.defaultProfile;
        }

        /// <summary>
        /// Used whenever a call doesn't pass a profile. Takes a name or a profile.
        /// </summary>
        public void SetDefaultProfile(Variant profile)
        {
            Profanity.defaultProfile = Profile(profile);
        }

        /// <summary>
        /// Makes a profile available by name, also for [PurrFiltered(profile: "name")] in C#.
        /// </summary>
        public void RegisterProfile(string name, ProfanityProfile profile)
        {
            Profanity.RegisterProfile(name, profile);
        }

        public bool UnregisterProfile(string name)
        {
            return Profanity.UnregisterProfile(name);
        }

        private void OnCallBlocked(ProfanityBlockedCall call)
        {
            var result = ToDictionary(call.result);
            var target = call.target as GodotObject;

            // [PurrFiltered] calls can come from any thread
            if (OS.GetThreadCallerId() == OS.GetMainThreadId())
                EmitSignal(SignalName.CallBlocked, target, call.method, result);
            else
                CallDeferred(GodotObject.MethodName.EmitSignal, SignalName.CallBlocked, target, call.method, result);
        }

        private static Godot.Collections.Dictionary ToDictionary(ProfanityResult result)
        {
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

        private static ProfanityProfile Profile(Variant profile)
        {
            if (profile.VariantType == Variant.Type.Object)
                return profile.AsGodotObject() as ProfanityProfile;

            if (profile.VariantType != Variant.Type.String && profile.VariantType != Variant.Type.StringName)
                return null;

            var name = profile.AsString();
            return string.IsNullOrEmpty(name) ? null : Profanity.GetProfile(name);
        }

        private static string Language(string code)
        {
            return string.IsNullOrEmpty(code) ? null : code;
        }
    }
}
