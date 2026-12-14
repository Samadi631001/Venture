using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvFeatureDefault;
public record EditEnvFeatureDefaultDto(
    Guid Guid,
    long Revision,
    double? Value,
    [MaxLength(4)] string? StartDate,
    [MaxLength(4)] string? EndDate,
    [MaxLength(100)] string? Series) : ICommand;
