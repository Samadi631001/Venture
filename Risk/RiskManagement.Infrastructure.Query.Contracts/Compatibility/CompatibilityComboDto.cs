namespace RiskManagement.Infrastructure.Query.Contracts.Compatibility;

public class CompatibilityComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
