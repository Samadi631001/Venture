using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskAssessmentForm;

public class DeleteRiskAssessmentFormDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
