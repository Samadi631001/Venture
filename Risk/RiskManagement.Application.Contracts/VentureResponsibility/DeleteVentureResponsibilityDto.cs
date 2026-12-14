using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureResponsibility;

public class DeleteVentureResponsibilityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
