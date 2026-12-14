using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Strategy;
public record DeleteStrategyDto(
    Guid Guid, long Revision) : ICommand;
