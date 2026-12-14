using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureMerge;

public class CreateVentureMergeDto : ICommand
{
    [Required]
    public int? VentureId { get; set; }
    public int? RelatedId { get; set; }
    [MaxLength(10)]
    public string? CreationDate { get; set; }
    public int? LastProcessStepId { get; set; }
}
