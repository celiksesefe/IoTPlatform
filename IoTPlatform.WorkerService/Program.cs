using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using InfluxDB.Client;
using IoTPlatform.WorkerService.Models;
using IoTPlatform.WorkerService.Services;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((hostContext, services) =>
    {
        var configuration = hostContext.Configuration;
   
        services.Configure<MqttOptions>(configuration.GetSection("Mqtt"));
        services.Configure<InfluxDbOptions>(configuration.GetSection("InfluxDB"));

        var influxOptions = configuration.GetSection("InfluxDB").Get<InfluxDbOptions>();
        if (influxOptions == null)
            throw new Exception("InfluxDB ayarlarý yüklenemedi!");

        services.AddSingleton<InfluxDBClient>(_ =>
            new InfluxDBClient(influxOptions.Url, influxOptions.Token));
        services.AddSingleton<MqttClientService>();
        services.AddHostedService<Worker>();

        services.AddLogging(config =>
        {
            config.AddConsole();
            config.SetMinimumLevel(LogLevel.Information);
        });
    });

await builder.RunConsoleAsync();
