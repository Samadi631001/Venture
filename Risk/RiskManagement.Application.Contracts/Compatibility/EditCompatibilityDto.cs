using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Compatibility;
public record EditCompatibilityDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(100)] string? CompatibilityDesc,
    int? CompatibilityNo,
    int? VentureColumnNameId,
    short? VentureType) : ICommand;
