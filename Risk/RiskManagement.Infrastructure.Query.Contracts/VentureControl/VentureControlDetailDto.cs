namespace RiskManagement.Infrastructure.Query.Contracts.VentureControl;

public class VentureControlDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? JobHazardId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public int? VentureId { get; set; }
    public string? Description { get; set; }
    public string? Comment { get; set; }
    public int? VentureControlStatusId { get; set; }
    public string? Number { get; set; }
    public string? ControlStatusDescription { get; set; }
    public string? CreationDate { get; set; }
    public int? VentureControlTypeId { get; set; }
    public string? VentureRelationList { get; set; }
    public int? DuplicatedId { get; set; }
    public string? ActionDate { get; set; }
    public int? FormDefinitionId { get; set; }
    public Guid? LeadUnitGuid { get; set; }
}
