namespace RiskManagement.Domain.VentureRelationAgg;

public sealed class VentureRelation : IPositionRecord
{
    public int Id { get; set; }
    public string? VRName { get; set; }
    public int? OfficeFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
