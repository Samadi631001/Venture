namespace RiskManagement.Infrastructure.Query.Contracts.VentureAgent;
public record VentureAgentDetailDto(int Id, Guid Guid, long Revision, string? Desc, int? VentureFkey, int? AgentRiskTypeInsideId);
