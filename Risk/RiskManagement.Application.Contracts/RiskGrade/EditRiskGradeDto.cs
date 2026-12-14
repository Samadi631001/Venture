using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskGrade;

public class EditRiskGradeDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required]
    public int? ProbabilityId { get; set; }
    [Required]
    public int? RiskSeverityId { get; set; }
    [Required]
    public int? ConsequenceId { get; set; }
}
