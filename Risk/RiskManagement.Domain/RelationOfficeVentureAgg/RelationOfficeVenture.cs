namespace RiskManagement.Domain.RelationOfficeVentureAgg;

public sealed class RelationOfficeVenture : IPositionRecord
{
    public int Id { get; set; }
    public int? OfficeFkey { get; set; }
    public int? RelationPersVentureFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
