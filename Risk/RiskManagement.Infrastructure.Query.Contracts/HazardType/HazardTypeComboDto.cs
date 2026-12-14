namespace RiskManagement.Infrastructure.Query.Contracts.HazardType;

public class HazardTypeComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
