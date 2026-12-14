using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvFeature;
public record DeleteEnvFeatureDto(
    Guid Guid, long Revision) : ICommand;
