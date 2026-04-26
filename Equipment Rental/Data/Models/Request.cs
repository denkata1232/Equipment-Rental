using System.ComponentModel.DataAnnotations;

namespace Equipment_Rental.Data.Models
{
    public class Request
    {
        public int Id { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [MaxLength(500)]
        public string Comment { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = RentalStatus.Pending;

        public int UserId { get; set; }
        public Account User { get; set; } = null!;
        public ICollection<EquipmentRequest> EquipmentRequests { get; set; } = new List<EquipmentRequest>();
    }
}
