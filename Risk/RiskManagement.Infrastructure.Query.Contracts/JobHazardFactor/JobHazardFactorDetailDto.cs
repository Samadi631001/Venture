namespace RiskManagement.Infrastructure.Query.Contracts.JobHazardFactor;

public class JobHazardFactorDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Title { get; set; }
    public int? JobHazardId { get; set; }
    public short? Model { get; set; }
    public string? CreationDate { get; set; }
}
