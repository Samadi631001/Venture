using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Compatibility;
public record DeleteCompatibilityDto(
    Guid Guid, long Revision) : ICommand;
