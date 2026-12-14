namespace RiskManagement.Infrastructure.Query.Contracts.InternalRiskType;

public class InternalRiskTypeComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
