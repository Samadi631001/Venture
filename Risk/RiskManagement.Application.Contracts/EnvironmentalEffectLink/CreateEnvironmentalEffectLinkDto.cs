using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalEffectLink;

public class CreateEnvironmentalEffectLinkDto : ICommand
{
    public int? TableValueId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public short? Type { get; set; }
}
