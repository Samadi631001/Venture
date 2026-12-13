namespace RiskManagement.Domain.ForceRiskAgg;

public sealed class ForceRisk : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public string? Abbreviation { get; set; }
    public int? ApproachFkey { get; set; }
    public bool? IsFormIdentity { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
