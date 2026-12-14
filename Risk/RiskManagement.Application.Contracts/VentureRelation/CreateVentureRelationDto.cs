using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureRelation;
public record CreateVentureRelationDto(
    [Required, MaxLength(50)] string? VRName,
    Guid? UnitGuid) : ICommand;
