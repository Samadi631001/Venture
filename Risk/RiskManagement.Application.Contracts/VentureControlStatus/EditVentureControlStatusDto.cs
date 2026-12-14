using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControlStatus;

public class EditVentureControlStatusDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(50)]
    public string? Description { get; set; }
}
