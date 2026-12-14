namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardsAgent;
public record JobHazardsAgentDetailDto(int Id, Guid Guid, long Revision, string? Title, int? JobHazardsHdrId, short? Model, string? CreationDate);
