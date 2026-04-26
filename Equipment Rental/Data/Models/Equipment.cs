using System.ComponentModel.DataAnnotations;

namespace Equipment_Rental.Data.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(64)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int AvailableQuantity { get; set; }

        public string PhotoUrl { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Condition { get; set; } = string.Empty;

        public ICollection<EquipmentRequest> EquipmentRequests { get; set; } = new List<EquipmentRequest>();
    }
}
