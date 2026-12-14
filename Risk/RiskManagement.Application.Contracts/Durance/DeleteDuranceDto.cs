using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Durance;
public record DeleteDuranceDto(
    Guid Guid, long Revision) : ICommand;
