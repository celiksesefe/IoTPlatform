namespace IoTPlatform.Api.Models
{
    public class SensorData
    {
        public string Type { get; set; }
        public string Source { get; set; }
        public double? Temperature { get; set; }
        public double? Humidity { get; set; }
        public double? Co2 { get; set; }
        public double? Battery { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
