namespace RiskManagement.Infrastructure.Query.Contracts.DtlStructure;
public record DtlStructureDetailDto(int Id, Guid Guid, long Revision, int? HdrStructureFkey, int? Radif, string? LName, string? FName, short? FldType, int? ColNo, int? CharCount, int? StartIndex);
