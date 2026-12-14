namespace RiskManagement.Infrastructure.Query.Contracts.VentureRelation;
public record VentureRelationListDto(int Id, Guid Guid, long Revision, string? VRName, Guid? UnitGuid);
