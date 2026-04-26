using System.ComponentModel.DataAnnotations;

namespace Equipment_Rental.Data.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public ICollection<Account> Users { get; set; } = new List<Account>();
    }
}
