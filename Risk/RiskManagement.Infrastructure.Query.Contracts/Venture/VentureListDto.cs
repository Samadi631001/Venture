namespace RiskManagement.Infrastructure.Query.Contracts.Venture;

public class VentureListDto
{
    public int Stage { get; set; }
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? InternalRiskTypeId { get; set; }
    public string? FormNumber { get; set; }
    public short? VentureType { get; set; }
    public string? Description { get; set; }
    public int? VentureIdentity { get; set; }
    public string? CreationDate { get; set; }
    public string? DateWrite { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? ImpactId { get; set; }
    public short? SendType { get; set; }
    public int? PeriodId { get; set; }
    public int? VentureResponseId { get; set; }
    public int? TopReport { get; set; }
    public string? ManageChangeNo { get; set; }
    public Guid? UnitGuid { get; set; }
}
