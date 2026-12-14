using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ProcessPeriod;

public class CreateProcessPeriodDto : ICommand
{
    [Required, MaxLength(100)]
    public string? Description { get; set; }
    public int? FormDefinitionId { get; set; }
}
