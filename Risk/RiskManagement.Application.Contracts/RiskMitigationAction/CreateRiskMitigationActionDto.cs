using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskMitigationAction;

public class CreateRiskMitigationActionDto : ICommand
{
    [Required, MaxLength(1000)]
    public string? Description { get; set; }
    public int? RiskDetailId { get; set; }
    public short? State { get; set; }
}
