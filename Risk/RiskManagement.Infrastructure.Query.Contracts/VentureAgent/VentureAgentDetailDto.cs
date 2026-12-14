namespace RiskManagement.Infrastructure.Query.Contracts.VentureAgent;

public class VentureAgentDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public int? VentureId { get; set; }
    public int? AgentRiskTypeInsideId { get; set; }
}
