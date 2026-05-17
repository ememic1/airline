using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using SIAirline.Models; // Provjerite je li ovo ispravan namespace za vaše modele
using System;
using SIAirline.Data;   // Provjerite je li ovo ispravan namespace za vaš DbContext
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Http; // Za pristup HttpContext za query parametre

namespace SIAirline.Hubs // Provjerite je li ovo ispravan namespace za vaš Hub
{
    public class SupportChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        // Pretpostavka o modelu korisnika (primjer, prilagodite vašem modelu):
        // public class ApplicationUser
        // {
        //     public int Id { get; set; } // Ili string ako koristite GUID-ove itd.
        //     public string UserName { get; set; }
        //     public string FirstName { get; set; }
        //     public string LastName { get; set; }
        //     public string FullName => $"{FirstName} {LastName}".Trim();
        //     // ... ostala polja ...
        // }
        // I u ApplicationDbContext:
        // public DbSet<ApplicationUser> Users { get; set; } // Ili drugi naziv za DbSet korisnika

        public SupportChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendChatMessage(int chatId, string messageContent)
        {
            var httpContext = Context.GetHttpContext();
            if (httpContext == null)
            {
                Console.WriteLine("[SendChatMessage] HttpContext is null. Cannot proceed.");
                await Clients.Caller.SendAsync("ReceiveError", "Server error: HttpContext not available.");
                return;
            }

            if (!httpContext.Request.Query.ContainsKey("userId") || !httpContext.Request.Query.ContainsKey("userRole"))
            {
                await Clients.Caller.SendAsync("ReceiveError", "Simulated user ID and role are missing from connection query parameters.");
                return;
            }

            if (!int.TryParse(httpContext.Request.Query["userId"], out int currentUserId))
            {
                await Clients.Caller.SendAsync("ReceiveError", "Invalid simulated user ID format.");
                return;
            }
            string currentUserRole = httpContext.Request.Query["userRole"];
            bool isAdminOrEmployee = currentUserRole.Equals(UserRole.Admin.ToString(), StringComparison.OrdinalIgnoreCase) ||
                                     currentUserRole.Equals(UserRole.Employee.ToString(), StringComparison.OrdinalIgnoreCase);

            var chat = await _context.Chats
                                    .Include(c => c.Ticket)
                                    .SingleOrDefaultAsync(c => c.Id == chatId);

            if (chat == null)
            {
                await Clients.Caller.SendAsync("ReceiveError", $"Chat with ID {chatId} not found.");
                return;
            }

            // Admin Claiming Logic
            if (chat.AdminId == null && isAdminOrEmployee)
            {
                chat.AdminId = currentUserId;
                _context.Chats.Update(chat);
                await _context.SaveChangesAsync();

                // Dohvati ime admina koji je preuzeo chat za notifikaciju
                // Prilagodite 'Users' i svojstva korisnika ako je potrebno
                var adminClaimer = await _context.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);
                string adminClaimerName = adminClaimer?.FirstName ?? (adminClaimer?.Username ?? $"{currentUserRole} {currentUserId}");
                await Clients.Group(chat.TicketId.ToString()).SendAsync("ChatClaimed", new { chatId = chat.Id, adminId = currentUserId, adminName = adminClaimerName });
            }

            var chatContent = new ChatContent
            {
                ChatId = chat.Id,
                adminReply = isAdminOrEmployee,
                Text = messageContent,
                PostedAt = DateTime.UtcNow,
            };

            _context.ChatContents.Add(chatContent);
            await _context.SaveChangesAsync();

