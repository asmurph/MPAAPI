using System.ComponentModel.DataAnnotations;

namespace MPAAPI.Models
{
    public class MedicalResearchConsultant
    {
        [Key]
        public int StaffId { get; set; }
        public string? StaffName { get; set; }
    }
}
