using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ProcessStep;

public class CreateProcessStepDto : ICommand
{
    [Required, MaxLength(50)]
    public string? FirstDescription { get; set; }
    [MaxLength(100)]
    public string? SecondDescription { get; set; }
}
