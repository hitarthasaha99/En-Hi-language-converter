using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageConverter.Extractor
{
    public class RazorScanner
    {
        public List<string> GetRazorFiles(string rootPath)
        {
            return Directory
                .GetFiles(rootPath, "*.razor", SearchOption.AllDirectories)
                .ToList();
        }
    }
}
