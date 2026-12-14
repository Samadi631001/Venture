using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
using RiskManagement.Domain.EnvironmentalParameterAgg;
using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalMeasurementAgg;

public class EnvironmentalMeasurement : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalMeasurement() { }

    public EnvironmentalMeasurement(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalMeasurement values)
    {
        EnvironmentalParameterId = values.EnvironmentalParameterId;
        ParameterQtyFeatureEffectsId = values.ParameterQtyFeatureEffectsId;
        EnvironmentalAssessmentDetailId = values.EnvironmentalAssessmentDetailId;
        Amount = values.Amount;
        EnvironmentalParameterGuid = values.EnvironmentalParameterGuid;
        Modified(creator);
    }

    public int? EnvironmentalParameterId { get; set; }
    public int? ParameterQtyFeatureEffectsId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public double? Amount { get; set; }
    public string? EnvironmentalParameterGuid { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public EnvironmentalParameter? EnvironmentalParameter { get; set; }
    public EnvironmentalAssessmentDetail? EnvironmentalAssessmentDetail { get; set; }
}
