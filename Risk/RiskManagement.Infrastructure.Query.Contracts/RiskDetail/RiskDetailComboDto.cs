namespace RiskManagement.Infrastructure.Query.Contracts.RiskDetail;

public class RiskDetailComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
