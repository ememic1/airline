using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIAirline.Models
{
    public class Feedback
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        [Required]
        public string Text { get; set; }

        [Required]
        public DateTime DateSubmitted { get; set; } = DateTime.UtcNow;
    }
}