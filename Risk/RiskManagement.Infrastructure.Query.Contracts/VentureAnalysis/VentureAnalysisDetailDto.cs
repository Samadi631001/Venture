namespace RiskManagement.Infrastructure.Query.Contracts.VentureAnalysis;

public class VentureAnalysisDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? VentureId { get; set; }
    public string? CreationDate { get; set; }
    public int? VentureProbabilityId { get; set; }
    public int? IntensityId { get; set; }
    public int? CompatibilityId { get; set; }
    public int? ComplexityId { get; set; }
    public int? UrgencyId { get; set; }
    public int? DurationId { get; set; }
    public int? ImpactId { get; set; }
    public int? VenturePeriodId { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public short? SendType { get; set; }
    public int? ImpactScopeId { get; set; }
    public int? DominoEffectId { get; set; }
}
