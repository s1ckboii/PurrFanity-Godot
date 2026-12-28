using Godot;

namespace PurrFanity
{
    // A category with its own action, like blocking slurs
    [Tool, GlobalClass]
    public partial class ProfanityCategoryAction : Resource
    {
        internal const string CategoryHint = "Mild:1,Strong:2,Sexual:4,Insults:8,Racism:16,Phobic:32,Ableism:64,Custom:128";

        private ProfanityCategory _category = ProfanityCategory.Racism;
        private ProfanityAction _action = ProfanityAction.Block;

        [Export(PropertyHint.Flags, CategoryHint)]
        public ProfanityCategory Category
        {
            get => _category;
            set
            {
                _category = value;
                ProfanityWordList.changeCount++;
            }
        }

        [Export]
        public ProfanityAction Action
        {
            get => _action;
            set
            {
                _action = value;
                ProfanityWordList.changeCount++;
            }
        }
    }
}