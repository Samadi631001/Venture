using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControlType;

public class CreateVentureControlTypeDto : ICommand
{
    [Required, MaxLength(20)]
    public string? ControlDescription { get; set; }
}
