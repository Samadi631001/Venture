namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardAnalysis;

public class JobHazardAnalysisDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? JobHazardId { get; set; }
    public int? VentureProbabilityId { get; set; }
    public int? IntensityId { get; set; }
    public string? CreationDate { get; set; }
    public int? JobHazardPeriodId { get; set; }
    public short? SendType { get; set; }
}
