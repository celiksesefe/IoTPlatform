using System.Text.Json.Serialization;

namespace IoTPlatform.SensorSimulation.Models
{
    public class SensorData
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("source")]
        public string Source { get; set; } = string.Empty;

        [JsonPropertyName("temperature")]
        public double? Temperature { get; set; }

        [JsonPropertyName("humidity")]
        public double? Humidity { get; set; }

        [JsonPropertyName("co2")]
        public double? Co2 { get; set; }

        [JsonPropertyName("battery")]
        public double? Battery { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }
    }
}