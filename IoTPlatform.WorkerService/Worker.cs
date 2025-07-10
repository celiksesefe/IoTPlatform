using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using IoTPlatform.WorkerService.Services;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly MqttClientService _mqttClientService;

    public Worker(ILogger<Worker> logger, MqttClientService mqttClientService)
    {
        _logger = logger;
        _mqttClientService = mqttClientService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Worker servisi baþlatýldý.");

        try
        {
            await _mqttClientService.ConnectMqttAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MQTT baðlantýsý sýrasýnda bir hata oluþtu.");
        }
    }
}
