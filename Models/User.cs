using System.ComponentModel.DataAnnotations;

namespace CandidateTest.Web.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}