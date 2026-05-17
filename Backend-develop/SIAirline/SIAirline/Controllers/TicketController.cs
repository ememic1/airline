using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.DTOs;
using SIAirline.Models;
using SIAirline.Utils;

namespace SIAirline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ApplicationDbContext _context;        
        public TicketController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Ticket
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketSummaryDto>>> GetTickets(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? customerId = null)
        {
            // Ensure valid pagination parameters
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            // Build the query
            var query = _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Contents)
                .AsQueryable();

            // Filter by customer if specified
            if (customerId.HasValue)
            {
                query = query.Where(t => t.CustomerId == customerId.Value);
            }

            // Apply pagination and execute query
            var tickets = await query
                .OrderByDescending(t => t.DateCreated)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Map to DTOs
            var ticketDtos = tickets.Select(t => new TicketSummaryDto
            {
                Id = t.Id,
                TicketNumber = t.TicketNumber,
                Category = t.Category.ToString(),
                Subject = t.Subject,
                DateCreated = t.DateCreated,
                hasChat=t.hasChat,
                LastStatus = t.Contents.OrderByDescending(c => c.PostedAt).FirstOrDefault()?.Status.ToString() ?? "Unknown",
                Customer = new CustomerBasicInfoDto
                {
                    Id = t.Customer.Id,
                    FirstName = t.Customer.FirstName,
                    LastName = t.Customer.LastName,
                    Email = t.Customer.Email
                }
            }).ToList();

            return Ok(ticketDtos);
        }


        // GET: api/Ticket/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TicketDetailDto>> GetTicket(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Contents.OrderByDescending(c => c.PostedAt))
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound();
            }

            var ticketDto = new TicketDetailDto
            {
                Id = ticket.Id,
                TicketNumber = ticket.TicketNumber,
                Category = ticket.Category.ToString(),
                Subject = ticket.Subject,
                DateCreated = ticket.DateCreated,
                hasChat= ticket.hasChat,
                Customer = new CustomerBasicInfoDto
                {
                    Id = ticket.Customer.Id,
                    FirstName = ticket.Customer.FirstName,
                    LastName = ticket.Customer.LastName,
                    Email = ticket.Customer.Email
                },
                Contents = ticket.Contents
                    .OrderBy(c => c.PostedAt).Select(c => new TicketContentDto
                    {
                        Id = c.Id,
                        Text = c.Text,
                        PostedAt = c.PostedAt,
                        Status = c.Status.ToString()
                    }).ToList()
            };            return Ok(ticketDto);
        }

        // GET: api/Ticket/Customer/5
        [HttpGet("Customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<TicketSummaryDto>>> GetTicketsByCustomer(
            int customerId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // Check if customer exists
            var customerExists = await _context.Customers.AnyAsync(c => c.Id == customerId);
            if (!customerExists)
            {
                return NotFound($"Customer with ID {customerId} not found.");
            }

            // Ensure valid pagination parameters
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            // Build the query
            var query = _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Contents)
                .Where(t => t.CustomerId == customerId)
                .AsQueryable();

            // Apply pagination and execute query
            var tickets = await query
                .OrderByDescending(t => t.DateCreated)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Map to DTOs
            var ticketDtos = tickets.Select(t => new TicketSummaryDto
            {
                Id = t.Id,
                TicketNumber = t.TicketNumber,
                Category = t.Category.ToString(),
                Subject = t.Subject,
                DateCreated = t.DateCreated,
                LastStatus = t.Contents.OrderByDescending(c => c.PostedAt).FirstOrDefault()?.Status.ToString() ?? "Unknown",
                Customer = new CustomerBasicInfoDto
                {
                    Id = t.Customer.Id,
                    FirstName = t.Customer.FirstName,
                    LastName = t.Customer.LastName,
                    Email = t.Customer.Email
                }
            }).ToList();

            return Ok(ticketDtos);
        }

        // POST: api/Ticket
        [HttpPost]
        public async Task<ActionResult<TicketDetailDto>> CreateTicket(TicketCreateDto ticketCreateDto)
        {
            // Check if customer exists
            var customer = await _context.Customers.FindAsync(ticketCreateDto.CustomerId);
            if (customer == null)
            {
                return NotFound($"Customer with ID {ticketCreateDto.CustomerId} not found.");
            }

            // Generate a new ticket number
            string ticketNumber = TicketNumberGenerator.GenerateSecure();

            // Create new ticket
            var ticket = new Ticket
            {
                TicketNumber = ticketNumber,
                Category = ticketCreateDto.Category,
                Subject = ticketCreateDto.Subject,
                CustomerId = ticketCreateDto.CustomerId,
                hasChat = false,
                DateCreated = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            // Create initial ticket content
            var ticketContent = new TicketContent
            {
                TicketId = ticket.Id,
                Text = ticketCreateDto.InitialMessage,
                PostedAt = DateTime.UtcNow,
                Status = TicketStatus.Open
            };

            _context.TicketContents.Add(ticketContent);            
            await _context.SaveChangesAsync();

            // Return the newly created ticket
            return await GetTicket(ticket.Id);
        }

        // POST: api/Ticket/{id}/reply
        [HttpPost("{ticketId}/reply")]
        public async Task<ActionResult<TicketSummaryDto>> ReplyToTicket(int ticketId, [FromBody] ReplyTicketContentDto dto)
        {
            // Get ticket
            var ticket = await _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Contents) // Maybe unnecessary (used only to return all contents in response)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                return NotFound($"No ticket with ID {ticketId}");
            }

            // Check if customer or admin
            var isAdmin = false;
            if (dto.IsAdmin)
            {
                // Check if admin exists
                var adminExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
                if (adminExists)
                {
                    isAdmin = true;
                }
                else
                {
                    return BadRequest($"Admin with ID {dto.UserId} does not exist.");
                }
            } else
            {
                // Check if customer exists
                var customerExists = await _context.Customers.AnyAsync(c => c.Id == dto.UserId);
                if (!customerExists)
                {
                    return BadRequest($"Customer with ID {dto.UserId} does not exist.");
                }
            }

            // Check for TicketStatus for Customers
            List<TicketStatus> validStatuses = new List<TicketStatus> { TicketStatus.Open, TicketStatus.InProgress };
            if (!isAdmin && !validStatuses.Contains(dto.TicketStatus))
            {
                return BadRequest($"Customers cannot change the ticket status.");
            }

            var latestTicketContent = await _context.TicketContents
                .Where(tc => tc.TicketId == ticketId)
                .OrderByDescending(tc => tc.PostedAt)
                .FirstOrDefaultAsync();

            // New content
            var defaultStatus = latestTicketContent?.Status ?? TicketStatus.Open;
            var newContent = new TicketContent
            {
                TicketId = ticketId,
                IsAdminReply = isAdmin,
                PostedAt = DateTime.UtcNow,
                Status = isAdmin ? dto.TicketStatus : defaultStatus,
                Text = dto.Text
            };

            _context.TicketContents.Add(newContent);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Adding new ticket content failed");
            }

            var ticketDto = new TicketSummaryDto
            {
                Id = ticket.Id,
                TicketNumber = ticket.TicketNumber,
                Category = ticket.Category.ToString(),
                Subject = ticket.Subject,
                DateCreated = ticket.DateCreated,
                hasChat = ticket.hasChat,
                LastStatus = ticket.Contents.OrderByDescending(c => c.PostedAt).FirstOrDefault()?.Status.ToString() ?? "Unknown",
                Customer = new CustomerBasicInfoDto
                {
                    Id = ticket.Customer.Id,
                    FirstName = ticket.Customer.FirstName,
                    LastName = ticket.Customer.LastName,
                    Email = ticket.Customer.Email
                }
            }; 
            
            return Ok(ticketDto);
        }

        // PATCH: api/Ticket/{id}/EnableChat
        [HttpPatch("{id}/EnableChat")]
        public async Task<IActionResult> EnableChat(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);

            if (ticket == null)
            {
                return NotFound($"Ticket with ID {id} not found.");
            }

            ticket.hasChat = true;
            _context.Entry(ticket).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TicketExists(id))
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

        private bool TicketExists(int id)
        {
            return _context.Tickets.Any(e => e.Id == id);
        }
    }
}
