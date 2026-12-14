using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureResponse;

public class DeleteVentureResponseDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
