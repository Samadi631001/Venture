namespace RiskManagement.Infrastructure.Query.Contracts.VentureMerge;
public record VentureMergeDetailDto(int Id, Guid Guid, long Revision, int? VentureFkey, int? Fkey, string? CreationDate, int? LastFlwProcBoxFkey);
