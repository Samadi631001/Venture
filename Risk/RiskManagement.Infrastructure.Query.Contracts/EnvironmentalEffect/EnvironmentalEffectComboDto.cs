namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffect;

public class EnvironmentalEffectComboDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = null!;
}
