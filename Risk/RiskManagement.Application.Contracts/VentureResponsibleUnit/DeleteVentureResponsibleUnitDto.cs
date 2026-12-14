using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureResponsibleUnit;

public class DeleteVentureResponsibleUnitDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
