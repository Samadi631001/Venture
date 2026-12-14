namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffect;

public class EnvironmentalEffectDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public short ProcessType { get; set; }
}
