using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIAirline.Services.Interfaces;

namespace SIAirline.Controllers
{
    [Route("api/[controller]")]
    public class FlightSearchController : ControllerBase
    {
        private readonly IFlightSearchService _flightSearchService;

        public FlightSearchController(IFlightSearchService flightSearchService)
        {
            _flightSearchService = flightSearchService;
        }

        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> SearchFlights(
            [FromQuery] string? from,
            [FromQuery] string? to,
            [FromQuery] DateTime? date,
            [FromQuery] string? seatClass
        )
        {
            var results = await _flightSearchService.SearchFlightsAsync(from, to, date, seatClass);
            return Ok(results);
        }
    }
}