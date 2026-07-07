using System.Text.Json.Serialization;

namespace LlmClient.Models
{
    public class OpenAIPayload
    {
        [JsonPropertyName("model")]
        public required string Model { get; set; }

        [JsonPropertyName("temperature")]
        public int Temperature { get; } = 0;

        [JsonPropertyName("messages")]
        public required List<PayloadMessage> Messages { get; set; }
    }

    public class PayloadMessage
    {
        [JsonPropertyName("role")]
        public required string Role { get; set; }

        [JsonPropertyName("content")]
        public required string Content { get; set; }
    }

    public enum Role { system, user }
}
