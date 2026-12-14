namespace RiskManagement.Infrastructure.Query.Contracts.DtlStructure;
public record DtlStructureListDto(int Id, Guid Guid, long Revision, int? HdrStructureFkey, int? Radif, string? LName, string? FName, short? FldType, int? ColNo, int? CharCount, int? StartIndex);
