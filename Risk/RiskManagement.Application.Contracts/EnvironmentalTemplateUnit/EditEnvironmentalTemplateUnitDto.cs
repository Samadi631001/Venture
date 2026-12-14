using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalTemplateUnit;

public class EditEnvironmentalTemplateUnitDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required]
    public short ProcessType { get; set; }
    [Required]
    public Guid? UnitGuid { get; set; }
}
