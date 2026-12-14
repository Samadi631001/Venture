namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardsPeriod;
public record JobHazardsPeriodListDto(int Id, Guid Guid, long Revision, string? StartDate, string? EndDate, bool? ClosePeriod, string? PeriodDesc, bool? IsDisplay, int? JobHazardsPeriodId);
