using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageConverter.Extractor
{
    public class ResourceKeyRegistry
    {
        private readonly Dictionary<string, string> _textToKey = new();

        public string GetOrCreateKey(string filePath, string originalText)
        {
            var normalized = TextNormalizer.Normalize(originalText);

            if (_textToKey.TryGetValue(normalized, out var existingKey))
                return existingKey;

            var key = IsCommonString(originalText)
                ? $"Common_{Sanitize(originalText)}"
                : $"{Path.GetFileNameWithoutExtension(filePath)}_{Sanitize(originalText)}";

            _textToKey[normalized] = key;
            return key;
        }

        private static bool IsCommonString(string text)
        {
            var common = new HashSet<string>
        {
            "next", "save", "cancel", "submit", "back", "yes", "no"
        };

            return common.Contains(TextNormalizer.Normalize(text));
        }

        private static string Sanitize(string text)
        {
            return new string(text.Where(char.IsLetterOrDigit).ToArray());
        }
    }
}
