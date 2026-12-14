using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalTemplateActivity;

public class CreateEnvironmentalTemplateActivityDto : ICommand
{
    public int? EnvironmentalActivityId { get; set; }
    public int? EnvironmentalTemplateUnitId { get; set; }
    public Guid? UnitGuid { get; set; }
}
