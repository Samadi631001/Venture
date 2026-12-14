namespace RiskManagement.Infrastructure.Query.Contracts.JobHazard;

public class JobHazardListDto
{
    public int Stage { get; set; }
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? CreationDate { get; set; }
    public string? Title { get; set; }
    public int? HazardTypeId { get; set; }
    public int? FormNumber { get; set; }
    public string? FormDate { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? ProcessStepId { get; set; }
    public short? NormalType { get; set; }
    public short? SendType { get; set; }
    public int? JobHazardPeriodId { get; set; }
    public Guid? UnitGuid { get; set; }
}
