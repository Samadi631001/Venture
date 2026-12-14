namespace RiskManagement.Infrastructure.Query.Contracts.VentureAgent;
public record VentureAgentListDto(int Id, Guid Guid, long Revision, string? Desc, int? VentureFkey, int? AgentRiskTypeInsideId);
