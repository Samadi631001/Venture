using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureMerge;
public record DeleteVentureMergeDto(
    Guid Guid, long Revision) : ICommand;
