using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageConverter.Extractor
{
    public static class TextNormalizer
    {
        public static string Normalize(string text)
        {
            return string.Join(
                " ",
                text.Trim()
                    .ToLowerInvariant()
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            );
        }
    }
}
