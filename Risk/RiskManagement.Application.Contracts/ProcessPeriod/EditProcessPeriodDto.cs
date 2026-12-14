using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ProcessPeriod;

public class EditProcessPeriodDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(100)]
    public string? Description { get; set; }
    public int? FormDefinitionId { get; set; }
}
