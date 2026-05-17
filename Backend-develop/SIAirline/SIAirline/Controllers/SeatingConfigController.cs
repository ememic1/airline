using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;

namespace SIAirline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeatingConfigController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SeatingConfigController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/SeatingConfig
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SeatingConfig>>> GetSeatingConfigs()
        {
            return await _context.SeatingConfigs
                .Include(s => s.Aircraft)
                .ToListAsync();
        }

        // GET: api/SeatingConfig/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SeatingConfig>> GetSeatingConfig(int id)
        {
            var seatingConfig = await _context.SeatingConfigs
                .Include(s => s.Aircraft)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (seatingConfig == null)
            {
                return NotFound();
            }

            return seatingConfig;
        }

        // POST: api/SeatingConfig
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<SeatingConfig>> CreateSeatingConfig(SeatingConfig seatingConfig)
        {
            // Check if aircraft exists
            var aircraft = await _context.Aircrafts.FindAsync(seatingConfig.AircraftId);
            if (aircraft == null)
            {
                return BadRequest($"Aircraft with ID {seatingConfig.AircraftId} does not exist");
            }

            // Check if a seating config for this class already exists for this aircraft
            var existingConfig = await _context.SeatingConfigs
                .FirstOrDefaultAsync(s => s.AircraftId == seatingConfig.AircraftId && s.SeatClass == seatingConfig.SeatClass);

            if (existingConfig != null)
            {
                return BadRequest($"Seating configuration for {seatingConfig.SeatClass} class already exists for this aircraft");
            }

            _context.SeatingConfigs.Add(seatingConfig);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSeatingConfig), new { id = seatingConfig.Id }, seatingConfig);
        }

        // PUT: api/SeatingConfig/5
        // PUT: api/SeatingConfig/5
        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateSeatingConfig(int id, SeatingConfig seatingConfig)
        {
            if (id != seatingConfig.Id)
            {
                return BadRequest();
            }

            // Check if aircraft exists
            var aircraft = await _context.Aircrafts.FindAsync(seatingConfig.AircraftId);
            if (aircraft == null)
            {
                return BadRequest($"Aircraft with ID {seatingConfig.AircraftId} does not exist");
            }

            // Check if a seating config for this class already exists for this aircraft (excluding the current one)
            var existingConfig = await _context.SeatingConfigs
                .FirstOrDefaultAsync(s => s.AircraftId == seatingConfig.AircraftId &&
                                      s.SeatClass == seatingConfig.SeatClass &&
                                      s.Id != id);

            if (existingConfig != null)
            {
                return BadRequest($"Another seating configuration for {seatingConfig.SeatClass} class already exists for this aircraft");
            }

            _context.Entry(seatingConfig).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SeatingConfigExists(id))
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

        // Delete certain seating config
        // DELETE: api/SeatingConfig/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSeatingConfig(int id)
        {
            var seatingConfig = await _context.SeatingConfigs.FindAsync(id);
            if (seatingConfig == null)
            {
                return NotFound();
            }

            _context.SeatingConfigs.Remove(seatingConfig);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Delete all seating configs for a specific aircraft
        // DELETE: api/SeatingConfig/aircraft/5
        [HttpDelete("aircraft/{aircraftId}")]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSeatingConfigsByAircraft(int aircraftId)
        {
            var seatingConfigs = await _context.SeatingConfigs
                .Where(s => s.AircraftId == aircraftId)
                .ToListAsync();
            if (seatingConfigs == null || !seatingConfigs.Any())
            {
                return NotFound($"No seating configurations found for aircraft with ID: {aircraftId}");
            }
            _context.SeatingConfigs.RemoveRange(seatingConfigs);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST: api/SeatingConfig/batch
        [HttpPost("batch")]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateBatchSeatingConfigs(int aircraftId, [FromBody] List<SeatingConfig> configs)
        {
            // Check for more than 3 configs
            if (configs.Count > 3)
            {
                return BadRequest("Cannot add more than 3 seating configurations at once");
            }

            // Check for unique seat class
            var seatClasses = configs.Select(c => c.SeatClass).Distinct().ToList();
            if (seatClasses.Count != configs.Count)
            {
                return BadRequest("Duplicate seat classes found in the provided configurations");
            }

            // Check if aircraft exists
            var aircraft = await _context.Aircrafts.FindAsync(aircraftId);
            if (aircraft == null)
            {
                return BadRequest($"Aircraft with ID {aircraftId} does not exist");
            }

            // Remove existing configs for this aircraft
            var existingConfigs = await _context.SeatingConfigs
                .Where(s => s.AircraftId == aircraftId)
                .ToListAsync();

            _context.SeatingConfigs.RemoveRange(existingConfigs);

            // Set the AircraftId for all configs
            foreach (var config in configs)
            {
                config.AircraftId = aircraftId;
            }

            // Add new configs
            _context.SeatingConfigs.AddRange(configs);
            await _context.SaveChangesAsync();

            return Ok("Seating configurations added successfully");
        }

        // GET: api/SeatingConfig/aircraft/5/summary
        [HttpGet("aircraft/{id}/summary")]
        public async Task<ActionResult<object>> GetSeatingConfigSummary(int id)
        {
            var configs = await _context.SeatingConfigs
                .Where(s => s.AircraftId == id)
                .ToListAsync();

            if (configs == null || !configs.Any())
            {
                return NotFound($"No seating configurations found for aircraft with ID: {id}");
            }

            // Calculate total seats and format as per requirements (F10C20Y120)
            int firstClassSeats = 0;
            int businessClassSeats = 0;
            int economyClassSeats = 0;

            foreach (var config in configs)
            {
                int seatCount = config.RowCount * config.SeatsPerRow;

                switch (config.SeatClass)
                {
                    case SeatClass.First:
                        firstClassSeats = seatCount;
                        break;
                    case SeatClass.Business:
                        businessClassSeats = seatCount;
                        break;
                    case SeatClass.Economy:
                        economyClassSeats = seatCount;
                        break;
                }
            }

            int totalSeats = firstClassSeats + businessClassSeats + economyClassSeats;

            string configSummary = "";
            if (firstClassSeats > 0) configSummary += $"F{firstClassSeats}";
            if (businessClassSeats > 0) configSummary += $"C{businessClassSeats}";
            if (economyClassSeats > 0) configSummary += $"Y{economyClassSeats}";

            var summary = new
            {
                AircraftId = id,
                ConfigSummary = configSummary,
                TotalSeats = totalSeats,
                FirstClassSeats = firstClassSeats,
                BusinessClassSeats = businessClassSeats,
                EconomyClassSeats = economyClassSeats,
                Configurations = configs
            };

            return summary;
        }

        private bool SeatingConfigExists(int id)
        {
            return _context.SeatingConfigs.Any(e => e.Id == id);
        }
    }
}