namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspect;

public class EnvironmentalAspectComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
