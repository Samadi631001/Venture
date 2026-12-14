namespace RiskManagement.Infrastructure.Query.Contracts.RiskControl;

public class RiskControlComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
