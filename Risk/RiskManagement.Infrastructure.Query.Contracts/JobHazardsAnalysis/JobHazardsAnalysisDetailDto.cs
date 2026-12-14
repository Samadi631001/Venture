namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardsAnalysis;
public record JobHazardsAnalysisDetailDto(int Id, Guid Guid, long Revision, int? JobHazardsHdrId, int? TblProbabilityId, int? IntensityId, string? CreationDate, int? JobHazardsPeriodId, short? TypeSend);
