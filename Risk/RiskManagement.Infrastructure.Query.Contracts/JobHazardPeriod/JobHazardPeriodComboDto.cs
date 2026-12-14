namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardPeriod;

public class JobHazardPeriodComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
