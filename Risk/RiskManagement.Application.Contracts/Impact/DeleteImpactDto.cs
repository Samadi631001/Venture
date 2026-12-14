using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Impact;
public record DeleteImpactDto(
    Guid Guid, long Revision) : ICommand;
