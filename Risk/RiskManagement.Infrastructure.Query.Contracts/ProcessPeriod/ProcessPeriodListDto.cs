namespace RiskManagement.Infrastructure.Query.Contracts.ProcessPeriod;

public class ProcessPeriodListDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public int? FormDefinitionId { get; set; }
}
