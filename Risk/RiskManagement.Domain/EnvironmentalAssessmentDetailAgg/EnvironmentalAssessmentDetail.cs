using RiskManagement.Domain.EnvironmentalActivityAgg;
using RiskManagement.Domain.EnvironmentalAssessmentAgg;
using RiskManagement.Domain.EnvironmentalEffectLinkAgg;
using RiskManagement.Domain.EnvironmentalMeasurementAgg;
using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;

public class EnvironmentalAssessmentDetail : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalAssessmentDetail() { }

    public EnvironmentalAssessmentDetail(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalAssessmentDetail values)
    {
        EnvironmentalAssessmentId = values.EnvironmentalAssessmentId;
        EnvironmentalActivityId = values.EnvironmentalActivityId;
        PhysicalScore = values.PhysicalScore;
        PhysicalId = values.PhysicalId;
        DischargeScore = values.DischargeScore;
        DischargeId = values.DischargeId;
        ToxicityScore = values.ToxicityScore;
        ToxicityId = values.ToxicityId;
        ControlScore = values.ControlScore;
        ControlId = values.ControlId;
        DegreeScore = values.DegreeScore;
        DegreeId = values.DegreeId;
        SensitivityScore = values.SensitivityScore;
        SensitivityId = values.SensitivityId;
        LifeCycleScore = values.LifeCycleScore;
        LifeCycleId = values.LifeCycleId;
        LegalRequirementScore = values.LegalRequirementScore;
        LegalRequirementId = values.LegalRequirementId;
        ResourceWasteScore = values.ResourceWasteScore;
        ResourceWasteId = values.ResourceWasteId;
        Quantity = values.Quantity;
        ProbabilityScore = values.ProbabilityScore;
        ProbabilityId = values.ProbabilityId;
        DetectionScore = values.DetectionScore;
        DetectabilityId = values.DetectabilityId;
        ControlCoefficient = values.ControlCoefficient;
        CoefficientId = values.CoefficientId;
        Actions = values.Actions;
        IsNormal = values.IsNormal;
        IsAbnormal = values.IsAbnormal;
        IsEmergency = values.IsEmergency;
        DangerType = values.DangerType;
        Modified(creator);
    }

    public int? EnvironmentalAssessmentId { get; set; }
    public int? EnvironmentalActivityId { get; set; }
    public double? PhysicalScore { get; set; }
    public int? PhysicalId { get; set; }
    public double? DischargeScore { get; set; }
    public int? DischargeId { get; set; }
    public double? ToxicityScore { get; set; }
    public int? ToxicityId { get; set; }
    public double? ControlScore { get; set; }
    public int? ControlId { get; set; }
    public double? DegreeScore { get; set; }
    public int? DegreeId { get; set; }
    public double? SensitivityScore { get; set; }
    public int? SensitivityId { get; set; }
    public double? LifeCycleScore { get; set; }
    public int? LifeCycleId { get; set; }
    public double? LegalRequirementScore { get; set; }
    public int? LegalRequirementId { get; set; }
    public double? ResourceWasteScore { get; set; }
    public int? ResourceWasteId { get; set; }
    public int? Quantity { get; set; }
    public int? ProbabilityScore { get; set; }
    public int? ProbabilityId { get; set; }
    public double? DetectionScore { get; set; }
    public int? DetectabilityId { get; set; }
    public double? ControlCoefficient { get; set; }
    public int CoefficientId { get; set; }
    public string? Actions { get; set; }
    public bool? IsNormal { get; set; }
    public bool? IsAbnormal { get; set; }
    public bool? IsEmergency { get; set; }
    public string? DangerType { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public EnvironmentalAssessment? EnvironmentalAssessment { get; set; }
    public EnvironmentalActivity? EnvironmentalActivity { get; set; }
    public List<EnvironmentalMeasurement> EnvironmentalMeasurements { get; set; } = [];
    public List<EnvironmentalEffectLink> EnvironmentalEffectLinks { get; set; } = [];
    public List<VentureControlAgg.VentureControl> VentureControls { get; set; } = [];
}
