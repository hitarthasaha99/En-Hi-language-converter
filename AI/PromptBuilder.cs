using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LanguageConverter.AI
{
    public static class PromptBuilder
    {
        public static string Build(Dictionary<string, string> keyTextMap)
        {
            var input = keyTextMap.Select(x => new
            {
                key = x.Key,
                text = x.Value,
                context = "UI label"
            });

            var json = JsonSerializer.Serialize(input, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            return $"""
        You are translating UI strings for a web application.

        Target language: Hindi

        Rules:
        - Use formal, neutral Hindi suitable for software UI
        - Do NOT transliterate English unless unavoidable
        - Keep translations concise
        - Do NOT add punctuation
        - Return VALID JSON only
        - Keys must remain unchanged

        Input JSON:
        {json}
        """;
        }
    }
}
