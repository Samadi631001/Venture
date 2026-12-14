namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardsHeader;
public record JobHazardsHeaderDetailDto(int Id, Guid Guid, long Revision, string? CreationDate, string? Title, int? HazarsTypeId, int? FormNumber, string? FormDate, int? ProcessDorehHdrId, int? FlwProcBoxId, short? NormalType, short? TypeSend, int? JobHazardsPeriodId, Guid? UnitGuid);
