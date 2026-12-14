using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControlStatus;

public class CreateVentureControlStatusDto : ICommand
{
    [Required, MaxLength(50)]
    public string? Description { get; set; }
}
