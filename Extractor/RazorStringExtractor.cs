using LanguageConverter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LanguageConverter.Extractor
{
    public class RazorStringExtractor
    {
        private readonly ResourceKeyRegistry _registry;
        public RazorStringExtractor(ResourceKeyRegistry registry)
        {
            _registry = registry;
        }
        // Matches: >Some text<
        // BUT: single-line only
        private static readonly Regex HtmlTextRegex =
            new(@">([^\r\n<>]+)<", RegexOptions.Compiled);

        public List<ExtractedString> Extract(IEnumerable<string> razorFiles)
        {
            var results = new List<ExtractedString>();

            foreach (var file in razorFiles)
            {
                var content = File.ReadAllText(file);

                foreach (Match match in HtmlTextRegex.Matches(content))
                {
                    var rawText = match.Groups[1].Value;
                    var text = rawText.Trim();

                    if (IsInvalid(text))
                        continue;

                    results.Add(new ExtractedString
                    {
                        FilePath = file,
                        OriginalText = text,
                        ResourceKey = _registry.GetOrCreateKey(file, text),
                        StartIndex = match.Groups[1].Index,
                        Length = match.Groups[1].Length
                    });
                }
            }

            return results;
        }

        private static bool IsInvalid(string text)
        {
            return
                string.IsNullOrWhiteSpace(text) ||
                text.Length < 2 ||
                text.Length > 200 ||              // 🔒 prevents full-file capture
                text.Contains("@") ||
                text.Contains("{") ||
                text.Contains("}") ||
                text.Contains("(") ||
                text.Contains(")") ||
                !text.Any(char.IsLetter);
        }
    }
}
