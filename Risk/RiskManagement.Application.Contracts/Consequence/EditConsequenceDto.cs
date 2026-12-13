using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Consequence;
public record EditConsequenceDto(
    Guid Guid, long Revision,
    [Required, MaxLength(50)] string Title,
    [property: System.Text.Json.Serialization.JsonRequired] int Number,
    [MaxLength(50)] string? LatinDesc,
    [MaxLength(200)] string? Comment) : ICommand;
