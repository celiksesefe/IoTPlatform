namespace IoTPlatform.SensorSimulation.Options
{
    public class MqttOptions
    {
        public string Broker { get; set; } = string.Empty;
        public int Port { get; set; } = 1883;
        public string[] Topics { get; set; } = Array.Empty<string>();

    }
}