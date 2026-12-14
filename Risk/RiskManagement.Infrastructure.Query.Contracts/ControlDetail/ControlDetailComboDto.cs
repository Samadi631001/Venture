namespace RiskManagement.Infrastructure.Query.Contracts.ControlDetail;

public class ControlDetailComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
