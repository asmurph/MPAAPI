namespace MPAAPI.Models;

public sealed class CaseWorkPortion
{
    public Guid CaseId { get; set; }
    public int PortionNumber { get; set; }
    public string? AssignedTeam { get; set; }
    public string? AssignedStaff { get; set; }
    public DateOnly? DueDate { get; set; }
}
