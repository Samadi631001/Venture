using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureControlType;

public class DeleteVentureControlTypeDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
