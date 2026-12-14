using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ForceRisk;
public record DeleteForceRiskDto(
    Guid Guid, long Revision) : ICommand;
