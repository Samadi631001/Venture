using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskType;
public record DeleteRiskTypeDto(
    Guid Guid, long Revision) : ICommand;
