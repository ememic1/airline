using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using SIAirline.Data;
using SIAirline.Models; 
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace SIAirline.Controllers
{
    public class ChatContentDto
    {
        public int Id { get; set; }
        public bool AdminReply { get; set; }
        public string Text { get; set; }
        public DateTime PostedAt { get; set; }
    }

    public class UserSimpleDto
    {
        public int Id { get; set; }
        public string? Username { get; set; }
    }

    public class TicketSimpleDto
    {
        public int Id { get; set; }
        public string? TicketNumber { get; set; }   

        public string? Subject { get; set; }
        public string? Category { get; set; }
        public CustomerSimpleDto? Customer { get; set; } 
    }

    public class CustomerSimpleDto
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
    }

        public class ChatDto
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public TicketSimpleDto? Ticket { get; set; }

        public int? AdminId { get; set; }
        public UserSimpleDto? Admin { get; set; }

        public ICollection<ChatContentDto> Contents { get; set; } = new List<ChatContentDto>();

        public DateTime DateStarted { get; set; }
        public DateTime? DateEnded { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly ApplicationDbContext _context; 

        public ChatController(ApplicationDbContext context) 
        {
            _context = context;
        }

        // GET: api/Chat
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChatDto>>> GetChats()
        {
            var chats = await _context.Chats
                                      .Include(c => c.Ticket)       
                                          .ThenInclude(t => t.Customer) 
                                      .Include(c => c.Admin)          
                                      .Include(c => c.Contents)       
                                      .ToListAsync();

            if (chats == null || !chats.Any())
            {
                return NotFound("Nijedan chat nije pronađen.");
            }

            var chatDtos = chats.Select(c => MapChatToDto(c)).ToList();
            return Ok(chatDtos);
        }

        // GET: api/Chat/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ChatDto>> GetChat(int id)
        {
            var chat = await _context.Chats
                                     .Include(c => c.Ticket)
                                         .ThenInclude(t => t.Customer)
                                     .Include(c => c.Admin)
                                     .Include(c => c.Contents)
                                     .FirstOrDefaultAsync(c => c.Id == id);

            if (chat == null)
            {
                return NotFound($"Chat s ID-em {id} nije pronađen.");
            }

            var chatDto = MapChatToDto(chat);
            return Ok(chatDto);
        }

        private static ChatDto MapChatToDto(Chat chat)
        {
            return new ChatDto
            {
                Id = chat.Id,
                TicketId = chat.TicketId,
                Ticket = chat.Ticket == null ? null : new TicketSimpleDto
                {
                    Id = chat.Ticket.Id,
                    TicketNumber = chat.Ticket.TicketNumber,
                    Subject = chat.Ticket.Subject,
                    Category = chat.Ticket.Category.ToString(), 
                    Customer = chat.Ticket.Customer == null ? null : new CustomerSimpleDto
                    {
                        Id = chat.Ticket.Customer.Id,
                        FirstName = chat.Ticket.Customer.FirstName, 
                        LastName = chat.Ticket.Customer.LastName,  
                        Email = chat.Ticket.Customer.Email        
                    }
                },
                AdminId = chat.AdminId,
                Admin = chat.Admin == null ? null : new UserSimpleDto
                {
                    Id = chat.Admin.Id,
                    Username = chat.Admin.Username 
                },
                Contents = chat.Contents?.Select(content => new ChatContentDto
                {
                    Id = content.Id,
                    AdminReply = content.adminReply,
                    Text = content.Text,
                    PostedAt = content.PostedAt
                }).ToList() ?? new List<ChatContentDto>(),
                DateStarted = chat.DateStarted,
                DateEnded = chat.DateEnded
            };
        }
    }
}