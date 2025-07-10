using System.Text.Json;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using IoTPlatform.SensorSimulation.Models;
using IoTPlatform.SensorSimulation.Options;

namespace IoTPlatform.SensorSimulation
{
    public class SensorSimulationService : BackgroundService
    {
        private readonly ILogger<SensorSimulationService> _logger;
        private readonly MqttOptions _mqttOptions;
        private IMqttClient? _mqttClient;

        // Simulation parameters
        private readonly Random _random = new Random();
        private double _currentTemperature = 22.0;
        private double _currentHumidity = 50.0;
        private double _currentCo2 = 500.0;

        // Sensor simulation config
        private readonly string _temperatureHumiditySensorId = "sim-temp-hum-001";
        private readonly string _co2SensorId = "sim-co2-001";
        private double _temperatureHumidityBattery = 95.0;
        private double _co2Battery = 98.0;

        // Realistic data constraints
        private const double MIN_TEMP = 18.0;
        private const double MAX_TEMP = 28.0;
        private const double MIN_HUMIDITY = 30.0;
        private const double MAX_HUMIDITY = 70.0;
        private const double MIN_CO2 = 380.0;
        private const double MAX_CO2 = 2000.0;

        // Battery drain simulation
        private readonly double _batteryDrainRatePerDay = 0.5;

        public SensorSimulationService(
            IOptions<MqttOptions> mqttOptions,
            ILogger<SensorSimulationService> logger)
        {
            _mqttOptions = mqttOptions.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Sensör simülasyon servisi baþlatýlýyor...");

            await ConnectToMqttBrokerAsync(stoppingToken);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    if (_mqttClient?.IsConnected == true)
                    {
                        await SimulateAndPublishTemperatureHumidityAsync();
                        await SimulateAndPublishCo2Async();
                    }
                    else
                    {
                        _logger.LogWarning("MQTT baðlantýsý yok, yeniden baðlanmaya çalýþýlýyor...");
                        await ConnectToMqttBrokerAsync(stoppingToken);
                    }

                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Sensör simülasyonu iptal edildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sensör simülasyon servisinde hata oluþtu");
            }

            _logger.LogInformation("Sensör simülasyon servisi durduruluyor...");
        }

