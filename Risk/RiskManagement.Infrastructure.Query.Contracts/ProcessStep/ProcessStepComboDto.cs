namespace RiskManagement.Infrastructure.Query.Contracts.ProcessStep;

public class ProcessStepComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
