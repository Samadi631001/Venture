using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
using RiskManagement.Domain.EnvironmentalTemplateActivityAgg;
using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalActivityAgg;

public class EnvironmentalActivity : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalActivity() { }

    public EnvironmentalActivity(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalActivity values)
    {
        Description = values.Description;
        Exception = values.Exception;
        ProcessType = values.ProcessType;
        Modified(creator);
    }

    public string? Description { get; set; }
    public bool? Exception { get; set; }
    public short? ProcessType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<EnvironmentalAssessmentDetail> EnvironmentalAssessmentDetails { get; set; } = [];
    public List<EnvironmentalTemplateActivity> EnvironmentalTemplateActivities { get; set; } = [];
}
