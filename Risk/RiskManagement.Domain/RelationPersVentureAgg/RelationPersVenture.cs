namespace RiskManagement.Domain.RelationPersVentureAgg;

public sealed class RelationPersVenture : IPositionRecord
{
    public int Id { get; set; }
    public int? PersoneliFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
