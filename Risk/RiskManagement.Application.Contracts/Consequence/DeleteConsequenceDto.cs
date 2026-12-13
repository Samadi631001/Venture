using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Consequence;
public record DeleteConsequenceDto(
    Guid Guid, long Revision) : ICommand;
