using System.Collections.Generic;
using System.Globalization;

namespace PurrFanity
{
    internal static partial class BuiltInLists
    {
        public static string Read(string path)
        {
            return _files.TryGetValue(path, out var text) ? text : null;
        }

        // Regions with the languages that have none (en-GB, de), or only languages (en, de)
        public static List<string> Codes(bool regions)
        {
            var codes = new List<string>(Folders.Length);

            for (var i = 0; i < Folders.Length; i++)
            {
                var code = Folders[i];
                int dash = code.IndexOf('-');

                if (regions)
                {
                    if (!HasRegions(code))
                        codes.Add(code);
                }
                else
                {
                    var language = dash > 0 ? code.Substring(0, dash) : code;

                    if (!codes.Contains(language))
                        codes.Add(language);
                }
            }

            return codes;
        }

        public static string Name(string code)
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

        private static bool HasRegions(string code)
        {
            if (code.IndexOf('-') >= 0)
                return false;

            for (var i = 0; i < Folders.Length; i++)
            {
                if (Folders[i].Length > code.Length && Folders[i][code.Length] == '-' && Folders[i].StartsWith(code))
                    return true;
            }

            return false;
        }
    }
}