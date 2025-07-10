using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Api.Services;
using IoTPlatform.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace IoTPlatform.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class SensorsController : ControllerBase
    {
        private readonly InfluxDbService _influxService;

        public SensorsController(InfluxDbService influxService)
        {
            _influxService = influxService;
        }

        // En son sensör verilerini getirir
        [HttpGet("latest")]
        public async Task<ActionResult<List<SensorData>>> GetLatestSensorData()
        {
            var data = await _influxService.GetLatestSensorDataAsync();
            return Ok(data);
        }

        // Ham veya ortalama (aggregated) sensör verilerini zaman aralýðýna göre getirir
        [HttpGet("range")]
        public async Task<ActionResult<List<SensorData>>> GetSensorDataByTimeRange(
            [FromQuery] DateTime start,
            [FromQuery] DateTime end,
            [FromQuery] string? type = null,
            [FromQuery] bool aggregated = false,
            [FromQuery] string? bucket = null)
        {
            if (start >= end)
            {
                return BadRequest("Start time must be before end time");
            }

            var data = await _influxService.GetSensorDataByRangeAsync(start, end, type, aggregated, bucket);
            return Ok(data);
        }
    }
}
