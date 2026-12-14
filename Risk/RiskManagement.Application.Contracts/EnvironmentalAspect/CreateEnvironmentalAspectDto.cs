using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalAspect;

public class CreateEnvironmentalAspectDto : ICommand
{
    [Required, MaxLength(150)]
    public string? Description { get; set; }
    public short ProcessType { get; set; }
}
