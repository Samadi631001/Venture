using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Consequence;
public record CreateConsequenceDto(
    [Required, MaxLength(50)] string Title,
    [property: System.Text.Json.Serialization.JsonRequired] int Number,
    [MaxLength(50)] string? LatinDesc,
    [MaxLength(200)] string? Comment) : ICommand;
