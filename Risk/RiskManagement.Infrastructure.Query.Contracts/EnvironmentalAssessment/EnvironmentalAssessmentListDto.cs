namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessment;

public class EnvironmentalAssessmentListDto
{
    public int Stage { get; set; }
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Date { get; set; }
    public int? Year { get; set; }
    public int? ProcessLevelId { get; set; }
    public short ProcessType { get; set; }
    public short? SendType { get; set; }
    public string? FormNumber { get; set; }
    public Guid? UnitGuid { get; set; }
}
