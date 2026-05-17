using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;

namespace SIAirline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AircraftController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AircraftController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Aircraft
        // GET: api/Aircraft?pageNumber=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aircraft>>> GetAircraft(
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
            int totalCount = await _context.Aircrafts.CountAsync();

            // Get paginated data
            var aircraft = await _context.Aircrafts
                .Include(a => a.Flights)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Add pagination metadata to response headers
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Total-Pages", ((int)Math.Ceiling(totalCount / (double)pageSize)).ToString());
            Response.Headers.Append("X-Current-Page", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return Ok(aircraft);
        }

        // GET: api/Aircraft/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Aircraft>> GetAircraft(int id)
        {
            var aircraft = await _context.Aircrafts
                .Include(a => a.Flights)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aircraft == null)
            {
                return NotFound($"No aircraft found with ID: {id}");
            }

            return Ok(aircraft);
        }

        // GET: api/Aircraft/byModel/{model}
        [HttpGet("byModel/{model}")]
        public async Task<ActionResult<IEnumerable<Aircraft>>> GetAircraftByModel(string model)
        {
            var aircraft = await _context.Aircrafts
                .Where(a => a.Model == model)
                .ToListAsync();

            if (aircraft == null || !aircraft.Any())
            {
                return NotFound($"No aircraft found with model: {model}");
            }

            return Ok(aircraft);
        }

        // GET: api/Aircraft/5/seating
        [HttpGet("{id}/seating")]
        public async Task<ActionResult<IEnumerable<SeatingConfig>>> GetAircraftSeating(int id)
        {
            var seatingConfigs = await _context.SeatingConfigs
                .Where(s => s.AircraftId == id)
                .ToListAsync();

            if (seatingConfigs == null || !seatingConfigs.Any())
            {
                return NotFound($"No seating configurations found for aircraft with ID: {id}");
            }

            return Ok(seatingConfigs);
        }

        // GET: api/Aircraft/byAirline/{airlineId}
        [HttpGet("byAirline/{airlineId}")]
        public async Task<ActionResult<IEnumerable<Aircraft>>> GetAircraftByAirline(int airlineId)
        {
            var aircraft = await _context.Aircrafts
                .Where(a => a.AirlineId == airlineId)
                .ToListAsync();

            if (aircraft == null || !aircraft.Any())
            {
                return NotFound($"No aircraft found for airline with ID: {airlineId}");
            }

            return Ok(aircraft);
        }

        // POST: api/Aircraft
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<Aircraft>> CreateAircraft(Aircraft aircraft)
        {
            // Check if registration number already exists
            if (await _context.Aircrafts.AnyAsync(a => a.RegistrationNumber == aircraft.RegistrationNumber))
            {
                return BadRequest($"Aircraft with registration number {aircraft.RegistrationNumber} already exists");
            }
            if (!await _context.Airlines.AnyAsync(a => a.Id == aircraft.AirlineId))
            {
                return BadRequest($"Airline with ID {aircraft.AirlineId} doesn't exist");
            }

            _context.Aircrafts.Add(aircraft);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAircraft), new { id = aircraft.Id }, aircraft);
        }

        // PUT: api/Aircraft/5
        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateAircraft(int id, Aircraft aircraft)
        {
            if (id != aircraft.Id)
            {
                return BadRequest();
            }

            // Check if registration number already exists for a different aircraft
            if (await _context.Aircrafts.AnyAsync(a => a.RegistrationNumber == aircraft.RegistrationNumber && a.Id != id))
            {
                return BadRequest($"Aircraft with registration number {aircraft.RegistrationNumber} already exists for a different aircraft");
            }

            _context.Entry(aircraft).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AircraftExists(id))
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

        // DELETE: api/Aircraft/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAircraft(int id)
        {
            var aircraft = await _context.Aircrafts.FindAsync(id);
            if (aircraft == null)
            {
                return NotFound($"Aircraft with ID {id} doesn't exist.");
            }

            // Check if the aircraft is used in any flights
            bool isUsedInFlights = await _context.Flights.AnyAsync(f => f.AircraftId == id);
            if (isUsedInFlights)
            {
                return BadRequest("Cannot delete aircraft as it is referenced by one or more flights");
            }

            // Delete all seating configurations for this aircraft
            var seatingConfigs = await _context.SeatingConfigs.Where(s => s.AircraftId == id).ToListAsync();
            _context.SeatingConfigs.RemoveRange(seatingConfigs);

            _context.Aircrafts.Remove(aircraft);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AircraftExists(int id)
        {
            return _context.Aircrafts.Any(e => e.Id == id);
        }
    }
}

