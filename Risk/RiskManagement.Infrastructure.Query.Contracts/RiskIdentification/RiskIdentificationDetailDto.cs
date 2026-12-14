namespace RiskManagement.Infrastructure.Query.Contracts.RiskIdentification;

public class RiskIdentificationDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? RiskDetailId { get; set; }
    public int? RiskHeaderId { get; set; }
    public short? LocationType { get; set; }
    public string? Comment { get; set; }
    public string? TimeRisk { get; set; }
    public string? Identity { get; set; }
    public string? Date { get; set; }
    public string? InternalRiskTypeIds { get; set; }
    public string? InternalRiskApproachIds { get; set; }
    public int? InternalRiskTypeId { get; set; }
}
