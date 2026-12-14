using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskAssessmentForm;

public class CreateRiskAssessmentFormDto : ICommand
{
    [Required, MaxLength(100)]
    public string? Name { get; set; }
}
