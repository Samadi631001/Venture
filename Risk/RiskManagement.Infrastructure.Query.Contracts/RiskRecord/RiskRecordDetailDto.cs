namespace RiskManagement.Infrastructure.Query.Contracts.RiskRecord;

public class RiskRecordDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? RiskAssessmentFormId { get; set; }
    public string? Date { get; set; }
    public short? ProcessType { get; set; }
    public string? GroupDescription { get; set; }
    public string? Description { get; set; }
    public string? FirstConsequence { get; set; }
    public string? SecondConsequence { get; set; }
    public string? ThirdConsequence { get; set; }
    public string? Comment { get; set; }
    public short? TimeRisk { get; set; }
    public short? LocationType { get; set; }
    public short? Identity { get; set; }
    public int? InternalRiskTypeId { get; set; }
    public int? RiskTypeId { get; set; }
    public Guid? UnitGuid { get; set; }
}
