using LlmClient.Models;
using System.Text;
using System.Text.Json;

namespace LlmClient
{
    public class OpenAIClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _openAiUrl = ConfigLoader.GetSetting("url");
        private readonly string key = Environment.GetEnvironmentVariable("SrsAgent")!;

        public OpenAIClient()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",key );
        }

        public async Task<string> PostPayloadAsync(OpenAIPayload payload)
        {
            var json = JsonSerializer.Serialize(payload);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_openAiUrl, content);

            response.EnsureSuccessStatusCode();

            var responseJons = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseJons);

            return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").ToString()!;
        }
    }
}
