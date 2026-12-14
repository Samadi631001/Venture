using RiskManagement.Domain.EnvironmentalTemplateActivityAgg;
using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalTemplateAspectAgg;

public class EnvironmentalTemplateAspect : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalTemplateAspect() { }

    public EnvironmentalTemplateAspect(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalTemplateAspect values)
    {
        TableId = values.TableId;
        EnvironmentalTemplateActivityId = values.EnvironmentalTemplateActivityId;
        ProcessType = values.ProcessType;
        Modified(creator);
    }

    public int? TableId { get; set; }
    public int? EnvironmentalTemplateActivityId { get; set; }
    public byte? ProcessType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public EnvironmentalTemplateActivity? EnvironmentalTemplateActivity { get; set; }
}
