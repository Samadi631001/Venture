using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalTemplateAspect;

public class CreateEnvironmentalTemplateAspectDto : ICommand
{
    public int? TableId { get; set; }
    public int? EnvironmentalTemplateActivityId { get; set; }
    public byte? ProcessType { get; set; }
}
