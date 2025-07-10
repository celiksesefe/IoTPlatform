using IoTPlatform.SensorSimulation;
using IoTPlatform.SensorSimulation.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


var builder = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((hostContext, services) =>
    {
        // Configure options
        services.Configure<MqttOptions>(hostContext.Configuration.GetSection("Mqtt"));

        // Register the simulation service
        services.AddHostedService<SensorSimulationService>();
    });

var host = builder.Build();
await host.RunAsync();