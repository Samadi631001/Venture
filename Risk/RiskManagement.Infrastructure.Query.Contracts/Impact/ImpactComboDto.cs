namespace RiskManagement.Infrastructure.Query.Contracts.Impact;

public class ImpactComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
