using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using InfluxDB.Client;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using MQTTnet;
using MQTTnet.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using IoTPlatform.WorkerService.Models;

namespace IoTPlatform.WorkerService.Services
{
    public class MqttClientService
    {
        private readonly MqttOptions _mqttOptions;
        private readonly InfluxDBClient _influxClient;
        private readonly ILogger<MqttClientService> _logger;
        private readonly InfluxDbOptions _influxOptions;

        private IMqttClient? _mqttClient;

        public MqttClientService(
            IOptions<MqttOptions> mqttOptions,
            IOptions<InfluxDbOptions> influxOptions,
            InfluxDBClient influxClient,
            ILogger<MqttClientService> logger)
        {
            _mqttOptions = mqttOptions.Value;
            _influxOptions = influxOptions.Value;
            _influxClient = influxClient;
            _logger = logger;
        }

        public async Task ConnectMqttAsync(CancellationToken cancellationToken)
        {
            var mqttFactory = new MqttFactory();
            _mqttClient = mqttFactory.CreateMqttClient();

            var mqttClientOptions = new MqttClientOptionsBuilder()
                .WithTcpServer(_mqttOptions.Broker, _mqttOptions.Port)
                .WithClientId("IoTWorkerService")
                .WithCleanStart()
                .Build();

            _mqttClient.ConnectedAsync += async e =>
            {
                _logger.LogInformation("MQTT bağlantısı başarılı.");

                var subscribeBuilder = mqttFactory.CreateSubscribeOptionsBuilder();

                foreach (var topic in _mqttOptions.Topics)
                {
                    subscribeBuilder.WithTopicFilter(f => f.WithTopic(topic));
                }

                var mqttSubscribeOptions = subscribeBuilder.Build();

                await _mqttClient.SubscribeAsync(mqttSubscribeOptions, cancellationToken);
                _logger.LogInformation("Konulara abone olundu: {topics}", string.Join(", ", _mqttOptions.Topics));
            };

            _mqttClient.DisconnectedAsync += async e =>
            {
                _logger.LogWarning("MQTT bağlantısı koptu! Yeniden bağlanılıyor...");
                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
                try
                {
                    await _mqttClient.ConnectAsync(mqttClientOptions, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "MQTT yeniden bağlanma hatası");
                }
            };

            //mesaj geldiği zaman
            _mqttClient.ApplicationMessageReceivedAsync += async e =>
            {
                string payload = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);

                // JSON array değilse array formatına sok
                if (!payload.TrimStart().StartsWith("["))
                {
                    payload = $"[{payload}]";
                }

                try
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var sensorDataList = JsonSerializer.Deserialize<List<SensorData>>(payload, options);

                    if (sensorDataList != null)
                    {
                        foreach (var sensorData in sensorDataList)
                        {
                            sensorData.Source ??= "mqtt";
                            if (sensorData.Timestamp == default)
                                sensorData.Timestamp = DateTime.UtcNow;

                            if (IsValidSensorData(sensorData))
                            {
                                _logger.LogInformation(
                                   """
                                   Geçerli veri:
                                   Type: {Type}
                                   Source: {Source}
                                   Temperature: {Temperature}
                                   Humidity: {Humidity}
                                   Co2: {Co2}
                                   Battery: {Battery}
                                   Timestamp: {Timestamp}
                                   """,
                                   sensorData.Type,
                                   sensorData.Source,
                                   sensorData.Temperature?.ToString() ?? "",
                                   sensorData.Humidity?.ToString() ?? "",
                                   sensorData.Co2?.ToString() ?? "",
                                   sensorData.Battery?.ToString() ?? "",
                                   sensorData.Timestamp.ToString("o")
                                 );

                                await SaveToInfluxDB(sensorData);
                                _logger.LogInformation("Veri InfluxDB'ye kaydedildi.");
                            }
                            else
                            {
                                string reason = sensorData.Type switch
                                {
                                    "temperature-humidity" when sensorData.Co2 != null =>
                                        "\"temperature-humidity\" tipi veri 'co2' alanı içeremez.",
                                    "co2" when sensorData.Temperature != null || sensorData.Humidity != null =>
                                        "\"co2\" tipi veri 'temperature' veya 'humidity' alanı içeremez.",
                                    _ when sensorData.Temperature.HasValue && sensorData.Temperature.Value < 0 =>
                                        "Sıcaklık değeri 0'dan küçük olamaz.",
                                    _ when sensorData.Battery.HasValue && sensorData.Battery.Value < 0 =>
                                        "Batarya değeri 0'dan küçük olamaz.",
                                    _ => "Bilinmeyen 'type' değeri veya uygunsuz alan kombinasyonu."
                                };

                                _logger.LogWarning(
                                    """
                                    Geçersiz veri:
                                    Type: {Type}
                                    Source: {Source}
                                    Hata nedeni: {Reason}
                                    Gönderilen değerler:
                                    Temperature: {Temperature}
                                    Humidity: {Humidity}
                                    Co2: {Co2}
                                    Battery: {Battery}
                                    Timestamp: {Timestamp}
                                    """,
                                    sensorData.Type,
                                    sensorData.Source,
                                    reason,
                                    sensorData.Temperature?.ToString() ?? "",
                                    sensorData.Humidity?.ToString() ?? "",
                                    sensorData.Co2?.ToString() ?? "",
                                    sensorData.Battery?.ToString() ?? "",
                                    sensorData.Timestamp.ToString("o")
                                );
                            }
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Boş veya geçersiz JSON verisi alındı.");
                    }
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "JSON ayrıştırma hatası");
                }
            };

            await _mqttClient.ConnectAsync(mqttClientOptions, cancellationToken);
        }

        private bool IsValidSensorData(SensorData data)
        {
            if (data.Temperature.HasValue && data.Temperature.Value < 0)
                return false;

            if (data.Battery.HasValue && data.Battery.Value < 0)
                return false;

            return data.Type switch
            {
                "temperature-humidity" => data.Co2 == null,
                "co2" => data.Temperature == null && data.Humidity == null,
                _ => false
            };
        }

        private async Task SaveToInfluxDB(SensorData data)
        {
            var writeApi = _influxClient.GetWriteApiAsync();

            var point = PointData.Measurement("sensor_data")
                .Tag("source", data.Source)
                .Tag("type", data.Type ?? "unknown")
                .Timestamp(data.Timestamp, WritePrecision.Ns);

            if (data.Temperature.HasValue)
                point = point.Field("temperature", data.Temperature.Value);

            if (data.Humidity.HasValue)
                point = point.Field("humidity", data.Humidity.Value);

            if (data.Co2.HasValue)
                point = point.Field("co2", data.Co2.Value);

            if (data.Battery.HasValue)
                point = point.Field("battery", data.Battery.Value);

            await writeApi.WritePointAsync(point, _influxOptions.Bucket, _influxOptions.Org);

        }

        public async Task PublishMessageAsync(string topic, string message)
        {
            if (_mqttClient == null || !_mqttClient.IsConnected)
            {
                _logger.LogWarning("MQTT bağlantısı yok, mesaj gönderilemiyor.");
                return;
            }

            var applicationMessage = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(message)
                .Build();

            var result = await _mqttClient.PublishAsync(applicationMessage, CancellationToken.None);
            _logger.LogInformation("MQTT mesaj gönderildi: {message}", message);
        }
    }
}
