using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Data;
using SIAirline.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using System.Net;
using Microsoft.AspNetCore.Identity.Data;
using ResetPasswordRequest = SIAirline.Models.ResetPasswordRequest;
using ForgotPasswordRequest = SIAirline.Models.ForgotPasswordRequest;
using Microsoft.AspNetCore.Authorization;
using SIAirline.Services.Interfaces;

namespace SIAirline.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService; 
        private readonly EmailSettings _emailSettings;

        public UserController(
             ApplicationDbContext context,
             IEmailService emailService,        
             IOptions<EmailSettings> emailSettings)
        {
            _context = context;
            _emailService = emailService;            
            _emailSettings = emailSettings.Value;   
        }

        // GET: api/User
        [HttpGet]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers(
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
            int totalCount = await _context.Users.CountAsync();

            // Get paginated data
            var users = await _context.Users
                .Skip(itemsToSkip)
                .Take(pageSize)
                .ToListAsync();

            // Add pagination metadata to response headers
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Total-Pages", ((int)Math.Ceiling(totalCount / (double)pageSize)).ToString());
            Response.Headers.Append("X-Current-Page", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return users;
        }


        // GET: api/User/5
        [HttpGet("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        // POST: api/User
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<User>> CreateUser(User user)
        {
            // Validate user role
            if (!Enum.IsDefined(typeof(UserRole), user.Role))
            {
                return BadRequest("Invalid user role.");
            }

            // Hash password before storing
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

            // Generate verification token
            user.VerificationToken = Guid.NewGuid().ToString();

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        // PUT: api/User/5
        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(int id, User user)
        {
            if (id != user.Id)
            {
                return BadRequest();
            }

            // Validate user role
            if (!Enum.IsDefined(typeof(UserRole), user.Role))
            {
                return BadRequest("Invalid user role.");
            }

            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null)
            {
                return NotFound();
            }

            // Only update password if it's changed
            if (!string.IsNullOrEmpty(user.PasswordHash) &&
                user.PasswordHash != existingUser.PasswordHash)
            {
                existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            }

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Username = user.Username;
            existingUser.Email = user.Email;
            existingUser.Role = user.Role;
            existingUser.IsVerified = user.IsVerified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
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

        // DELETE: api/User/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }

        // Additional endpoints for user management
        // GET: api/User/admins
        [HttpGet("admins")]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<User>>> GetAdmins(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // Validate page parameters
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (pageSize < 1 || pageSize > 100)
            {
                pageSize = 10;
            }

            // Get filtered query
            var query = _context.Users.Where(u => u.Role == UserRole.Admin);

            // Get total count for pagination metadata
            int totalCount = await query.CountAsync();

            // Get paginated data
            var admins = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Add pagination metadata to response headers
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Total-Pages", ((int)Math.Ceiling(totalCount / (double)pageSize)).ToString());
            Response.Headers.Append("X-Current-Page", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return admins;
        }
    
        // GET: api/User/employees
        [HttpGet("employees")]
        //[Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<User>>> GetEmployees(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null,
            [FromQuery] bool includeInactive = false)
        {
            // Validate page parameters
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (pageSize < 1 || pageSize > 100)
            {
                pageSize = 10;
            }

            // Get filtered query
            var query = _context.Users.Where(u => u.Role == UserRole.Employee);
            
            // Apply search filter if provided
            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(u => 
                    u.FirstName.ToLower().Contains(searchTerm) || 
                    u.LastName.ToLower().Contains(searchTerm) || 
                    u.Username.ToLower().Contains(searchTerm) ||
                    u.Email.ToLower().Contains(searchTerm));
            }
            
            // Filter by verification status if requested
            if (!includeInactive)
            {
                query = query.Where(u => u.IsVerified);
            }
            
            // Get total count for pagination metadata
            int totalCount = await query.CountAsync();

            // Get paginated data with optimized query
            var employees = await query
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new User 
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Username = u.Username,
                    Email = u.Email,
                    Role = u.Role,
                    LastLogin = u.LastLogin,
                    IsVerified = u.IsVerified,
                    // Don't include sensitive data in the response
                    PasswordHash = "",
                    VerificationToken = "",
                    ResetToken = ""
                })
                .ToListAsync();

            // Add pagination metadata to response headers
            Response.Headers.Append("X-Total-Count", totalCount.ToString());
            Response.Headers.Append("X-Total-Pages", ((int)Math.Ceiling(totalCount / (double)pageSize)).ToString());
            Response.Headers.Append("X-Current-Page", pageNumber.ToString());
            Response.Headers.Append("X-Page-Size", pageSize.ToString());

            return employees;
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

            if (user != null) 
            {

                user.ResetToken = Guid.NewGuid().ToString("N"); 

                _context.Entry(user).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();

                    var frontendBaseUrl = "airline-system-si.vercel.app" ?? "ERROR_FrontendBaseUrl_Not_Set"; 
                    var resetPath = "/reset-password";
                    var encodedToken = Uri.EscapeDataString(user.ResetToken); 
                    var resetLink = $"{frontendBaseUrl}{resetPath}?token={encodedToken}";

                    await _emailService.SendPasswordResetEmailAsync(user.Email, user.FirstName, resetLink);


                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Greška u ForgotPassword (SaveChanges): {ex.Message}");
                }
            }

            return Ok(new { message = "Ako račun s navedenom e-mail adresom postoji, poslan vam je link za poništavanje lozinke." });
        }


        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.ResetToken == request.Token); 

            if (user == null)
            {
                return BadRequest(new { message = "Link za poništavanje lozinke nije važeći ili je istekao." });
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            user.ResetToken = null;

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"Greška u ResetPassword (SaveChanges): {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, "Došlo je do greške prilikom spremanja nove lozinke.");
            }

            return Ok(new { message = "Lozinka je uspješno promijenjena." });
        }
    }
}
