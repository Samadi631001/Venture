using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ForceRisk;
public record EditForceRiskDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? Desc,
    [Required, MaxLength(2)] string? Abbreviation,
    [Required] int? ApproachFkey,
    bool? IsFormIdentity) : ICommand;
