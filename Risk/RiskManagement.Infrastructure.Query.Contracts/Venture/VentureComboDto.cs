namespace RiskManagement.Infrastructure.Query.Contracts.Venture;

public class VentureComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
