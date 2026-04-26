using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Equipment_Rental.Data.Models
{
    public class Account
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public int RoleId { get; set; }

        public Role Role { get; set; } = null!;
        public ICollection<Request> RentalRequests { get; set; } = new List<Request>();
	}
}
