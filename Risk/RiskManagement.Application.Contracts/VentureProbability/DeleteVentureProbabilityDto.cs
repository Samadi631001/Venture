using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureProbability;
public record DeleteVentureProbabilityDto(
    Guid Guid, long Revision) : ICommand;
