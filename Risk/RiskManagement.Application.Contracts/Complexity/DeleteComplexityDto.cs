using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Complexity;
public record DeleteComplexityDto(
    Guid Guid, long Revision) : ICommand;
