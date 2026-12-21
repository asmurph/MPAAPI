using System.ComponentModel.DataAnnotations;

namespace MPAAPI.Models
{
    public class BusinessAnalyst
    {
        [Key]
        public int StaffId { get; set; }
        public string? StaffName { get; set; }
    }
}
