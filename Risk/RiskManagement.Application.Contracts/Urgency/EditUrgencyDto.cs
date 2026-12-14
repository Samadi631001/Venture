using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Urgency;

public class EditUrgencyDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(100)]
    public string? UrgencyDescription { get; set; }
    public int? UrgencyNumber { get; set; }
    public short? VentureType { get; set; }
}
