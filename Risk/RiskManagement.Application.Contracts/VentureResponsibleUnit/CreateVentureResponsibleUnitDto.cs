using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureResponsibleUnit;

public class CreateVentureResponsibleUnitDto : ICommand
{
    [Required]
    public int? VentureResponsibilityId { get; set; }
    [Required]
    public Guid? UnitGuid { get; set; }
}
