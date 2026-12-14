namespace RiskManagement.Infrastructure.Query.Contracts.VenturePeriod;
public record VenturePeriodListDto(int Id, Guid Guid, long Revision, string? StartDate, string? EndDate, bool? ClosePeriod, string? PeriodDesc, bool? IsDisplay, int? Fkey);
