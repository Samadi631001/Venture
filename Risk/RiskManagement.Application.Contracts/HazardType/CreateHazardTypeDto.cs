using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.HazardType;
public record CreateHazardTypeDto(
    [Required, MaxLength(50)] string? Title) : ICommand;
