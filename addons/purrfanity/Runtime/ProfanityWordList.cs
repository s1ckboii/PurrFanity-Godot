using Godot;

namespace PurrFanity
{
    [Tool, GlobalClass]
    public partial class ProfanityWordList : Resource
    {
        internal static int changeCount;

        private ProfanityCategory _category = ProfanityCategory.Custom;
        private string _words = string.Empty;
        private string _language = string.Empty;

        [Export(PropertyHint.Flags, ProfanityCategoryAction.CategoryHint)]
        public ProfanityCategory Category
        {
            get => _category;
            set
            {
                _category = value;
                changeCount++;
            }
        }

        // One entry per line: word, word => replacement, word*, *word, *word*, two words
        [Export(PropertyHint.MultilineText)]
        public string Words
        {
            get => _words;
            set
            {
                _words = value ?? string.Empty;
                changeCount++;
            }
        }

        [Export(PropertyHint.EnumSuggestion, BuiltInLists.LanguageHint)]
        public string Language
        {
            get => _language;
            set
            {
                _language = value ?? string.Empty;
                changeCount++;
            }
        }

        public int AddTo(ProfanityDictionary dictionary)
        {
            return WordListParser.Parse(_words, _category, dictionary, _language);
        }

        /// <summary>
        /// Fills the list from code, for example with words downloaded at runtime.
        /// </summary>
        public void SetWords(string text, ProfanityCategory listCategory = ProfanityCategory.Custom)
        {
            _words = text ?? string.Empty;
            _category = listCategory;
            changeCount++;
        }

        public override void _ValidateProperty(Godot.Collections.Dictionary property)
        {
            if (!Engine.IsEditorHint())
                return;

            if (property["name"].AsStringName() == PropertyName.Language)
                property["hint_string"] = BuiltInLists.LanguageHints();
        }
    }
}