using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvFeatureDefault;
public record DeleteEnvFeatureDefaultDto(
    Guid Guid, long Revision) : ICommand;
