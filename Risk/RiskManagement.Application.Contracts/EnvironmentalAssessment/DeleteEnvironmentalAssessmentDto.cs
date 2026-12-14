using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalAssessment;

public class DeleteEnvironmentalAssessmentDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
