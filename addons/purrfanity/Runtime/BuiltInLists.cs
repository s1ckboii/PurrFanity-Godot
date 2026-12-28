using System.Collections.Generic;
using System.Globalization;
using Godot;

namespace PurrFanity
{
    // The built-in word lists, packed into code by plugin.gd when it pulls Core,
    // plus custom language folders in res://purrfanity/WordLists
    internal static partial class BuiltInLists
    {
        internal const string UserFolder = "res://purrfanity/WordLists";

        // Custom wins over the built-in one with the same name
        internal static string Read(string path)
        {
            var file = $"{UserFolder}/{path}.txt";

            if (FileAccess.FileExists(file))
                return FileAccess.GetFileAsString(file);

            return _files.TryGetValue(path, out var text) ? text : null;
        }

        // Built-in folders and custom ones, sorted
        internal static List<string> AllFolders()
        {
            var folders = new List<string>(Folders);
            using var dir = DirAccess.Open(UserFolder);

            if (dir != null)
            {
                foreach (var name in dir.GetDirectories())
                {
                    if (!folders.Contains(name))
                        folders.Add(name);
                }

                folders.Sort(string.CompareOrdinal);
            }

            return folders;
        }

        // Regions with the languages that have none (en-GB, de), or only languages (en, de)
        internal static List<string> Codes(bool regions)
        {
            var folders = AllFolders();
            var codes = new List<string>(folders.Count);

            for (var i = 0; i < folders.Count; i++)
            {
                var code = folders[i];
                int dash = code.IndexOf('-');

                if (regions)
                {
                    if (!HasRegions(code, folders))
                        codes.Add(code);
                }
                else
                {
                    var language = dash > 0 ? code.Substring(0, dash) : code;

                    if (!codes.Contains(language))
                        codes.Add(language);
                }
            }

            if (!regions)
                codes.Sort(string.CompareOrdinal);

            return codes;
        }

        // For the inspector's language pickers, built-in languages and your own
        internal static string RegionHints() => "4/2:" + string.Join(",", Codes(true));

        internal static string LanguageHints() => string.Join(",", Codes(false));

        internal static string Name(string code)
        {
            try
            {
                return $"{CultureInfo.GetCultureInfo(code).EnglishName} ({code})";
            }
            catch (CultureNotFoundException)
            {
                return code;
            }
        }

        private static bool HasRegions(string code, List<string> folders)
        {
            if (code.IndexOf('-') >= 0)
                return false;

            for (var i = 0; i < folders.Count; i++)
            {
                if (folders[i].Length > code.Length && folders[i][code.Length] == '-' && folders[i].StartsWith(code))
                    return true;
            }

            return false;
        }
    }
}