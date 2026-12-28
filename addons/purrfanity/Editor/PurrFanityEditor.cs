#if TOOLS
using System;
using System.Reflection;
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

        // [PurrFiltered] does nothing until PurrFanity.targets is in the .csproj, so say so
        public void CheckFiltered()
        {
            var assembly = typeof(Profanity).Assembly;

            if (assembly.GetType("PurrFanity.Generated.PurrFilteredGenerator") != null)
                return;

            Type[] types;

            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                types = e.Types;
            }

            const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

            foreach (var type in types)
            {
                if (type == null)
                    continue;

                foreach (var method in type.GetMethods(all))
                {
                    if (!IsFiltered(method))
                        continue;

                    GD.PushWarning($"[PurrFanity] [PurrFiltered] on {type.Name}.{method.Name} doesn't filter yet. Add <Import Project=\"addons/purrfanity/PurrFanity.targets\" /> to your .csproj, just before </Project>, then Build.");
                    return;
                }
            }
        }

        private static bool IsFiltered(MethodInfo method)
        {
            if (method.IsDefined(typeof(PurrFilteredAttribute), false))
                return true;

            foreach (var parameter in method.GetParameters())
            {
                if (parameter.IsDefined(typeof(PurrFilteredAttribute), false))
                    return true;
            }

            return false;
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