using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvFeature;
public record CreateEnvFeatureDto(
    [Required, MaxLength(150)] string? Desc,
    short PType) : ICommand;
