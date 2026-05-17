using System.ComponentModel.DataAnnotations;

namespace SIAirline.Models
{
    public enum UserRole
    {
        Admin = 0,
        Employee = 1,
    }

    public class User
    {
        [Key]
        public int Id { get; set; }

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
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; }

        [Required]
        public UserRole Role { get; set; } = UserRole.Employee;

        public DateTime? LastLogin { get; set; }

        [Required]
        public bool IsVerified { get; set; }

        [Required]
        [MaxLength(100)]
        public string VerificationToken { get; set; }

        [Required]
        [MaxLength(100)]
        public string ResetToken { get; set; }
        
        public DateTime? ResetTokenExpires { get; set; }
    }
}