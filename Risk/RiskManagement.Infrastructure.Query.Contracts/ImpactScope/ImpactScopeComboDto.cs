namespace RiskManagement.Infrastructure.Query.Contracts.ImpactScope;

public class ImpactScopeComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
