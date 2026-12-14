using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalAssessmentDetail;

public class DeleteEnvironmentalAssessmentDetailDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
