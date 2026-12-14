namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardFactor;

public class JobHazardFactorComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
