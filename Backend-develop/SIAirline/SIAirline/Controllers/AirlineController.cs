using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;
using SIAirline.Services;

namespace SIAirline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AirlineController(ApplicationDbContext context) : ControllerBase
    {
        private readonly ApplicationDbContext _context = context;
        // GET: api/Airline/all
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Airline>>> GetAllAirlines()
        {
            var airlines = await _context.Airlines
                .Include(a => a.Aircraft)
                .ToListAsync();

            return airlines;
        }

        // GET: api/Airline
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Airline>>> GetAirlines(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // Validate page parameters
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (pageSize < 1 || pageSize > 100) // Limiting max page size
            {
                pageSize = 10; // Default to 10 if invalid
            }

            // Get total count for pagination metadata
            int totalCount = await _context.Airlines.CountAsync();

            // Get paginated data
            var airlines = await _context.Airlines
                .Include(a => a.Aircraft)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Add pagination metadata to response headers
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Total-Pages", ((int)Math.Ceiling(totalCount / (double)pageSize)).ToString());
            Response.Headers.Append("X-Current-Page", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return airlines;
        }

        // GET: api/Airline/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Airline>> GetAirline(int id)
        {
            var airline = await _context.Airlines
                .Include(a => a.Aircraft)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (airline == null)
            {
                return NotFound($"No airline found with ID: {id}");
            }

            return airline;
        }

        // GET: api/Airline/byIATA/{iata}
        [HttpGet("byIATA/{iata}")]
        public async Task<ActionResult<Airline>> GetAirlineByIATA(string iata)
        {
            var airline = await _context.Airlines
                .Include(a => a.Aircraft)
                .FirstOrDefaultAsync(a => a.IATA == iata);

            if (airline == null)
            {
                return NotFound($"No airline found with IATA code: {iata}");
            }

            return airline;
        }

        // GET: api/Airline/byICAO/{icao}
        [HttpGet("byICAO/{icao}")]
        public async Task<ActionResult<Airline>> GetAirlineByICAO(string icao)
        {
            var airline = await _context.Airlines
                .Include(a => a.Aircraft)
                .FirstOrDefaultAsync(a => a.ICAO == icao);

            if (airline == null)
            {
                return NotFound($"No airline found with ICAO code: {icao}");
            }

            return airline;
        }

        // GET: api/Airline/{id}/aircraft
        [HttpGet("{id}/aircraft")]
        public async Task<ActionResult<IEnumerable<Aircraft>>> GetAirlineAircraft(int id)
        {
            if (!await _context.Airlines.AnyAsync(a => a.Id == id))
            {
                return NotFound($"No airline found with ID: {id}");
            }

            var aircraft = await _context.Aircrafts
                .Where(a => a.AirlineId == id)
                .ToListAsync();

            return aircraft;
        }

        // POST: api/Airline
        [HttpPost]
        public async Task<ActionResult<Airline>> CreateAirline(Airline airline)
        {
            // Check if IATA code already exists
            if (await _context.Airlines.AnyAsync(a => a.IATA == airline.IATA))
            {
                return BadRequest($"Airline with IATA code {airline.IATA} already exists");
            }

            // Check if ICAO code already exists
            if (await _context.Airlines.AnyAsync(a => a.ICAO == airline.ICAO))
            {
                return BadRequest($"Airline with ICAO code {airline.ICAO} already exists");
            }

            _context.Airlines.Add(airline);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAirline), new { id = airline.Id }, airline);
        }

        // PUT: api/Airline/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAirline(int id, Airline airline)
        {
            if (id != airline.Id)
            {
                return BadRequest();
            }

            // Check if IATA code already exists for a different airline
            if (await _context.Airlines.AnyAsync(a => a.IATA == airline.IATA && a.Id != id))
            {
                return BadRequest($"Airline with IATA code {airline.IATA} already exists for a different airline");
            }

            // Check if ICAO code already exists for a different airline
            if (await _context.Airlines.AnyAsync(a => a.ICAO == airline.ICAO && a.Id != id))
            {
                return BadRequest($"Airline with ICAO code {airline.ICAO} already exists for a different airline");
            }

            _context.Entry(airline).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AirlineExists(id))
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

        // DELETE: api/Airline/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAirline(int id)
        {
            var airline = await _context.Airlines.FindAsync(id);
            if (airline == null)
            {
                return NotFound("$No airline found with ID: {id}");
            }

            // Check if the airline is used by any aircraft
            bool isUsedByAircraft = await _context.Aircrafts.AnyAsync(a => a.AirlineId == id);
            if (isUsedByAircraft)
            {
                return BadRequest("Cannot delete airline as it is referenced by one or more aircraft");
            }

            _context.Airlines.Remove(airline);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AirlineExists(int id)
        {
            return _context.Airlines.Any(e => e.Id == id);
        }
    }
}