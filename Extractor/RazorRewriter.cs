using LanguageConverter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LanguageConverter.Extractor
{
    public class RazorRewriter
    {
        public void Rewrite(IEnumerable<ExtractedString> items)
        {
            var byFile = items.GroupBy(x => x.FilePath);

            foreach (var group in byFile)
            {
                var content = File.ReadAllText(group.Key);

                InjectLocalizerIfMissing(ref content);

                // 🔴 Replace from bottom to top to keep indices valid
                foreach (var item in group.OrderByDescending(x => x.StartIndex))
                {
                    content = content.Remove(item.StartIndex, item.Length)
                                     .Insert(item.StartIndex,
                                         $"@L[\"{item.ResourceKey}\"]");
                }

                File.WriteAllText(group.Key, content);
            }
        }

        private static void InjectLocalizerIfMissing(ref string content)
        {
            if (content.Contains("IStringLocalizer<SharedResources>"))
                return;

            content =
                "@inject Microsoft.Extensions.Localization.IStringLocalizer<SharedResources> L\n\n"
                + content;
        }
    }
}
