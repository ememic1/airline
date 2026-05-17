using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using Org.BouncyCastle.Asn1.Ocsp;
using SIAirline.DTOs;
using ResetPasswordRequest = SIAirline.Models.ResetPasswordRequest;
using ForgotPasswordRequest = SIAirline.Models.ForgotPasswordRequest;
using SIAirline.Services.Interfaces;

namespace SIAirline.Controllers
{
    public class CustomerProfileUpdateDto
    {
        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        [EmailAddress]
        [MaxLength(255)]
        public string? Email { get; set; }

        [MinLength(6)]
        public string? Password { get; set; }
    }


    public class CustomerCreateDto
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }
    }

    public class CustomerUpdateDto
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        public string Password { get; set; }

        public bool IsVerified { get; set; }
    }

    public class BookingResponse
    {
        public int Id { get; set; }
        public string SeatNumber { get; set; }
        public string SeatClass { get; set; }
        public DateTime BookingTime { get; set; }
        public string Status { get; set; }
        public string? ExtraReservations { get; set; }
        public int FlightId { get; set; }
        public int CustomerId { get; set; }
        public BookingFlightInfoDto Flight { get; set; }
    }

    public class TicketContentResponseDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public DateTime PostedAt { get; set; }
        public string Status { get; set; }
    }

    public class TicketResponse
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; }
        public string Category { get; set; }
        public string Subject { get; set; }
        public bool HasChat { get; set; }
        public int? ChatId { get; set; }
        public DateTime DateCreated { get; set; }
        public string Status { get; set; }
        public string Description { get; set; } // Dodano: Originalni opis tiketa

    }

    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly EmailSettings _emailSettings;


        public CustomerController(
            ApplicationDbContext context,
             IEmailService emailService,
             IOptions<EmailSettings> emailSettings)
        {
            _context = context;
            _emailService = emailService;
            _emailSettings = emailSettings.Value;
        }

        // GET: api/Customer
        [HttpGet]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers(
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

            // Calculate how many items to skip
            int itemsToSkip = (pageNumber - 1) * pageSize;

            // Get total count for pagination metadata
            int totalCount = await _context.Customers.CountAsync();

            // Get paginated data
            var customers = await _context.Customers
                .Skip(itemsToSkip)
                .Take(pageSize)
                .ToListAsync();

            // Add pagination metadata to response headers
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Total-Pages", ((int)Math.Ceiling(totalCount / (double)pageSize)).ToString());
            Response.Headers.Append("X-Current-Page", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return customers;
        }

        // GET: api/Customer/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetCustomer(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Loyalty)          // pulls the related row in one round‑trip
                .Where(c => c.Id == id)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Username = c.Username,
                    LoyaltyId = c.LoyaltyId,
                    LoyaltyPoints = c.Loyalty.Points,    // <- comes from the joined table
                    LoyaltyClass = (int)c.Loyalty.Class // Assuming LoyaltyClass is an enum with integer values
                })
                .SingleOrDefaultAsync();

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }


        // POST: api/Customer
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<Customer>> CreateCustomer(CustomerCreateDto customerDto)
        {
            // Check if username or email is already in use
            if (await _context.Customers.AnyAsync(c => c.Username == customerDto.Username))
            {
                return BadRequest(new { message = "Username is already taken" });
            }

            if (await _context.Customers.AnyAsync(c => c.Email == customerDto.Email))
            {
                return BadRequest(new { message = "Email is already registered" });
            }

            // Create new loyalty record first
            var loyalty = new Loyalty
            {
                Points = 0.0,
                Class = LoyaltyClass.Bronze,
                BookingCount = 0
            };

            _context.Loyalty.Add(loyalty);
            await _context.SaveChangesAsync(); // Save to get the loyalty ID

            // Create new customer with loyalty reference
            var customer = new Customer
            {
                FirstName = customerDto.FirstName,
                LastName = customerDto.LastName,
                Username = customerDto.Username,
                Email = customerDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(customerDto.Password),
                IsVerified = true, // Set to true by default for admin-created accounts
                VerificationToken = "",
                ResetToken = "",
                LoyaltyId = loyalty.Id // Set the foreign key
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
        }

        // PUT: api/Customer/5
        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCustomer(int id, CustomerUpdateDto customerDto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            // Check if username exists (except for this user)
            if (customerDto.Username != customer.Username &&
                await _context.Customers.AnyAsync(c => c.Username == customerDto.Username))
            {
                return BadRequest(new { message = "Username is already taken" });
            }

            // Check if email exists (except for this user)
            if (customerDto.Email != customer.Email &&
                await _context.Customers.AnyAsync(c => c.Email == customerDto.Email))
            {
                return BadRequest(new { message = "Email is already registered" });
            }

            // Update customer data
            customer.FirstName = customerDto.FirstName;
            customer.LastName = customerDto.LastName;
            customer.Username = customerDto.Username;
            customer.Email = customerDto.Email;
            customer.IsVerified = customerDto.IsVerified;

            // Only update password if provided
            if (!string.IsNullOrEmpty(customerDto.Password))
            {
                customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(customerDto.Password);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(id))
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

        // DELETE: api/Customer/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/Customer/profile
        [HttpPatch("profile")]
        //[Authorize(Roles = "Customer")]
        public async Task<IActionResult> UpdateCustomerProfile([FromBody] CustomerProfileUpdateDto customerUpdate)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier || c.Type == "id");

            if (userIdClaim == null)
                return Unauthorized("Customer ID not found in token.");

            if (!int.TryParse(userIdClaim.Value, out int customerId))
                return Unauthorized("Invalid customer ID.");

            var existingCustomer = await _context.Customers.FindAsync(customerId);
            if (existingCustomer == null)
                return NotFound("Customer not found.");

            if (!string.IsNullOrWhiteSpace(customerUpdate.FirstName))
                existingCustomer.FirstName = customerUpdate.FirstName;

            if (!string.IsNullOrWhiteSpace(customerUpdate.LastName))
                existingCustomer.LastName = customerUpdate.LastName;

            if (!string.IsNullOrWhiteSpace(customerUpdate.Email))
                existingCustomer.Email = customerUpdate.Email;

            if (!string.IsNullOrWhiteSpace(customerUpdate.Password))
            {
                // Example: hash the password (replace with your actual hashing logic)
                existingCustomer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(customerUpdate.Password);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "A database error occurred while updating the profile.");
            }

            return Ok("Customer profile updated successfully.");
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

            if (user != null)
            {

                user.ResetToken = Guid.NewGuid().ToString("N");
                user.ResetTokenExpires = DateTime.UtcNow.AddHours(1);

                _context.Entry(user).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();

                    var frontendBaseUrl = _emailSettings.FrontendBaseUrl?.TrimEnd('/') ?? "ERROR_FrontendBaseUrl_Not_Set";
                    var resetPath = "/reset-password";
                    var encodedToken = Uri.EscapeDataString(user.ResetToken);
                    var resetLink = $"{frontendBaseUrl}{resetPath}?token={encodedToken}";

                    await _emailService.SendPasswordResetEmailAsync(user.Email, user.FirstName, resetLink);


                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in ForgotPassword (SaveChanges): {ex.Message}");
                }
            }

            return Ok(new { message = "If an account with the provided email address exists, a password reset link has been sent." });
        }


        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var utcNow = DateTime.UtcNow;
            Customer user = null;

            try
            {
                user = await _context.Customers.FirstOrDefaultAsync(c =>
                    c.ResetToken == request.Token &&
                    c.ResetTokenExpires > utcNow);

                if (user == null)
                {
                    return BadRequest(new { message = "The password reset link is invalid or has expired." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while verifying the token.",
                    errorDetails = ex.Message,

                });
            }

            try
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while processing the new password.",
                    errorDetails = ex.Message,
                });
            }

            user.ResetToken = "";
            user.ResetTokenExpires = null;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                string innerError = ex.InnerException?.Message;

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while saving the new password.",
                    errorDetails = ex.Message,
                    innerErrorDetails = innerError,

                });
            }

            return Ok(new { message = "Password has been successfully changed." });
        }


        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }

        [HttpGet("{id}/mybookings")]
        [ProducesResponseType(typeof(IEnumerable<BookingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<BookingResponse>>> GetMyBookings(int customerId)
        {
            var customerExists = await _context.Customers.AnyAsync(c => c.Id == customerId);
            if (!customerExists)
            {
                return NotFound($"Customer with ID {customerId} not found.");
            }

            var bookings = await _context.Bookings
                .AsNoTracking()
                .Where(b => b.CustomerId == customerId)
                .Include(b => b.Flight)
                .Select(b => new BookingResponse
                {
                    Id = b.Id,
                    SeatNumber = b.SeatNumber,
                    SeatClass = b.SeatClass.ToString(),
                    BookingTime = b.BookingTime,
                    Status = b.Status.ToString(),
                    ExtraReservations = b.ExtraReservations,
                    FlightId = b.FlightId,
                    CustomerId = b.CustomerId,
                    Flight = b.Flight == null ? null : new BookingFlightInfoDto
                    {
                        DepartureTime = b.Flight.DepartureTime,

                    }
                })
                .OrderByDescending(b => b.BookingTime)
                .ToListAsync();

            return Ok(bookings);
        }

        [HttpGet("{customerId}/mytickets")]
        [ProducesResponseType(typeof(IEnumerable<TicketResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // Dodano za slučaj da customerId nije validan
        public async Task<ActionResult<IEnumerable<TicketResponse>>> GetMyTickets(int customerId)
        {
            if (customerId <= 0)
            {
                return BadRequest("Invalid customer ID.");
            }

            var customerExists = await _context.Customers.AnyAsync(c => c.Id == customerId);
            if (!customerExists)
            {
                return NotFound($"Customer with ID {customerId} not found.");
            }

            var tickets = await _context.Tickets
                .AsNoTracking()
                .Where(ticket => ticket.CustomerId == customerId)
                .Include(ticket => ticket.Contents)
                .Include(ticket => ticket.Chat)
                .OrderByDescending(ticket => ticket.DateCreated)
                .Select(ticket => new TicketResponse
                {
                    Id = ticket.Id,
                    TicketNumber = ticket.TicketNumber,
                    Category = ticket.Category.ToString(),
                    Subject = ticket.Subject,
                    HasChat = ticket.hasChat,
                    ChatId = ticket.Chat != null ? ticket.Chat.Id : (int?)null,
                    DateCreated = ticket.DateCreated,
                    Status = ticket.Contents != null && ticket.Contents.Any()
                                   ? ticket.Contents.OrderByDescending(c => c.PostedAt).First().Status.ToString()
                                   : TicketStatus.Open.ToString(),
                    Description =  ticket.Contents != null && ticket.Contents.Any()
                                   ? ticket.Contents.OrderByDescending(c => c.PostedAt).First().Text
                                   : "N/A",
                })
                .ToListAsync();

            return Ok(tickets);
        }


    }
}
