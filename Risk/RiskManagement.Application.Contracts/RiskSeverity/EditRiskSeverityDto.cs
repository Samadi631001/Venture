using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskSeverity;

public class EditRiskSeverityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(50)]
    public string? Description { get; set; }
    [Required, MaxLength(2)]
    public string? Abbreviation { get; set; }
    [Required]
    public int? ApproachId { get; set; }
    public bool? IsFormIdentity { get; set; }
}
