namespace RiskManagement.Infrastructure.Query.Contracts.ControlHeader;

public class ControlHeaderComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
