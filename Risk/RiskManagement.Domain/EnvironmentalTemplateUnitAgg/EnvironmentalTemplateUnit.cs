using RiskManagement.Domain.EnvironmentalTemplateActivityAgg;
using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalTemplateUnitAgg;

public class EnvironmentalTemplateUnit : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalTemplateUnit() { }

    public EnvironmentalTemplateUnit(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalTemplateUnit values)
    {
        ProcessType = values.ProcessType;
        UnitGuid = values.UnitGuid;
        Modified(creator);
    }

    public short ProcessType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
    public List<EnvironmentalTemplateActivity> EnvironmentalTemplateActivities { get; set; } = [];
}
