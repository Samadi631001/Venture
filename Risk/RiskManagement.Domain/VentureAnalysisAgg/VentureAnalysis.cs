namespace RiskManagement.Domain.VentureAnalysisAgg;

public sealed class VentureAnalysis : IPositionRecord
{
    public int Id { get; set; }
    public int? VentureFkey { get; set; }
    public string? CreationDate { get; set; }
    public int? TblProbabilityFkey { get; set; }
    public int? IntensityFkey { get; set; }
    public int? CompatibilityFkey { get; set; }
    public int? ComplexityFkey { get; set; }
    public int? ImediacyFkey { get; set; }
    public int? DuranceFkey { get; set; }
    public int? ImpactFkey { get; set; }
    public int? VenturePeriodFkey { get; set; }
    public int? FlwProcessBoxFkey { get; set; }
    public int? ProcessDorehHdrFkey { get; set; }
    public short? TypeSend { get; set; }
    public int? AffectDomainId { get; set; }
    public int? DominoAffectId { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
