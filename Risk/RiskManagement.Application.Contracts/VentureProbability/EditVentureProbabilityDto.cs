using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureProbability;

public class EditVentureProbabilityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(100)]
    public string? ProbabilityDescription { get; set; }
    public int? ProbabilityNumber { get; set; }
    public int? VentureColumnId { get; set; }
    public short? VentureType { get; set; }
}
