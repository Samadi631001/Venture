using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureMerge;

public class EditVentureMergeDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required]
    public int? VentureId { get; set; }
    public int? RelatedId { get; set; }
    [MaxLength(10)]
    public string? CreationDate { get; set; }
    public int? LastProcessStepId { get; set; }
}
