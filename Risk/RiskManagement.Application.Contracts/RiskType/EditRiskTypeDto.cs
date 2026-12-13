using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskType;
public record EditRiskTypeDto(
    Guid Guid, long Revision,
    [Required, MaxLength(300)] string Title,
    Guid UnitGuid) : ICommand;
