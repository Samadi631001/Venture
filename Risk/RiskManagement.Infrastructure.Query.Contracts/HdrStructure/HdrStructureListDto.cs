namespace RiskManagement.Infrastructure.Query.Contracts.HdrStructure;
public record HdrStructureListDto(int Id, Guid Guid, long Revision, string? Desc, string? Seprator, short? FileType);
