using System.Text.Json.Serialization;

namespace DDnsUpdater
{
    public class DnsRecord
    {
        [JsonPropertyName("id")]
        public long? Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("ttl")]
        public int Ttl { get; set; } = 3600;

        [JsonPropertyName("prio")]
        public int Prio { get; set; } = 0;
    }
}