using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;
using SIAirline.Services.Interfaces;

namespace SIAirline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DestinationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ISearchService _searchService;

        public DestinationController(ApplicationDbContext context, ISearchService searchService)
        {
            _context = context;
            _searchService = searchService;
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Destination>>> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest("Search term must be at least 1 character");
            }

            var results = await _searchService.Search<Destination>(
                term,
                ["Name", "CityCode", "AirportCode"]
            );

            return Ok(results);
        }

        // GET: api/Destination
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Destination>>> GetDestinations(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10
        )
        {
            // Validate page parameters
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (pageSize < 1 || pageSize > 100) // Limiting max page size to prevent performance issues
            {
                pageSize = 10; // Default to 10 if invalid
            }

            // Calculate how many items to skip
            int itemsToSkip = (pageNumber - 1) * pageSize;

            // Get total count for pagination metadata
            int totalCount = await _context.Destinations.CountAsync();

            // Get paginated data
            var destinations = await _context.Destinations
                .Skip(itemsToSkip)
                .Take(pageSize)
                .ToListAsync();

            // Add pagination metadata to response headers
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Total-Pages", ((int)Math.Ceiling(totalCount / (double)pageSize)).ToString());
            Response.Headers.Append("X-Current-Page", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return destinations;
        }

        // GET: api/Destination/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Destination>>> GetAllDestinations()
        {
            var destinations = await _context.Destinations.ToListAsync();
            return destinations;
        }

        // GET: api/Destination/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Destination>> GetDestination(int id)
        {
            var destination = await _context.Destinations.FindAsync(id);

            if (destination == null)
            {
                return NotFound();
            }

            return destination;
        }

        // GET: api/Destination/byCity/{cityCode}
        [HttpGet("byCity/{cityCode}")]
        public async Task<ActionResult<IEnumerable<Destination>>> GetDestinationsByCity(string cityCode)
        {
            var destinations = await _context.Destinations
                .Where(d => d.CityCode == cityCode)
                .ToListAsync();

            if (destinations == null || !destinations.Any())
            {
                return NotFound($"No destinations found for city code: {cityCode}");
            }

            return destinations;
        }

        // GET: api/Destination/byAirport/{airportCode}
        [HttpGet("byAirport/{airportCode}")]
        public async Task<ActionResult<Destination>> GetDestinationByAirportCode(string airportCode)
        {
            var destination = await _context.Destinations
                .FirstOrDefaultAsync(d => d.AirportCode == airportCode);

            if (destination == null)
            {
                return NotFound($"No destination found with airport code: {airportCode}");
            }

            return destination;
        }

        // POST: api/Destination
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<Destination>> CreateDestination(Destination destination)
        {
            // Check if airport code already exists
            if (await _context.Destinations.AnyAsync(d => d.AirportCode == destination.AirportCode))
            {
                return BadRequest($"Airport code {destination.AirportCode} already exists");
            }

            _context.Destinations.Add(destination);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDestination), new { id = destination.Id }, destination);
        }

        // PUT: api/Destination/5
        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateDestination(int id, Destination destination)
        {
            if (id != destination.Id)
            {
                return BadRequest();
            }

            // Check if airport code already exists for a different destination
            if (await _context.Destinations.AnyAsync(d => d.AirportCode == destination.AirportCode && d.Id != id))
            {
                return BadRequest($"Airport code {destination.AirportCode} already exists for a different destination");
            }

            _context.Entry(destination).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DestinationExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Destination/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDestination(int id)
        {
            var destination = await _context.Destinations.FindAsync(id);
            if (destination == null)
            {
                return NotFound();
            }

            // Check if the destination is used in any flights
            bool isUsedInFlights = await _context.Flights
                .AnyAsync(f => f.DepartureDestinationId == id || f.ArrivalDestinationId == id);

            if (isUsedInFlights)
            {
                return BadRequest("Cannot delete destination as it is referenced by one or more flights");
            }

            _context.Destinations.Remove(destination);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //PATCH: api/Destination/5
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateDestinationStatus(int id, [FromBody] StatusUpdateModel model)
        {
            var destination = await _context.Destinations.FindAsync(id);

            if (destination == null)
            {
                return NotFound();
            }

            // Update only the status field
            destination.Status = destination.Status == DestinationType.Active ? DestinationType.Inactive : DestinationType.Active;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DestinationExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // Model for status update
        public class StatusUpdateModel
        {
            public DestinationType Active { get; set; }
        }

        private bool DestinationExists(int id)
        {
            return _context.Destinations.Any(e => e.Id == id);
        }
    }
}