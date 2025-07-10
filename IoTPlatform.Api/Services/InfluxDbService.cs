using InfluxDB.Client;
using InfluxDB.Client.Core.Flux.Domain;
using IoTPlatform.Api.Models;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;

namespace IoTPlatform.Api.Services
{
    public class InfluxDbService
    {
        private readonly InfluxDBClient _client;
        private readonly string _bucket;
        private readonly string _org;
        private readonly ILogger<InfluxDbService> _logger;

        public InfluxDbService(IOptions<InfluxDbOptions> options, InfluxDBClient client, ILogger<InfluxDbService> logger)
        {
            var influxOptions = options.Value;
            _client = client;
            _bucket = influxOptions.Bucket;
            _org = influxOptions.Org;
            _logger = logger;
        }

        public async Task<List<SensorData>> GetLatestSensorDataAsync(int count = 10)
        {
            try
            {
                var query = $@"
                    from(bucket: ""{_bucket}"")
                    |> range(start: -1h)
                    |> filter(fn: (r) => r._measurement == ""sensor_data"")
                    |> sort(columns: [""_time""], desc: true)
                    |> limit(n: {count * 4})
                ";

                var fluxTables = await _client.GetQueryApi().QueryAsync(query, _org);
                return GroupSensorData(fluxTables, count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetLatestSensorDataAsync baþarýsýz oldu.");
                return new List<SensorData>();
            }
        }

        public async Task<List<SensorData>> GetSensorDataByRangeAsync(DateTime start, DateTime end, string? type, bool aggregated, string? bucket)
        {
            try
            {
                var startStr = start.ToUniversalTime().ToString("o"); //UTC zaman dilimi
                var endStr = end.ToUniversalTime().ToString("o");

                var typeFilter = string.IsNullOrEmpty(type)
                    ? ""
                    : $@"|> filter(fn: (r) => r[""type""] == ""{type}"")";

                var query = new System.Text.StringBuilder();

                if (aggregated && !string.IsNullOrWhiteSpace(bucket))
                {
                    query.Append($@"
                        from(bucket: ""{_bucket}"")
                        |> range(start: {startStr}, stop: {endStr})
                        |> filter(fn: (r) => r._measurement == ""sensor_data"")
                        |> filter(fn: (r) => 
                                r._field == ""temperature"" or 
                                r._field == ""humidity"" or 
                                r._field == ""battery"" or 
                                r._field == ""co2"")
                        {typeFilter}
                        |> group(columns: [""type"", ""_field""])
                        |> aggregateWindow(every: {bucket}, fn: mean, createEmpty: false)
                        |> yield(name: ""mean"")
                    ");
                }
                else
                {
                    query.Append($@"
                        from(bucket: ""{_bucket}"")
                        |> range(start: {startStr}, stop: {endStr})
                        |> filter(fn: (r) => r._measurement == ""sensor_data"")
                        {typeFilter}
                        |> sort(columns: [""_time""])
                    ");
                }

                var fluxTables = await _client.GetQueryApi().QueryAsync(query.ToString(), _org);
                return GroupSensorData(fluxTables);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetSensorDataByRangeAsync baþarýsýz oldu.");
                return new List<SensorData>();
            }
        }

        private List<SensorData> GroupSensorData(IEnumerable<FluxTable> fluxTables, int? maxCount = null)
        {
            var grouped = new Dictionary<DateTime, SensorData>();

            foreach (var table in fluxTables)
            {
                foreach (var record in table.Records)
                {
                    var time = record.GetTimeInDateTime().GetValueOrDefault();

                    if (!grouped.TryGetValue(time, out var data))
                    {
                        data = new SensorData
                        {
                            Timestamp = time,
                            Source = record.GetValueByKey("source")?.ToString() ?? "unknown"
                        };
                        grouped[time] = data;
                    }

                    var field = record.GetField();
                    var value = record.GetValue();

                    switch (field)
                    {
                        case "temperature":
                            data.Temperature = Convert.ToDouble(value); break;
                        case "humidity":
                            data.Humidity = Convert.ToDouble(value); break;
                        case "co2":
                            data.Co2 = Convert.ToDouble(value); break;
                        case "battery":
                            data.Battery = Convert.ToDouble(value); break;
                    }
                }
            }

            foreach (var sensor in grouped.Values)
            {
                sensor.Type = sensor.Co2.HasValue ? "co2" : "temperature-humidity";
            }

            var ordered = grouped.Values.OrderByDescending(d => d.Timestamp);
            return maxCount.HasValue ? ordered.Take(maxCount.Value).ToList() : ordered.ToList();
        }
    }
}
