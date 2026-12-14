using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalAssessmentDetail;

public class EditEnvironmentalAssessmentDetailDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required]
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
    [MaxLength(50)]
    public string? DangerType { get; set; }
}
