using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageConverter.Extractor
{
    public static class ResourceKeyGenerator
    {
        public static string Generate(string filePath, string text)
        {
            var fileName = Path.GetFileNameWithoutExtension(filePath);
            var sanitized = new string(text
                .Where(char.IsLetterOrDigit)
                .ToArray());

            return $"{fileName}_{sanitized}";
        }
    }
}
