#if TOOLS
using Godot;

namespace PurrFanity.Editor
{
    // The C# half of plugin.gd, used once the project is built with Core in it
    [Tool]
    public partial class PurrFanityEditor : RefCounted
    {
        public EditorInspectorPlugin MakeInspector(EditorUndoRedoManager undo)
        {
            return new ProfanityProfileInspector { Undo = undo };
        }

        // First time in a project, makes a default profile and a word list in res://purrfanity
        public void Setup()
        {
            if (ResourceLoader.Exists(Profanity.DefaultProfilePath))
                return;

            DirAccess.MakeDirRecursiveAbsolute(Profanity.ProfilesFolder);

            var wordsPath = $"{Profanity.ProfilesFolder}/custom_words.tres";

            if (!ResourceLoader.Exists(wordsPath))
                ResourceSaver.Save(new ProfanityWordList(), wordsPath);

            var profile = new ProfanityProfile();
            profile.AddWordList(ResourceLoader.Load<ProfanityWordList>(wordsPath));
            ResourceSaver.Save(profile, Profanity.DefaultProfilePath);

            var files = EditorInterface.Singleton.GetResourceFilesystem();
            if (!files.IsScanning())
                files.Scan();

            GD.Print($"[PurrFanity] Made {Profanity.DefaultProfilePath} and {wordsPath}.");
        }
    }
}
#endif