using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureRelation;
public record EditVentureRelationDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? VRName,
    Guid? UnitGuid) : ICommand;
