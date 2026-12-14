namespace RiskManagement.Infrastructure.Query.Contracts.RiskHeader;

public class RiskHeaderComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
