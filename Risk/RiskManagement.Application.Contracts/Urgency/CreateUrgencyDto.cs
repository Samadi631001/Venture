using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Urgency;

public class CreateUrgencyDto : ICommand
{
    [Required, MaxLength(100)]
    public string? UrgencyDescription { get; set; }
    public int? UrgencyNumber { get; set; }
    public short? VentureType { get; set; }
}
