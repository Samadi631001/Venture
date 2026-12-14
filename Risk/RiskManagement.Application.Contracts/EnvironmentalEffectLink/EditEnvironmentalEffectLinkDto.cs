using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalEffectLink;

public class EditEnvironmentalEffectLinkDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? TableValueId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public short? Type { get; set; }
}
