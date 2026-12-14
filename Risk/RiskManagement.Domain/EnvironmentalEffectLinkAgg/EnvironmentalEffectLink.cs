using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalEffectLinkAgg;

public class EnvironmentalEffectLink : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalEffectLink() { }

    public EnvironmentalEffectLink(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalEffectLink values)
    {
        TableValueId = values.TableValueId;
        EnvironmentalAssessmentDetailId = values.EnvironmentalAssessmentDetailId;
        Type = values.Type;
        Modified(creator);
    }

    public int? TableValueId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public short? Type { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public EnvironmentalAssessmentDetail? EnvironmentalAssessmentDetail { get; set; }
}
