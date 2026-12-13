namespace RiskManagement.Domain.JobHazardsAnalysisAgg;

public sealed class JobHazardsAnalysis : IPositionRecord
{
    public int Id { get; set; }
    public int? JobHazardsHdrId { get; set; }
    public int? TblProbabilityId { get; set; }
    public int? IntensityId { get; set; }
    public string? CreationDate { get; set; }
    public int? JobHazardsPeriodId { get; set; }
    public short? TypeSend { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
