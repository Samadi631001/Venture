namespace RiskManagement.Infrastructure.Query.Contracts.VentureRelation;
public record VentureRelationDetailDto(int Id, Guid Guid, long Revision, string? VRName, Guid? UnitGuid);
