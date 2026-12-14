using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskGrade;

public class CreateRiskGradeDto : ICommand
{
    [Required]
    public int? ProbabilityId { get; set; }
    [Required]
    public int? RiskSeverityId { get; set; }
    [Required]
    public int? ConsequenceId { get; set; }
}
