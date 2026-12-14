namespace RiskManagement.Infrastructure.Query.Contracts.VentureResponse;

public class VentureResponseComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
