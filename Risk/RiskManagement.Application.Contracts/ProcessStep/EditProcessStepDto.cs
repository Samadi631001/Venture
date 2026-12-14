using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ProcessStep;

public class EditProcessStepDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(50)]
    public string? FirstDescription { get; set; }
    [MaxLength(100)]
    public string? SecondDescription { get; set; }
}
