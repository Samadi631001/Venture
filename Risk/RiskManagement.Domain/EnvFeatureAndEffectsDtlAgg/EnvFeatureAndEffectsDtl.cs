namespace RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg;

public sealed class EnvFeatureAndEffectsDtl : IPositionRecord
{
    public int Id { get; set; }
    public int? EnvFeatureAndEffectsHdrFkey { get; set; }
    public int? EnvActivityFkey { get; set; }
    public double? SFiziki { get; set; }
    public int? PhsicalId { get; set; }
    public double? SEnteshar { get; set; }
    public int? DischargeId { get; set; }
    public double? SSami { get; set; }
    public int? TaxicId { get; set; }
    public double? SControl { get; set; }
    public int? ControlId { get; set; }
    public double? SDegree { get; set; }
    public int? DegreeId { get; set; }
    public double? SHasasiat { get; set; }
    public int? SensitivityId { get; set; }
    public double? SArzyabi { get; set; }
    public int? LifeCycleId { get; set; }
    public double? SElzamat { get; set; }
    public int? LegalreqId { get; set; }
    public double? STahlil { get; set; }
    public int? WastOfReqId { get; set; }
    public int? QQty { get; set; }
    public int? PEhtemalVo { get; set; }
    public int? ProbabiliddadId { get; set; }
    public double? DAshkar { get; set; }
    public int? DetectabilityId { get; set; }
    public double? CFZaribControl { get; set; }
    public int CoefficientId { get; set; }
    public string? Actions { get; set; }
    public bool? IsNormal { get; set; }
    public bool? IsnotNormal { get; set; }
    public bool? IsEmergency { get; set; }
    public string? DangerType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
