using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Approach;
public record DeleteApproachDto(
    Guid Guid, long Revision) : ICommand;
