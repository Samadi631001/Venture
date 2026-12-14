namespace RiskManagement.Infrastructure.Query.Contracts.ProcessPeriod;

public class ProcessPeriodComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
