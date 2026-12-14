using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalActivity;

public class CreateEnvironmentalActivityDto : ICommand
{
    [Required, MaxLength(150)]
    public string? Description { get; set; }
    public bool? Exception { get; set; }
    public short? ProcessType { get; set; }
}
