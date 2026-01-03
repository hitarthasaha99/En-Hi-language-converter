using LanguageConverter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LanguageConverter.Resources
{
    public class ResxWriter
    {
        public void Write(string outputPath, IEnumerable<ExtractedString> items)
        {
            var root = new XElement("root",
        new XElement("resheader",
            new XAttribute("name", "resmimetype"),
            new XElement("value", "text/microsoft-resx")
        ),
        new XElement("resheader",
            new XAttribute("name", "version"),
            new XElement("value", "2.0")
        ),
        new XElement("resheader",
            new XAttribute("name", "reader"),
            new XElement("value", "System.Resources.ResXResourceReader")
        ),
        new XElement("resheader",
            new XAttribute("name", "writer"),
            new XElement("value", "System.Resources.ResXResourceWriter")
        )
    );

            foreach (var item in items.DistinctBy(x => x.ResourceKey))
            {
                root.Add(
                    new XElement("data",
                        new XAttribute("name", item.ResourceKey),
                        new XElement("value", item.OriginalText)
                    )
                );
            }

            var doc = new XDocument(root);
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
            doc.Save(outputPath);
        }

        public void WriteHindi(string path, Dictionary<string, string> translations)
        {
            var root = new XElement("root",
        new XElement("resheader",
            new XAttribute("name", "resmimetype"),
            new XElement("value", "text/microsoft-resx")
        ),
        new XElement("resheader",
            new XAttribute("name", "version"),
            new XElement("value", "2.0")
        ),
        new XElement("resheader",
            new XAttribute("name", "reader"),
            new XElement("value", "System.Resources.ResXResourceReader")
        ),
        new XElement("resheader",
            new XAttribute("name", "writer"),
            new XElement("value", "System.Resources.ResXResourceWriter")
        )
    );

            foreach (var kv in translations)
            {
                root.Add(
                    new XElement("data",
                        new XAttribute("name", kv.Key),
                        new XElement("value", kv.Value)
                    )
                );
            }

            new XDocument(root).Save(path);
        }
    }
}
