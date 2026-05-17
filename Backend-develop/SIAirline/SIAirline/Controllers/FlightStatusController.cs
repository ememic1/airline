using Microsoft.AspNetCore.Mvc;

namespace SIAirline 
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightStatusController : ControllerBase
    {
        private readonly FlightStatusUpdateIntervalService _intervalService;

        public FlightStatusController(FlightStatusUpdateIntervalService intervalService)
        {
            _intervalService = intervalService;
        }

        [HttpPost("interval")]
        public IActionResult SetInterval([FromBody] int seconds)
        {
            if(seconds < 60)
            {
                return BadRequest("Interval must be at least 60 seconds.");
            }

            _intervalService.Interval = TimeSpan.FromSeconds(seconds);
            return Ok(new {Message = "Interval updated successfully.", NewInterval = _intervalService.Interval});
        }

        [HttpGet("interval")]
        public IActionResult GetInterval()
        {
            return Ok(new {CurrentInterval = _intervalService.Interval});
        }

    }
}