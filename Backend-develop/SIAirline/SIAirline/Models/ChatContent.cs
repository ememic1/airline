using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIAirline.Models
{

    public class ChatContent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ChatId { get; set; }

        public Chat Chat { get; set; }

        public bool adminReply { get; set; } = false;

        [Required]
        public string Text { get; set; }

        [Required]
        public DateTime PostedAt { get; set; } = DateTime.UtcNow;
    }
}