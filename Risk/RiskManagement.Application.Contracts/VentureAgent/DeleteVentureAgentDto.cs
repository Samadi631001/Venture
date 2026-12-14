using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureAgent;

public class DeleteVentureAgentDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
