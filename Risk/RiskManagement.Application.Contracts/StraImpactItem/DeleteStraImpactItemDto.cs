using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.StraImpactItem;
public record DeleteStraImpactItemDto(
    Guid Guid, long Revision) : ICommand;
