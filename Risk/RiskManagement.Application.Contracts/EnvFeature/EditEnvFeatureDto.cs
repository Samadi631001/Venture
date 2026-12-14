using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvFeature;
public record EditEnvFeatureDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(150)] string? Desc,
    short PType) : ICommand;
