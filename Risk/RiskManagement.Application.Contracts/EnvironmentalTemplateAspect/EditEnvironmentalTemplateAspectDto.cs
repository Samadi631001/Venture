using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalTemplateAspect;

public class EditEnvironmentalTemplateAspectDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? TableId { get; set; }
    public int? EnvironmentalTemplateActivityId { get; set; }
    public byte? ProcessType { get; set; }
}
