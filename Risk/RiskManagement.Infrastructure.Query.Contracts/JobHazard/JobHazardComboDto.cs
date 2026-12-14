namespace RiskManagement.Infrastructure.Query.Contracts.JobHazard;

public class JobHazardComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
