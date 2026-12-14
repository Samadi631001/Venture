using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.HazardType;
public record EditHazardTypeDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? Title) : ICommand;
