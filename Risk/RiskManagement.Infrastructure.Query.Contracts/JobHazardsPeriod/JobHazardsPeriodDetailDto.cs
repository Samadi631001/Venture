namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardsPeriod;
public record JobHazardsPeriodDetailDto(int Id, Guid Guid, long Revision, string? StartDate, string? EndDate, bool? ClosePeriod, string? PeriodDesc, bool? IsDisplay, int? JobHazardsPeriodId);
