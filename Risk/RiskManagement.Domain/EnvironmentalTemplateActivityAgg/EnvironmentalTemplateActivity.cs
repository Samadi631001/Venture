using RiskManagement.Domain.EnvironmentalActivityAgg;
using RiskManagement.Domain.EnvironmentalTemplateAspectAgg;
using RiskManagement.Domain.EnvironmentalTemplateUnitAgg;
using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalTemplateActivityAgg;

public class EnvironmentalTemplateActivity : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalTemplateActivity() { }

    public EnvironmentalTemplateActivity(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalTemplateActivity values)
    {
        EnvironmentalActivityId = values.EnvironmentalActivityId;
        EnvironmentalTemplateUnitId = values.EnvironmentalTemplateUnitId;
        UnitGuid = values.UnitGuid;
        Modified(creator);
    }

    public int? EnvironmentalActivityId { get; set; }
    public int? EnvironmentalTemplateUnitId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
    public EnvironmentalActivity? EnvironmentalActivity { get; set; }
    public EnvironmentalTemplateUnit? EnvironmentalTemplateUnit { get; set; }
    public List<EnvironmentalTemplateAspect> EnvironmentalTemplateAspects { get; set; } = [];
}
