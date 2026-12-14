namespace RiskManagement.Infrastructure.Query.Contracts.HdrStructure;
public record HdrStructureDetailDto(int Id, Guid Guid, long Revision, string? Desc, string? Seprator, short? FileType);