        private async Task ConnectToMqttBrokerAsync(CancellationToken cancellationToken)
        {
            try
            {
                var mqttFactory = new MqttFactory();
                _mqttClient = mqttFactory.CreateMqttClient();

                var mqttClientOptions = new MqttClientOptionsBuilder()
                    .WithTcpServer(_mqttOptions.Broker, _mqttOptions.Port)
                    .WithClientId($"IoTSensorSimulation-{Guid.NewGuid()}")
                    .WithCleanSession()
                    .Build();

                _mqttClient.DisconnectedAsync += async e =>
                {
                    _logger.LogWarning("MQTT baðlantýsý koptu! Yeniden baðlanýlýyor...");
                    await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
                    try
                    {
                        await _mqttClient.ConnectAsync(mqttClientOptions, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "MQTT yeniden baðlanma hatasý");
                    }
                };

                await _mqttClient.ConnectAsync(mqttClientOptions, cancellationToken);
                _logger.LogInformation("MQTT broker'a baðlantý baþarýlý: {Broker}:{Port}",
                    _mqttOptions.Broker, _mqttOptions.Port);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "MQTT baðlantýsý kurulamadý");
            }
        }

        private async Task SimulateAndPublishTemperatureHumidityAsync()
        {
            try
            {
                double batteryDrainPerSecond = _batteryDrainRatePerDay / (24 * 60 * 60);
                double currentTempHumBattery = _temperatureHumidityBattery - batteryDrainPerSecond;
                _temperatureHumidityBattery = Math.Max(0, currentTempHumBattery);

                double tempDrift = (_random.NextDouble() - 0.5) * 0.1;
                double tempNoise = (_random.NextDouble() - 0.5) * 0.2;
                _currentTemperature += tempDrift + tempNoise;

                double hourOfDay = DateTime.UtcNow.Hour + DateTime.UtcNow.Minute / 60.0;
                double tempDailyPattern = Math.Sin((hourOfDay - 6) * Math.PI / 12) * 2.0;
                double simulatedTemp = _currentTemperature + tempDailyPattern;
                simulatedTemp = Math.Max(MIN_TEMP, Math.Min(MAX_TEMP, simulatedTemp));

                double humidityDrift = (_random.NextDouble() - 0.5) * 0.2;
                double humidityNoise = (_random.NextDouble() - 0.5) * 1.0;
                _currentHumidity += humidityDrift + humidityNoise - tempDrift * 5;
                _currentHumidity = Math.Max(MIN_HUMIDITY, Math.Min(MAX_HUMIDITY, _currentHumidity));

                var sensorData = new SensorData
                {
                    Type = "temperature-humidity",
                    Source = _temperatureHumiditySensorId,
                    Temperature = Math.Round(simulatedTemp, 2),
                    Humidity = Math.Round(_currentHumidity, 2),
                    Battery = Math.Round(_temperatureHumidityBattery, 2),
                    Timestamp = DateTime.UtcNow
                };

                // DOÐRU TOPIC!
                await PublishMessageAsync(sensorData, "iot/sensor/temperature-humidity");

                _logger.LogDebug("Sýcaklýk-nem verisi yayýnlandý: Sýcaklýk={Temp}°C, Nem={Humidity}%, Batarya={Battery}%",
                    sensorData.Temperature, sensorData.Humidity, sensorData.Battery);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sýcaklýk-nem verisi simülasyonunda hata oluþtu");
            }
        }

        private async Task SimulateAndPublishCo2Async()
        {
            try
            {
                double batteryDrainPerSecond = _batteryDrainRatePerDay / (24 * 60 * 60);
                _co2Battery -= batteryDrainPerSecond;
                _co2Battery = Math.Max(0, _co2Battery);

                double co2Drift = (_random.NextDouble() - 0.5) * 5.0;
                double co2Noise = (_random.NextDouble() - 0.5) * 20.0;

                _currentCo2 += co2Drift + co2Noise;

                double hourOfDay = DateTime.UtcNow.Hour + DateTime.UtcNow.Minute / 60.0;
                double co2DailyPattern = Math.Sin((hourOfDay - 4) * Math.PI / 12) * 150.0;

                double co2Spike = 0;
                if (_random.NextDouble() < 0.02)
                {
                    co2Spike = _random.NextDouble() * 500.0;
                    _logger.LogInformation("{0} ppm deðerinde CO2 artýþý simüle ediliyor", Math.Round(co2Spike, 0));
                }

                double simulatedCo2 = _currentCo2 + co2DailyPattern + co2Spike;
                simulatedCo2 = Math.Max(MIN_CO2, Math.Min(MAX_CO2, simulatedCo2));

                if (Math.Abs(simulatedCo2 - MIN_CO2) < 1.0)
                {
                    _currentCo2 += 50.0;
                    simulatedCo2 = _currentCo2;
                    _logger.LogInformation("CO2 deðeri minimum sýnýrda sabit kalýyordu, zorla artýrýldý.");
                }

                var sensorData = new SensorData
                {
                    Type = "co2",
                    Source = _co2SensorId,
                    Co2 = Math.Round(simulatedCo2, 0),
                    Battery = Math.Round(_co2Battery, 2),
                    Timestamp = DateTime.UtcNow
                };

                await PublishMessageAsync(sensorData, "iot/sensor/co2");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CO2 verisi simülasyonunda hata oluþtu");
            }
        }

        private async Task PublishMessageAsync(SensorData sensorData, string topic)
        {
            if (_mqttClient == null || !_mqttClient.IsConnected)
            {
                _logger.LogWarning("MQTT baðlantýsý yok, mesaj gönderilemiyor.");
                return;
            }

            string json = JsonSerializer.Serialize(sensorData);

            var applicationMessage = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(json)
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .WithRetainFlag(false)
                .Build();

            await _mqttClient.PublishAsync(applicationMessage, CancellationToken.None);
            _logger.LogDebug("MQTT mesaj gönderildi (topic: {topic}): {message}", topic, json);
        }
    }
}
