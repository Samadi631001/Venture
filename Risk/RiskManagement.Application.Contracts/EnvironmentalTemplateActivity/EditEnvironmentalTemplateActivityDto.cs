using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalTemplateActivity;

public class EditEnvironmentalTemplateActivityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? EnvironmentalActivityId { get; set; }
    public int? EnvironmentalTemplateUnitId { get; set; }
    public Guid? UnitGuid { get; set; }
}
