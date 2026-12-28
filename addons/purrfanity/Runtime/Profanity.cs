using System;
using System.Collections.Generic;
using System.Text;
using Godot;

namespace PurrFanity
{
    /// <summary>
    /// A [PurrFiltered] call that was skipped because its text was blocked.
    /// </summary>
    public readonly struct ProfanityBlockedCall
    {
        /// <summary>
        /// The object the method was called on, null for static methods.
        /// </summary>
        public readonly object target;

        /// <summary>
        /// "Type.Method" of the skipped method.
        /// </summary>
        public readonly string method;
        public readonly ProfanityResult result;

        public ProfanityBlockedCall(object target, string method, ProfanityResult result)
        {
            this.target = target;
            this.method = method;
            this.result = result;
        }
    }

    /// <summary>
    /// Filters text with the default profile, or one you pass in.
    /// </summary>
    public static class Profanity
    {
        public const string ProfilesFolder = "res://purrfanity";
        public const string DefaultProfileName = "default";

        public static string DefaultProfilePath => ProfilePath(DefaultProfileName);

        private static readonly Dictionary<string, ProfanityProfile> _profiles = new Dictionary<string, ProfanityProfile>();
        private static ProfanityProfile _defaultProfile;

        /// <summary>
        /// Raised when a [PurrFiltered] method is skipped because its text was blocked.
        /// </summary>
        public static event Action<ProfanityBlockedCall> onCallBlocked;

        /// <summary>
        /// res://purrfanity/default.tres, or the built-in default when there's none.
        /// </summary>
        public static ProfanityProfile defaultProfile
        {
            get
            {
                if (_defaultProfile != null)
                    return _defaultProfile;

                var path = DefaultProfilePath;

                if (ResourceLoader.Exists(path))
                    _defaultProfile = ResourceLoader.Load<ProfanityProfile>(path);

                return _defaultProfile ??= ProfanityProfile.CreateDefault();
            }
            set => _defaultProfile = value;
        }

        public static string ProfilePath(string name)
        {
            return $"{ProfilesFolder}/{name}.tres";
        }

        public static void RegisterProfile(string name, ProfanityProfile profile)
        {
            if (string.IsNullOrEmpty(name))
                throw new ArgumentException("A profile needs a name to be registered.", nameof(name));

            lock (_profiles)
                _profiles[name] = profile;
        }

        public static bool UnregisterProfile(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;

            lock (_profiles)
                return _profiles.Remove(name);
        }

        /// <summary>
        /// A registered profile, or res://purrfanity/name.tres. Falls back to the default profile.
        /// </summary>
        public static ProfanityProfile GetProfile(string name)
        {
            if (string.IsNullOrEmpty(name))
                return defaultProfile;

            ProfanityProfile profile;

            lock (_profiles)
            {
                if (_profiles.TryGetValue(name, out profile) && profile != null)
                    return profile;
            }

            var path = ProfilePath(name);
            profile = ResourceLoader.Exists(path) ? ResourceLoader.Load<ProfanityProfile>(path) : null;

            if (profile == null)
            {
                GD.PushWarning($"[PurrFanity] No profile named '{name}' is registered or found at {path}. Using the default profile instead.");
                profile = defaultProfile;
            }

            lock (_profiles)
                _profiles[name] = profile;

            return profile;
        }

        /// <summary>
        /// Filters into a new string, empty when blocked.
        /// </summary>
        public static string Filter(string text, ProfanityProfile profile = null, string language = null)
        {
            return Resolve(profile).Filter.Filter(text, language);
        }

        /// <summary>
        /// Filters into a new string. False when blocked, filtered is left empty.
        /// </summary>
        public static bool TryFilter(string text, out string filtered, ProfanityProfile profile = null, string language = null)
        {
            return Resolve(profile).Filter.TryFilter(text, out filtered, null, language);
        }

        /// <summary>
        /// True when the text has anything that gets filtered.
        /// </summary>
        public static bool Contains(string text, ProfanityProfile profile = null, string language = null)
        {
            return Resolve(profile).Filter.Contains(text, language);
        }

        /// <summary>
        /// True when the text has anything that gets filtered, categories says which kinds.
        /// </summary>
        public static bool Contains(string text, out ProfanityCategory categories, ProfanityProfile profile = null, string language = null)
        {
            return Resolve(profile).Filter.Contains(text, out categories, language);
        }

        /// <summary>
        /// Filters into output instead of a new string. False when blocked, output is left empty.
        /// </summary>
        public static bool TryFilterNonAlloc(string text, StringBuilder output, ProfanityProfile profile = null, string language = null)
        {
            return Resolve(profile).Filter.TryFilterNonAlloc(text, output, null, language);
        }

        /// <summary>
        /// The filtered text, whether it's blocked, and every match.
        /// </summary>
        public static ProfanityResult Check(string text, ProfanityProfile profile = null, string language = null)
        {
            return Resolve(profile).Filter.Check(text, null, language);
        }

        /// <summary>
        /// Filters into output and puts the matches in matches. False when blocked, output is left empty.
        /// </summary>
        public static bool TryCheckNonAlloc(string text, StringBuilder output, List<ProfanityMatch> matches, ProfanityProfile profile = null, string language = null)
        {
            return Resolve(profile).Filter.TryCheckNonAlloc(text, output, matches, null, language);
        }

        private static ProfanityProfile Resolve(ProfanityProfile profile)
        {
            return profile ?? defaultProfile;
        }

        internal static void RaiseCallBlocked(ProfanityBlockedCall call)
        {
            onCallBlocked?.Invoke(call);
        }
    }
}