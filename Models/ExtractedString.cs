using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageConverter.Models
{
    public class ExtractedString
    {
        public string FilePath { get; set; } = string.Empty;
        public string OriginalText { get; set; } = string.Empty;
        public string ResourceKey { get; set; } = string.Empty;

        // 🔴 NEW
        public int StartIndex { get; set; }
        public int Length { get; set; }
    }
}
