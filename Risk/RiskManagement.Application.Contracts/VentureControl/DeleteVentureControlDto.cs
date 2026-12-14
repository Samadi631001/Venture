using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControl;

public class DeleteVentureControlDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
