using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalEffect;

public class CreateEnvironmentalEffectDto : ICommand
{
    [Required, MaxLength(150)]
    public string? Description { get; set; }
    public short ProcessType { get; set; }
}
