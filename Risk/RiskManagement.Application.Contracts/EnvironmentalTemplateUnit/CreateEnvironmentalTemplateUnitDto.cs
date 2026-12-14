using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalTemplateUnit;

public class CreateEnvironmentalTemplateUnitDto : ICommand
{
    [Required]
    public short ProcessType { get; set; }
    [Required]
    public Guid? UnitGuid { get; set; }
}
