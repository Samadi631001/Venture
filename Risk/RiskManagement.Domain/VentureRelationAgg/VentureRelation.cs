using Epc.Domain;

namespace RiskManagement.Domain.VentureRelationAgg;

public class VentureRelation : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureRelation() { }

    public VentureRelation(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureRelation values)
    {
        RelationName = values.RelationName;
        UnitGuid = values.UnitGuid;
        Modified(creator);
    }

    public string? RelationName { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
}
