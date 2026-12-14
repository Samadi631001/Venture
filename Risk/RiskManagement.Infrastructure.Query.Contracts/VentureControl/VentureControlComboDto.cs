namespace RiskManagement.Infrastructure.Query.Contracts.VentureControl;

public class VentureControlComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
