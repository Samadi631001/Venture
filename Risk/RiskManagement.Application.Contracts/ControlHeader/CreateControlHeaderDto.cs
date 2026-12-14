using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ControlHeader;

public class CreateControlHeaderDto : ICommand
{
    [MaxLength(10)]
    public string? Date { get; set; }
    public int? ProjectId { get; set; }
    public int? ProcessStepId { get; set; }
    public int? ProcessPeriodId { get; set; }
    public int? Number { get; set; }
    [Required]
    public int? RiskDetailId { get; set; }
    public int? RiskHeaderId { get; set; }
}
