using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LanguageConverter.AI
{
    public class LlmClient
    {
        private readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("http://localhost:1234/v1/"),
            Timeout = Timeout.InfiniteTimeSpan
        };

        public async Task<bool> IsAvailableAsync()
        {
            try
            {
                var response = await _http.GetAsync("models");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> ChatAsync(string prompt, CancellationToken token)
        {
            var payload = new
            {
                model = "local-model",
                messages = new[]
                {
                new { role = "user", content = prompt }
            },
                temperature = 0.2,
                max_tokens = 800
            };

            var response = await _http.PostAsJsonAsync(
                "chat/completions",
                payload,
                token);

            response.EnsureSuccessStatusCode();

            using var json = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(token),
                cancellationToken: token);

            return json.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString()!;
        }
    }
}
