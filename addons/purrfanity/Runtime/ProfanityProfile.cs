using System;
using System.Collections.Generic;
using Godot;

namespace PurrFanity
{
    /// <summary>
    /// What gets filtered and how.
    /// </summary>
    [Tool, GlobalClass]
    public partial class ProfanityProfile : Resource
    {
        private bool _enabled = true;
        private string[] _languages = { "en-US", "en-GB", "en-AU", "hu", "de", "es-ES" };
        private string _fallbackLanguage = "en";
        private ProfanityCategory _categories = ProfanityCategory.All;
        private ProfanityAction _action = ProfanityAction.Mask;
        private Godot.Collections.Array<ProfanityCategoryAction> _categoryActions = new Godot.Collections.Array<ProfanityCategoryAction>();
        private MaskStyle _maskStyle = MaskStyle.All;
        private string _maskCharacter = "*";
        private string _maskSymbols = ProfanityFilterSettings.defaultMaskSymbols;
        private Godot.Collections.Array<ProfanitySillyWords> _customSillyWords = new Godot.Collections.Array<ProfanitySillyWords>();
        private bool _detectEvasion = true;
        private Godot.Collections.Array<ProfanityWordList> _customLists = new Godot.Collections.Array<ProfanityWordList>();
        private string[] _allowedWords = Array.Empty<string>();

        private ProfanityFilter _filter;
        private int _builtVersion;

        // Off lets all text through unchanged, for things like a streamer mode toggle. Cheap to flip, nothing gets rebuilt
        [Export]
        public bool Enabled
        {
            get => _enabled;
            set
            {
                _enabled = value;

                if (_filter != null)
                    _filter.settings.Enabled = value;
            }
        }

        // A region (en-GB) also loads the words its language shares
        [Export(PropertyHint.TypeString, BuiltInLists.RegionHint)]
        public string[] Languages
        {
            get => _languages;
            set
            {
                _languages = value ?? Array.Empty<string>();
                Invalidate();
            }
        }

        // Decides words fine in one loaded language but filtered in another (asz, ass) when the message doesn't tell. Empty filters them
        [Export(PropertyHint.EnumSuggestion, BuiltInLists.LanguageHint)]
        public string FallbackLanguage
        {
            get => _fallbackLanguage;
            set
            {
                _fallbackLanguage = value ?? string.Empty;

                if (_filter != null)
                    _filter.settings.FallbackLanguage = _fallbackLanguage;
            }
        }

