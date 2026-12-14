using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskFormPermission;

public class CreateRiskFormPermissionDto : ICommand
{
    [Required]
    public int? RiskAssessmentFormId { get; set; }
}
