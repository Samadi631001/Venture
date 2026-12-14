using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureResponsibleUnit;

public class EditVentureResponsibleUnitDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required]
    public int? VentureResponsibilityId { get; set; }
    [Required]
    public Guid? UnitGuid { get; set; }
}
