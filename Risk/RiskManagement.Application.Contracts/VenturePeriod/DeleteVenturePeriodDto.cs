using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VenturePeriod;
public record DeleteVenturePeriodDto(
    Guid Guid, long Revision) : ICommand;
