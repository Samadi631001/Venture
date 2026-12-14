using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureProbability;

public class DeleteVentureProbabilityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
