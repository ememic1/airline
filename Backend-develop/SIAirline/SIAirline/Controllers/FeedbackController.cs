using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIAirline.Models;
using SIAirline.Data;  
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SIAirline.Controllers
{

    public class FeedbackCreateDto
    {
        public int CustomerId { get; set; }
        public string Text { get; set; }
    }

    public class FeedbackDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Text { get; set; }
        public DateTime DateSubmitted { get; set; }

    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        public PagedResult(List<T> items, int count, int pageNumber, int pageSize)
        {
            Items = items;
            TotalCount = count;
            PageSize = pageSize;
            PageNumber = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        }
    }

    [Route("api/[controller]")] 
    [ApiController]
    public class FeedbacksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private const int MaxPageSize = 50; 


        public FeedbacksController(ApplicationDbContext context) 
        {
            _context = context;
        }

        // GET: api/feedbacks
        [HttpGet]
        public async Task<ActionResult<PagedResult<FeedbackDto>>> GetFeedbacks(
             [FromQuery] int pageNumber = 1,
             [FromQuery] int pageSize = 10)
        {
            if (pageSize > MaxPageSize)
            {
                pageSize = MaxPageSize;
            }
            if (pageSize <= 0) pageSize = 10;
            if (pageNumber <= 0) pageNumber = 1; 

            var query = _context.Feedback 
                                .Include(f => f.Customer)
                                .OrderByDescending(f => f.DateSubmitted); 


            var totalCount = await query.CountAsync();

            var feedbacksForPage = await query
                                        .Skip((pageNumber - 1) * pageSize)
                                        .Take(pageSize)
                                        .ToListAsync();

            var feedbackDtos = feedbacksForPage.Select(feedback => new FeedbackDto
            {
                Id = feedback.Id,
                CustomerId = feedback.CustomerId,
                CustomerName = (feedback.Customer != null) ? $"{feedback.Customer.FirstName} {feedback.Customer.LastName}" : "Nepoznati korisnik",
                Text = feedback.Text,
                DateSubmitted = feedback.DateSubmitted
            }).ToList();

            var pagedResult = new PagedResult<FeedbackDto>(feedbackDtos, totalCount, pageNumber, pageSize);

            return Ok(pagedResult);
        }

        // GET: api/feedbacks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FeedbackDto>> GetFeedback(int id)
        {
            var feedbackFromDb = await _context.Feedback 
                                             .Include(f => f.Customer) 
                                             .FirstOrDefaultAsync(f => f.Id == id);

            if (feedbackFromDb == null)
            {
                return NotFound($"Feedback with ID {id} not found.");
            }

            var feedbackDto = new FeedbackDto
            {
                Id = feedbackFromDb.Id,
                CustomerId = feedbackFromDb.CustomerId,
                CustomerName = feedbackFromDb.Customer?.FirstName + " " + feedbackFromDb.Customer?.LastName,
                Text = feedbackFromDb.Text,
                DateSubmitted = feedbackFromDb.DateSubmitted
            };

            return Ok(feedbackDto);
        }


        // POST: api/feedbacks
        [HttpPost]
        public async Task<IActionResult> CreateFeedback([FromBody] FeedbackCreateDto feedbackDto)
        {

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == feedbackDto.CustomerId);
            if (customer == null)
                return NotFound("Customer not found");



            var feedback = new Feedback
            {
                CustomerId = feedbackDto.CustomerId,
                Text = feedbackDto.Text,
                Customer = customer
            };

            _context.Feedback.Add(feedback);
            await _context.SaveChangesAsync();


            return CreatedAtAction(nameof(GetFeedback), new { id = feedback.Id }, new FeedbackDto
            {
                Id = feedback.Id,
                CustomerId = customer.Id,
                CustomerName = customer.FirstName + " " + customer.LastName,
                Text = feedback.Text,
                DateSubmitted = DateTime.UtcNow,

            });
        }

        private bool FeedbackExists(int id)
        {
            return _context.Feedback.Any(e => e.Id == id);
        }
    }
}