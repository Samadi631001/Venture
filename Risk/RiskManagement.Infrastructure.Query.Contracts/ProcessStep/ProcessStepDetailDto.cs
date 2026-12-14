namespace RiskManagement.Infrastructure.Query.Contracts.ProcessStep;

public class ProcessStepDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? FirstDescription { get; set; }
    public string? SecondDescription { get; set; }
}
