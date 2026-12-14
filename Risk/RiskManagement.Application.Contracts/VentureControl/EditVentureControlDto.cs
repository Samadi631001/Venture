using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControl;

public class EditVentureControlDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? JobHazardId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public int? VentureId { get; set; }
    [MaxLength(200)]
    public string? Description { get; set; }
    [MaxLength(2000)]
    public string? Comment { get; set; }
    public int? VentureControlStatusId { get; set; }
    [MaxLength(20)]
    public string? Number { get; set; }
    [MaxLength(300)]
    public string? ControlStatusDescription { get; set; }
    [MaxLength(10)]
    public string? CreationDate { get; set; }
    public int? VentureControlTypeId { get; set; }
    [MaxLength(300)]
    public string? VentureRelationList { get; set; }
    public int? DuplicatedId { get; set; }
    [MaxLength(10)]
    public string? ActionDate { get; set; }
    public int? FormDefinitionId { get; set; }
    public Guid? LeadUnitGuid { get; set; }
}
