using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LanguageConverter.AI
{
    public class TranslationService
    {
        private readonly LlmClient _client = new();

        public async Task<Dictionary<string, string>> TranslateAsync(
            Dictionary<string, string> source)
        {
            var result = new Dictionary<string, string>();
            var total = source.Count;
            var index = 0;

            var stopwatch = Stopwatch.StartNew();

            foreach (var (key, text) in source)
            {
                index++;

                Console.WriteLine(
                    $"[{index}/{total}] Translating: \"{Truncate(text)}\"");

                using var cts = new CancellationTokenSource(
                    TimeSpan.FromMinutes(3)); // per-item safety

                var prompt = BuildPrompt(text);

                try
                {
                    var translated = await _client.ChatAsync(prompt, cts.Token);
                    result[key] = translated.Trim();
                }
                catch (TaskCanceledException)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("    ⚠ Timeout – skipped");
                    Console.ResetColor();
                }

                Console.WriteLine(
                    $"    ✓ Done ({stopwatch.Elapsed:mm\\:ss})");
            }

            stopwatch.Stop();
            return result;
        }

        private static string BuildPrompt(string input)
            => $"""
        Translate the following UI text to Hindi.
        Keep it short and natural.
        Do not add explanations.

        Text:
        {input}
        """;

        private static string Truncate(string text, int max = 40)
            => text.Length <= max ? text : text[..max] + "...";
    }
}
