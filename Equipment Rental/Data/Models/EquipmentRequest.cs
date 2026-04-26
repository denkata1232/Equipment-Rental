using System.ComponentModel.DataAnnotations;

namespace Equipment_Rental.Data.Models
{
    public class EquipmentRequest
    {
        public int Id { get; set; }

        public int RentalRequestId { get; set; }

        public int EquipmentItemId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public Request Request { get; set; } = null!;
        public Equipment Equipment { get; set; } = null!;
    }
}
