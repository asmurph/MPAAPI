using System.ComponentModel.DataAnnotations;

namespace MPAAPI.Models
{
    public class CMDResearchAnalystStaff
    {
        [Key]
        public int StaffId { get; set; }
        public string? StaffName { get; set; }
    }
}
