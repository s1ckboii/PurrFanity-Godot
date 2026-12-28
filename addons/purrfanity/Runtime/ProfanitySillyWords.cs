using Godot;

namespace PurrFanity
{
    [Tool, GlobalClass]
    public partial class ProfanitySillyWords : Resource
    {
        private string _language = string.Empty;
        private string[] _words = System.Array.Empty<string>();

        [Export(PropertyHint.EnumSuggestion, BuiltInLists.LanguageHint)]
        public string Language
        {
            get => _language;
            set
            {
                _language = value ?? string.Empty;
                ProfanityWordList.changeCount++;
            }
        }

        [Export]
        public string[] Words
        {
            get => _words;
            set
            {
                _words = value ?? System.Array.Empty<string>();
                ProfanityWordList.changeCount++;
            }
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