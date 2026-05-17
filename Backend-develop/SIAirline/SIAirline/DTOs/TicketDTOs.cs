using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SIAirline.Models;

namespace SIAirline.DTOs
{
    public class TicketCreateDto
    {
        [Required]
        public TicketCategory Category { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Subject { get; set; }
        
        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        public string InitialMessage { get; set; }

        public bool hasChat { get; set; } = false;
    }
    
    public class TicketContentDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public DateTime PostedAt { get; set; }
        public string Status { get; set; }
    }
    
    public class TicketDetailDto
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; }
        public string Category { get; set; }
        public string Subject { get; set; }
        public DateTime DateCreated { get; set; }
        public CustomerBasicInfoDto Customer { get; set; }
        public List<TicketContentDto> Contents { get; set; }
        public bool hasChat { get; set; }
    }
    
    public class TicketSummaryDto
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; }
        public string Category { get; set; }
        public string Subject { get; set; }
        public DateTime DateCreated { get; set; }
        public string LastStatus { get; set; }
        public CustomerBasicInfoDto Customer { get; set; }
        public bool hasChat { get; set; }
    }
    
    public class CustomerBasicInfoDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }

    public class ReplyTicketContentDto
    {
        public int UserId { get; set; }
        public bool IsAdmin { get; set; }
        public TicketStatus TicketStatus { get; set; }
        public string Text { get; set; }
    }
}