            // Dohvati stvarno ime pošiljatelja za prikaz
            // Prilagodite 'Users' i svojstva korisnika ako je potrebno
            string actualSenderName = $"{currentUserRole} {currentUserId}"; // Fallback
            var senderUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);
            if (senderUser != null)
            {
                actualSenderName = !string.IsNullOrWhiteSpace(senderUser.FirstName) ? senderUser.FirstName : senderUser.Username ?? actualSenderName;
            }

            await Clients.Group(chat.TicketId.ToString()).SendAsync("ReceiveMessage", new
            {
                chatId = chat.Id,
                chatContentId = chatContent.Id,
                senderType = currentUserRole,
                senderName = actualSenderName,
                isAdminReply = chatContent.adminReply,
                message = chatContent.Text,
                timestamp = chatContent.PostedAt,
            });
        }

        public async Task JoinChat(int ticketId)
        {
            Console.WriteLine($"[JoinChat] Received request to join ticket ID: {ticketId}");

            var httpContext = Context.GetHttpContext();
            if (httpContext == null)
            {
                Console.WriteLine("[JoinChat] HttpContext is null. Cannot proceed.");
                await Clients.Caller.SendAsync("ReceiveError", "Server error: HttpContext not available.");
                return;
            }

            if (!httpContext.Request.Query.ContainsKey("userId") || !httpContext.Request.Query.ContainsKey("userRole"))
            {
                await Clients.Caller.SendAsync("ReceiveError", "Simulated user ID and role are missing from connection query parameters.");
                return;
            }
            if (!int.TryParse(httpContext.Request.Query["userId"], out int currentUserId)) // currentUserId nije direktno korišten dalje osim za logiranje
            {
                await Clients.Caller.SendAsync("ReceiveError", "Invalid simulated user ID format.");
                return;
            }
            string currentUserRole = httpContext.Request.Query["userRole"]; // Za logiranje
            Console.WriteLine($"[JoinChat] Simulated User ID: {currentUserId}, Role: {currentUserRole} attempting to join chat for ticket ID: {ticketId}");


            var ticket = await _context.Tickets
                                      .Include(t => t.Chat) // Uključujemo Chat
                                                            // .Include(t => t.Customer) // Uključujemo Customer da bismo dobili CustomerId
                                      .SingleOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                Console.WriteLine($"[JoinChat] Error: Ticket with ID {ticketId} not found.");
                await Clients.Caller.SendAsync("ReceiveError", $"Ticket with ID {ticketId} not found.");
                return;
            }

            // Osiguraj da Chat postoji
            if (ticket.Chat == null)
            {
                Console.WriteLine($"[JoinChat] No chat found for ticket {ticket.Id}. Creating new placeholder chat...");
                ticket.Chat = new Chat
                {
                    TicketId = ticket.Id,
                    DateStarted = DateTime.UtcNow,
                    AdminId = null // Nema dodijeljenog admina na početku
                };
                _context.Chats.Add(ticket.Chat);
                await _context.SaveChangesAsync();
                Console.WriteLine($"[JoinChat] Placeholder Chat created and saved. Chat ID: {ticket.Chat.Id}");
                // Možda će biti potrebno ponovno učitati ticket ili chat ako EF Core ne ažurira odmah navigacijsko svojstvo
                await _context.Entry(ticket).Reference(t => t.Chat).LoadAsync();
            }
            else
            {
                Console.WriteLine($"[JoinChat] Chat already exists for ticket {ticket.Id}. Chat ID: {ticket.Chat.Id}");
            }

            string groupName = ticketId.ToString();
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            Console.WriteLine($"[JoinChat] Connection {Context.ConnectionId} successfully added to group {groupName}.");

            // Šaljemo potvrdu s ID-em chata
            await Clients.Caller.SendAsync("ChatJoinedConfirmation", ticket.Chat.Id);
            Console.WriteLine($"[JoinChat] ChatJoinedConfirmation sent with Chat ID: {ticket.Chat.Id}.");

            // --- Učitavanje i slanje povijesnih poruka ---
            var chat = ticket.Chat; // Trebao bi postojati sada
            if (chat != null)
            {
                Console.WriteLine($"[JoinChat] Loading historical messages for Chat ID: {chat.Id}");

                // Dohvati ime customera za ticket
                // Prilagodite 'Users' i svojstva korisnika ako je potrebno
                string customerFullName = $"Korisnik {ticket.CustomerId}"; // Fallback
                if (ticket.CustomerId!=null) // Provjeri je li CustomerId postavljen
                {
                    var customerUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == ticket.CustomerId);
                    if (customerUser != null)
                    {
                        customerFullName = !string.IsNullOrWhiteSpace(customerUser.FirstName) ? customerUser.FirstName : customerUser.Username ?? customerFullName;
                    }
                }


                // Dohvati ime admina, ako je dodijeljen chatu
                // Prilagodite 'Users' i svojstva korisnika ako je potrebno
                string adminFullName = "Administrator"; // Default ako admin nije dodijeljen ili nije pronađen
                if (chat.AdminId.HasValue)
                {
                    var adminUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == chat.AdminId.Value);
                    if (adminUser != null)
                    {
                        adminFullName = !string.IsNullOrWhiteSpace(adminUser.FirstName) ? adminUser.FirstName : adminUser.Username ?? $"Administrator {chat.AdminId.Value}";
                    }
                    else
                    {
                        adminFullName = $"Administrator {chat.AdminId.Value}"; // Fallback ako adminUser nije pronađen
                    }
                }

                var historicalMessages = await _context.ChatContents
                                                      .Where(cc => cc.ChatId == chat.Id)
                                                      .OrderBy(cc => cc.PostedAt)
                                                      .Select(cc => new
                                                      {
                                                          chatContentId = cc.Id,
                                                          senderType = cc.adminReply ? "admin" : "customer", // Generic type
                                                          senderName = cc.adminReply ? adminFullName : customerFullName,
                                                          message = cc.Text,
                                                          timestamp = cc.PostedAt,
                                                          isAdminReply = cc.adminReply // Ključno za klijenta
                                                      })
                                                      .ToListAsync();

                if (historicalMessages.Any())
                {
                    Console.WriteLine($"[JoinChat] Sending {historicalMessages.Count} historical messages to caller.");
                    await Clients.Caller.SendAsync("ReceiveHistoricalMessages", historicalMessages);
                }
                else
                {
                    Console.WriteLine($"[JoinChat] No historical messages found for Chat ID: {chat.Id}.");
                }
            }
            else
            {
                Console.WriteLine($"[JoinChat] CRITICAL: Chat object is null for Ticket ID: {ticketId} AFTER potential creation. Cannot load history.");
            }
            // --- KRAJ: Učitavanje i slanje povijesnih poruka ---

            Console.WriteLine($"[JoinChat] Method finished for Ticket ID: {ticketId}");
        }

        public async Task LeaveChat(int ticketId)
        {
            Console.WriteLine($"[LeaveChat] Received request to leave ticket ID: {ticketId}");
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, ticketId.ToString());
            Console.WriteLine($"[LeaveChat] Client {Context.ConnectionId} left ticket/chat group {ticketId}");
            Console.WriteLine($"[LeaveChat] Method finished for Ticket ID: {ticketId}");
        }

        public async Task SendGlobalTestMessage(string message)
        {
            Console.WriteLine($"[SendGlobalTestMessage] Received request with message: {message}");
            Console.WriteLine($"[SendGlobalTestMessage] Sending test message: {message}");
            await Clients.All.SendAsync("ReceiveTestMessage", $"Test message from server: {message} at {DateTime.Now}");
            Console.WriteLine($"[SendGlobalTestMessage] Method finished.");
        }

        public override async Task OnConnectedAsync()
        {
            var httpContext = Context.GetHttpContext();
            var simulatedUserId = httpContext?.Request.Query["userId"];
            var simulatedUserRole = httpContext?.Request.Query["userRole"];

            Console.WriteLine($"[OnConnectedAsync] Client connected: {Context.ConnectionId} (Simulated User: {simulatedUserRole} {simulatedUserId})");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception) // Promijenjeno u Exception? za .NET 6+
        {
            Console.WriteLine($"[OnDisconnectedAsync] Client disconnected: {Context.ConnectionId} (Exception: {exception?.Message})");
            await base.OnDisconnectedAsync(exception);
        }
    }
}