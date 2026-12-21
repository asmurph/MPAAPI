using System.ComponentModel.DataAnnotations;

namespace MPAAPI.Models
{
    public class PricingStaff
    {
        [Key]
        public int StaffId { get; set; }
        public string? StaffName { get; set; }
    }
}
