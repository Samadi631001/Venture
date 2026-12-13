using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Probability;
public record DeleteProbabilityDto(
    Guid Guid, long Revision) : ICommand;