        [Export(PropertyHint.Flags, ProfanityCategoryAction.CategoryHint)]
        public ProfanityCategory Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                Invalidate();
            }
        }

        [Export]
        public ProfanityAction Action
        {
            get => _action;
            set
            {
                _action = value;
                Invalidate();
            }
        }

        // Categories with their own action, like blocking slurs
        [Export]
        public Godot.Collections.Array<ProfanityCategoryAction> CategoryActions
        {
            get => _categoryActions;
            set
            {
                _categoryActions = value ?? new Godot.Collections.Array<ProfanityCategoryAction>();
                Invalidate();
            }
        }

        // How masked words look: ****, f*ck, f***, f**k or @#$%
        [Export]
        public MaskStyle MaskStyle
        {
            get => _maskStyle;
            set
            {
                _maskStyle = value;
                Invalidate();
            }
        }

        // Only its first character is used
        [Export]
        public string MaskCharacter
        {
            get => _maskCharacter;
            set
            {
                _maskCharacter = value;
                Invalidate();
            }
        }

        // The characters the Symbols style cycles through
        [Export]
        public string MaskSymbols
        {
            get => _maskSymbols;
            set
            {
                _maskSymbols = value;
                Invalidate();
            }
        }

        // Your own words for Replace Silly. A language left out uses its built-in silly words
        [Export]
        public Godot.Collections.Array<ProfanitySillyWords> CustomSillyWords
        {
            get => _customSillyWords;
            set
            {
                _customSillyWords = value ?? new Godot.Collections.Array<ProfanitySillyWords>();
                Invalidate();
            }
        }

        // Sees through tricks like sh1t, shiiit and s h i t
        [Export]
        public bool DetectEvasion
        {
            get => _detectEvasion;
            set
            {
                _detectEvasion = value;
                Invalidate();
            }
        }

        [Export]
        public Godot.Collections.Array<ProfanityWordList> CustomLists
        {
            get => _customLists;
            set
            {
                _customLists = value ?? new Godot.Collections.Array<ProfanityWordList>();
                Invalidate();
            }
        }

        // Words and phrases that are always fine, like homo sapiens
        [Export]
        public string[] AllowedWords
        {
            get => _allowedWords;
            set
            {
                _allowedWords = value ?? Array.Empty<string>();
                Invalidate();
            }
        }

        public override void _ValidateProperty(Godot.Collections.Dictionary property)
        {
            if (!Engine.IsEditorHint())
                return;

            var name = property["name"].AsStringName();

            if (name == PropertyName.Languages)
                property["hint_string"] = BuiltInLists.RegionHints();
            else if (name == PropertyName.FallbackLanguage)
                property["hint_string"] = BuiltInLists.LanguageHints();
        }

        /// <summary>
        /// Built on first use, and again after every change.
        /// </summary>
        public ProfanityFilter Filter
        {
            get
            {
                if (_filter == null || _builtVersion != ProfanityWordList.changeCount)
                    Rebuild();

                return _filter;
            }
        }

        /// <summary>
        /// Filters every default language and category with asterisks.
        /// </summary>
        public static ProfanityProfile CreateDefault()
        {
            return new ProfanityProfile { ResourceName = "Default (built-in)" };
        }

        public void SetCategoryAction(ProfanityCategory category, ProfanityAction categoryAction)
        {
            for (var i = 0; i < _categoryActions.Count; i++)
            {
                if (_categoryActions[i] == null || _categoryActions[i].Category != category)
                    continue;

                _categoryActions[i].Action = categoryAction;
                Invalidate();
                return;
            }

            _categoryActions.Add(new ProfanityCategoryAction { Category = category, Action = categoryAction });
            Invalidate();
        }

        /// <summary>
        /// Your own silly words for every language, over the built-in ones. Empty uses the built-in ones.
        /// </summary>
        public string[] SillyWords
        {
            get => GetSillyWords(null) ?? Array.Empty<string>();
            set => SetSillyWords(null, value);
        }

        /// <summary>
        /// Your own silly words for one language, null when it uses its built-in ones. No language is every language.
        /// </summary>
        public string[] GetSillyWords(string language)
        {
            int index = FindSillyWords(language);
            return index >= 0 ? _customSillyWords[index].Words : null;
        }

        /// <summary>
        /// Sets your own silly words for one language, or for every language with none. Empty goes back to the built-in ones.
        /// </summary>
        public void SetSillyWords(string language, params string[] words)
        {
            int index = FindSillyWords(language);

            if (words == null || words.Length == 0)
            {
                if (index >= 0)
                    _customSillyWords.RemoveAt(index);
            }
            else if (index >= 0)
                _customSillyWords[index].Words = words;
            else
                _customSillyWords.Add(new ProfanitySillyWords { Language = language?.Trim() ?? string.Empty, Words = words });

            Invalidate();
        }

        public void AddWordList(ProfanityWordList list)
        {
            if (list == null || _customLists.Contains(list))
                return;

            _customLists.Add(list);
            Invalidate();
        }

        public bool RemoveWordList(ProfanityWordList list)
        {
            if (!_customLists.Remove(list))
                return false;

            Invalidate();
            return true;
        }

        public void AllowWord(string word)
        {
            if (string.IsNullOrWhiteSpace(word) || Array.IndexOf(_allowedWords, word) >= 0)
                return;

            Array.Resize(ref _allowedWords, _allowedWords.Length + 1);
            _allowedWords[_allowedWords.Length - 1] = word;
            Invalidate();
        }

        public void Invalidate()
        {
            _filter = null;
        }

        /// <summary>
        /// Loads the word lists and builds the filter now instead of on first use, for example on a loading screen.
        /// </summary>
        public void Rebuild()
        {
            var dictionary = new ProfanityDictionary();
            var missing = WordListLoader.Load(dictionary, _languages, _categories, BuiltInLists.Read);

            for (var i = 0; i < missing.Count; i++)
                GD.PushWarning($"[PurrFanity] No word lists for language '{missing[i]}' in {ResourcePath}.");

            for (var i = 0; i < _customLists.Count; i++)
            {
                var list = _customLists[i];

                if (list != null && (_categories & list.Category) != 0)
                    list.AddTo(dictionary);
            }

            for (var i = 0; i < _allowedWords.Length; i++)
                dictionary.Allow(_allowedWords[i]);

            var settings = new ProfanityFilterSettings
            {
                Action = _action,
                Enabled = _enabled,
                MaskCharacter = string.IsNullOrEmpty(_maskCharacter) ? '*' : _maskCharacter[0],
                MaskStyle = _maskStyle,
                MaskSymbols = string.IsNullOrEmpty(_maskSymbols) ? ProfanityFilterSettings.defaultMaskSymbols : _maskSymbols,
                DetectEvasion = _detectEvasion,
                FallbackLanguage = _fallbackLanguage
            };

            for (var i = 0; i < _customSillyWords.Count; i++)
            {
                var set = _customSillyWords[i];

                if (set?.Words != null && set.Words.Length > 0)
                    settings.SetSillyWords(set.Language, set.Words);
            }

            for (var i = 0; i < _categoryActions.Count; i++)
            {
                var entry = _categoryActions[i];

                if (entry == null)
                    continue;

                for (var bit = 0; bit < 31; bit++)
                {
                    var single = (ProfanityCategory)(1 << bit);

                    if ((entry.Category & single) != 0)
                        settings.SetCategoryAction(single, entry.Action);
                }
            }

            _filter = new ProfanityFilter(dictionary, settings);
            _builtVersion = ProfanityWordList.changeCount;
        }

        private int FindSillyWords(string language)
        {
            language = language?.Trim() ?? string.Empty;

            for (var i = 0; i < _customSillyWords.Count; i++)
            {
                var set = _customSillyWords[i];

                if (set != null && string.Equals(set.Language?.Trim() ?? string.Empty, language, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            return -1;
        }
    }
}