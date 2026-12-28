#if TOOLS
using System.Collections.Generic;
using Godot;

namespace PurrFanity.Editor
{
    [Tool]
    public partial class ProfanityProfileInspector : EditorInspectorPlugin
    {
        public EditorUndoRedoManager Undo { get; set; }

        public override bool _CanHandle(GodotObject @object)
        {
            return @object is ProfanityProfile;
        }

        public override bool _ParseProperty(GodotObject @object, Variant.Type type, string name, PropertyHint hintType, string hintString, PropertyUsageFlags usageFlags, bool wide)
        {
            if (name == nameof(ProfanityProfile.Languages) && @object is ProfanityProfile profile)
            {
                var button = new Button
                {
                    Text = "Add all languages",
                    TooltipText = "Adds every language and region with word lists."
                };

                button.Pressed += () => AddAll(profile);
                AddCustomControl(button);
            }

            return false;
        }

        public override void _ParseEnd(GodotObject @object)
        {
            if (@object is ProfanityProfile profile)
                AddCustomControl(TryIt(profile));
        }

        private void AddAll(ProfanityProfile profile)
        {
            var old = profile.Languages ?? System.Array.Empty<string>();
            var codes = new List<string>(old);
            var all = BuiltInLists.Codes(true);

            for (var i = 0; i < all.Count; i++)
            {
                if (!codes.Contains(all[i]))
                    codes.Add(all[i]);
            }

            Undo.CreateAction("Add all languages");
            Undo.AddDoProperty(profile, nameof(ProfanityProfile.Languages), codes.ToArray());
            Undo.AddUndoProperty(profile, nameof(ProfanityProfile.Languages), old);
            Undo.CommitAction();
        }

        private static Control TryIt(ProfanityProfile profile)
        {
            var box = new VBoxContainer();
            var text = new LineEdit { PlaceholderText = "Text to try" };
            var sender = new OptionButton { TooltipText = "The language the text is sent in." };
            var result = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
            var languages = Languages(profile.Languages);

            sender.AddItem("Sender: none (uses Fallback Language)");

            for (var i = 0; i < languages.Count; i++)
                sender.AddItem($"Sender: {BuiltInLists.Name(languages[i])}");

            sender.Visible = languages.Count > 1;

            box.AddChild(new HSeparator());
            box.AddChild(new Label { Text = "Try it" });
            box.AddChild(text);
            box.AddChild(sender);
            box.AddChild(result);

            void Show()
            {
                var language = sender.Selected > 0 ? languages[sender.Selected - 1] : null;
                result.Text = Describe(profile, text.Text, language);
            }

            text.TextChanged += _ => Show();
            sender.ItemSelected += _ => Show();
            Show();
            return box;
        }

        private static string Describe(ProfanityProfile profile, string text, string language)
        {
            if (!profile.Enabled)
                return "Turned off, text passes through unchanged.";

            var filter = profile.Filter;
            var result = filter.Check(text, null, language);
            var words = $"Words loaded: {filter.dictionary.Count}";

            if (result.blocked)
                return $"Blocked. Matched: {result.categories}\n{words}";

            if (result.hasProfanity)
                return $"{result.filtered}\nMatched: {result.categories}\n{words}";

            return $"Nothing to filter.\n{words}";
        }

        private static List<string> Languages(string[] codes)
        {
            var languages = new List<string>();

            for (var i = 0; i < (codes?.Length ?? 0); i++)
            {
                var code = codes[i]?.Trim();

                if (string.IsNullOrEmpty(code))
                    continue;

                int dash = code.IndexOf('-');

                if (dash > 0)
                    code = code.Substring(0, dash);

                if (!languages.Contains(code))
                    languages.Add(code);
            }

            return languages;
        }
    }
}
#endif